using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Handler.Scheduling;
using Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ViewModels;
using Commands.MovementInfo;

namespace Handler.MovementInfo
{
	public class InsertMovementInfoHandler : IRequestHandler<InsertMovementInfo, ResultViewModel>
	{
		private const int MovementTypePermanent = 1;

		// MoveOrderType enum — mirrors MoveOrderType in the frontend's enums.ts.
		private const int MoveOrderTypeCC = 1;
		private const int MoveOrderTypeMO = 2;
		private const int MoveOrderTypeArticle47Handover = 3;
		private const int MoveOrderTypeArticle47Takeover = 4;

		private readonly IMovementInfo imovementinfo;
		private readonly IMovementLetterNumberConfig _letterCfgRepo;
		private readonly IScheduledStatusJobService _scheduler;
		private readonly Entity _db;

		public InsertMovementInfoHandler(
			IMovementInfo _imovementinfo,
			IMovementLetterNumberConfig letterCfgRepo,
			IScheduledStatusJobService scheduler,
			Entity db)
		{
			imovementinfo = _imovementinfo;
			_letterCfgRepo = letterCfgRepo;
			_scheduler = scheduler;
			_db = db;
		}

		public async Task<ResultViewModel> Handle(InsertMovementInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var model = request.Model;

				// Block the save up-front if any posted-out member already holds an active
				// status of the chosen post-out type (max one RTU / one Regular Posting Out).
				var conflictMsg = await MovementMembershipSideEffects.ValidatePostOutStatusAvailableAsync(
					_db, model, cancellationToken);
				if (conflictMsg != null)
				{
					return new ResultViewModel { StatusCode = 400, Description = conflictMsg };
				}

				// Generate a URL-safe opaque token for the QR code, so external
				// scanners can't enumerate movements by sequential ID.
				if (string.IsNullOrWhiteSpace(model.PublicToken))
				{
					model.PublicToken = GenerateOpaqueToken();
				}

				// Every move-order type — CC, MO and both Article 47 variants — is numbered
				// against the members' OWN RAB unit (their present unit), so the selection
				// must cover a single unit. Validated before anything is written, so a
				// mixed-unit order never reaches the DB.
				var orderTypeLabel = MoveOrderTypeLabel(model.MoveOrderType);
				var (issuingRabUnitId, unitError) = await MovementMembershipSideEffects
					.ResolveIssuingRabUnitAsync(_db, model, orderTypeLabel, cancellationToken);
				if (unitError != null)
				{
					return new ResultViewModel { StatusCode = 400, Description = unitError };
				}

				// Auto-generate LetterNo if the caller didn't supply one. Configs are
				// RAB-unit wise: the members' own RAB unit picks the row; members with no
				// RAB unit fall back to the IsDefault row for that move-order type.
				// A missing config is a hard error, not a silent fallback, so numbering can
				// never quietly run off another unit's sequence.
				rab.Models.MovementLetterNumberConfig cfg = null;
				var issuedNumber = 0;
				var issuedYear = 0;
				if (string.IsNullOrWhiteSpace(model.LetterNo))
				{
					var moveOrderType = model.MoveOrderType;
					var query = await _letterCfgRepo.FindByConditionAsync(
						x => x.MoveOrderType == moveOrderType && x.Status);
					var candidates = query.ToList();

					cfg = issuingRabUnitId.HasValue
						? candidates.FirstOrDefault(x => x.RABUnitId == issuingRabUnitId.Value)
						: candidates.FirstOrDefault(x => x.IsDefault);
					if (cfg == null)
					{
						return new ResultViewModel
						{
							StatusCode = 400,
							Description = await BuildMissingConfigMessageAsync(
								orderTypeLabel, issuingRabUnitId, cancellationToken)
						};
					}

					var nowUtc = DateTimeOffset.UtcNow;
					var year = nowUtc.Year;

					// Reserve the next number with a single atomic UPDATE … OUTPUT.
					// Two sessions saving a movement for the same config at the same
					// instant serialise on the row's update lock, so each walks away
					// with a distinct number — a read-then-write could hand both the
					// same one.
					issuedNumber = await ReserveNextNumberAsync(cfg.ConfigId, year, nowUtc.Month, cancellationToken);
					if (issuedNumber <= 0)
					{
						// No row updated — the config was deleted between the read above
						// and the reserve. Better to refuse than to stamp a bogus number.
						return new ResultViewModel
						{
							StatusCode = 400,
							Description = "The movement number configuration is no longer available. Reload and try again."
						};
					}

					issuedYear = year;
					model.LetterNo = FormatLetterNo(cfg, issuedNumber, year);
					if (!model.LetterDate.HasValue)
					{
						model.LetterDate = DateOnly.FromDateTime(nowUtc.LocalDateTime);
					}
				}

				var data = await imovementinfo.SaveAsync(model);

				// Dual-write the normalized membership junction (model.MovementId is
				// populated by EF on a successful insert).
				if (data != null && data.StatusCode >= 200 && data.StatusCode < 300)
				{
					await MovementMembershipSideEffects.SyncMovementEmployeesAsync(
						_db, model.MovementId, model.EmployeeIds, cancellationToken);

					// Direct Permanent RAB-unit movement (no source posting order):
					// update the members' RAB service history immediately — the same
					// close-old/open-new the posting-order Receive performs. Movements
					// raised from the pending lists (OfficeOrderId set) are skipped;
					// their history updates when the member is received.
					await MovementMembershipSideEffects.ApplyServiceHistoryOnDirectPermanentRabMoveAsync(
						_db, model, model.LastUpdatedBy ?? model.CreatedBy, cancellationToken);
				}

				// The number was committed the moment it was reserved, so a failed save
				// would leave a hole in the sequence. Hand it back — but only if nobody
				// has taken a number since, otherwise the rollback would reissue a number
				// another movement already carries.
				var saved = data != null && data.StatusCode >= 200 && data.StatusCode < 300;
				if (cfg != null && issuedNumber > 0 && !saved)
				{
					await ReleaseReservedNumberAsync(cfg.ConfigId, issuedYear, issuedNumber, cancellationToken);
				}

				// Permanent move to a Mother Unit = employee leaves RAB. The
				// actual status mutation is deferred until Date of Reduce (fallback
				// Date of Release) via Hangfire — see ScheduledStatusJobService.
				// Past/today dates apply synchronously inside ScheduleAsync.
				if (data != null && data.StatusCode >= 200 && data.StatusCode < 300
					&& model.MovementType == MovementTypePermanent
					&& model.DestinedMotherUnitId.HasValue)
				{
					var actor = model.LastUpdatedBy ?? model.CreatedBy;

					// Open a draft PermanentPostingMORecord (IsFinalPostedOut = 0) for each
					// posted-out employee now; the deferred job finalises it on Date of
					// Reduce/Release. Skips employees who already have an open record.
					await MovementMembershipSideEffects.InsertPermanentPostingDraftsAsync(
						_db, model, actor, cancellationToken);

					var triggerDate = model.DateOfReduce ?? model.DateOfRelease;
					await _scheduler.ScheduleAsync(
						ScheduledStatusJobSourceType.Movement,
						model.MovementId,
						triggerDate,
						actor,
						cancellationToken);
				}

				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>
		/// Mirrors the preview format on /basic-setup/movement-letter-number-config:
		///   includeDateInNumber = false → "{prefix}-{n}"
		///   includeDateInNumber = true  → "{prefix}-{YYYY}/{n}"
		/// {n} is zero-padded to cfg.NumberPadding (the width the Start Number was
		/// entered with), so a config started at "001" yields 001, 002 … 010 … 100.
		/// When the prefix is blank (e.g. CC config left without a prefix), the
		/// number leads instead: "{n}/{YYYY}" (or just "{n}" when the year is off).
		/// A trailing '/' or '-' on the prefix is preserved (no double-separator).
		/// </summary>
		/// <summary>
		/// 22-char URL-safe random token (16 random bytes → base64url, no padding).
		/// Unguessable; safe to use in public-facing URLs.
		/// </summary>
		/// <summary>
		/// Reserves the next sequence number for a letter-number config and returns it.
		///
		/// The increment and the read happen inside ONE statement, so SQL Server's update
		/// lock on the row serialises concurrent callers and every one of them walks away
		/// with a different number. The previous read-then-write could hand two sessions
		/// saving at the same instant the same number.
		///
		/// The yearly reset lives in the same expression: a config still stamped with an
		/// earlier year restarts at StartNumber. The CASE also clamps up to StartNumber,
		/// covering configs whose CurrentNumber sits below it (legacy rows, or a
		/// StartNumber raised after the fact).
		/// </summary>
		private async Task<int> ReserveNextNumberAsync(int configId, int year, int month, CancellationToken cancellationToken)
		{
			const string sql = @"
UPDATE dbo.MovementLetterNumberConfig
SET CurrentNumber = CASE
		WHEN CurrentYear = @year AND CurrentNumber + 1 > StartNumber THEN CurrentNumber + 1
		ELSE StartNumber
	END,
	CurrentYear   = @year,
	CurrentMonth  = @month,
	Lastupdate    = SYSDATETIMEOFFSET()
OUTPUT inserted.CurrentNumber AS Value
WHERE ConfigId = @configId;";

			var issued = await _db.Database
				.SqlQueryRaw<int>(sql,
					new SqlParameter("@year", year),
					new SqlParameter("@month", month),
					new SqlParameter("@configId", configId))
				.ToListAsync(cancellationToken);

			return issued.Count > 0 ? issued[0] : 0;
		}

		/// <summary>
		/// Best-effort rollback of a reserved number after the movement failed to save.
		/// The WHERE clause makes it a no-op unless the config is still sitting on exactly
		/// the number this call reserved — if another movement has already taken the next
		/// one, stepping back would reissue a number that is in use, so the gap is kept
		/// instead. A failure here is swallowed: it must never mask the save error the
		/// caller is about to report.
		/// </summary>
		private async Task ReleaseReservedNumberAsync(int configId, int year, int issuedNumber, CancellationToken cancellationToken)
		{
			const string sql = @"
UPDATE dbo.MovementLetterNumberConfig
SET CurrentNumber = CurrentNumber - 1,
	Lastupdate    = SYSDATETIMEOFFSET()
WHERE ConfigId    = @configId
  AND CurrentYear = @year
  AND CurrentNumber = @issuedNumber;";

			try
			{
				await _db.Database.ExecuteSqlRawAsync(sql,
					new[]
					{
						new SqlParameter("@configId", configId),
						new SqlParameter("@year", year),
						new SqlParameter("@issuedNumber", issuedNumber)
					},
					cancellationToken);
			}
			catch
			{
				// Leaving a gap is acceptable; hiding the original save failure is not.
			}
		}

		/// <summary>Display name of a MoveOrderType, for user-facing messages.</summary>
		private static string MoveOrderTypeLabel(int moveOrderType) => moveOrderType switch
		{
			MoveOrderTypeCC => "CC",
			MoveOrderTypeMO => "MO",
			MoveOrderTypeArticle47Handover => "Article 47 (Handover)",
			MoveOrderTypeArticle47Takeover => "Article 47 (Takeover)",
			_ => "movement"
		};

		/// <summary>
		/// "No movement number configured" message, naming the move-order type and the
		/// RAB unit that is missing a configuration so the user knows which row to add.
		/// </summary>
		private async Task<string> BuildMissingConfigMessageAsync(
			string orderTypeLabel, int? rabUnitId, CancellationToken cancellationToken)
		{
			if (!rabUnitId.HasValue)
			{
				return $"No Movement number configured for {orderTypeLabel}. The selected member(s) have no "
					 + $"RAB unit, so a default {orderTypeLabel} configuration is required — set one on "
					 + "Basic Setup → Movement Letter Number Configuration.";
			}

			var unitName = await _db.CommonCode.AsNoTracking()
				.Where(c => c.CodeId == rabUnitId.Value)
				.Select(c => c.CodeValueEN)
				.FirstOrDefaultAsync(cancellationToken);
			var unitLabel = string.IsNullOrWhiteSpace(unitName) ? $"Unit #{rabUnitId.Value}" : unitName;

			return $"No Movement number configured for the Unit {unitLabel}. Add a {orderTypeLabel} "
				 + "configuration for this unit on Basic Setup → Movement Letter Number Configuration.";
		}

		private static string GenerateOpaqueToken()
		{
			var bytes = new byte[16];
			using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
			{
				rng.GetBytes(bytes);
			}
			return Convert.ToBase64String(bytes)
				.TrimEnd('=')
				.Replace('+', '-')
				.Replace('/', '_');
		}

		private static string FormatLetterNo(rab.Models.MovementLetterNumberConfig cfg, int nextNumber, int year)
		{
			var prefix = (cfg.Prefix ?? string.Empty).Trim();
			var number = FormatSequence(nextNumber, cfg.NumberPadding);

			// IncludeDateInNumber = "Include Year" on the config screen: the year is
			// appended, the month never is.
			// No prefix → number leads: "{n}/{YYYY}", or just "{n}" when the year is off.
			if (prefix.Length == 0)
			{
				return cfg.IncludeDateInNumber ? $"{number}/{year}" : number;
			}

			var endsWithSep = prefix.EndsWith("/") || prefix.EndsWith("-");
			var sep = endsWithSep ? string.Empty : "-";
			if (cfg.IncludeDateInNumber)
			{
				return $"{prefix}{sep}{year}/{number}";
			}
			return $"{prefix}{sep}{number}";
		}

		/// <summary>
		/// Zero-pads the sequence to the configured width. Padding 0 (legacy rows)
		/// or a number already wider than the padding is returned unchanged.
		/// </summary>
		private static string FormatSequence(int number, int padding)
		{
			var text = number.ToString();
			return padding > 0 ? text.PadLeft(padding, '0') : text;
		}
	}
}
