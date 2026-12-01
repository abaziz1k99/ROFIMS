using rab.Models;
using System;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;
using rab.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace Handler.NoteSheetInfo
{
    public class InsertNoteSheetInfoHandler : IRequestHandler<InsertNoteSheetInfo, ResultViewModel>
    {
        private readonly Entity _db;
        private readonly IExBdLeaveApplication _exBdLeaveApp;

        public InsertNoteSheetInfoHandler(Entity db, IExBdLeaveApplication exBdLeaveApp)
        {
            _db = db;
            _exBdLeaveApp = exBdLeaveApp;
        }

        public async Task<ResultViewModel> Handle(InsertNoteSheetInfo request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            model.InterPostingWorkplaceSnapshotJson = null;
            ApplyDefaults(model);

            var promotionError = await NoteSheetPromotionFields.ApplyAsync(_db, model, null, cancellationToken);
            if (promotionError != null)
                return new ResultViewModel { StatusCode = 400, Description = promotionError };

            // The DbContext uses EnableRetryOnFailure, so a user-initiated transaction must run
            // through the execution strategy to be retried as one unit.

            var strategy = _db.Database.CreateExecutionStrategy();
            var result = await strategy.ExecuteAsync(() => GenerateNumberAndInsertAsync(model, cancellationToken));
            if (result.StatusCode != 200)
                return result;

            // Best-effort back-link (non-critical, outside the transaction).
            await LinkExBdLeaveApplicationAsync(model);

            return new ResultViewModel { StatusCode = 200, Description = "Data Saved Successfully", Data = model };
        }

        /// <summary>
        /// One short transaction:
        ///   1. advance the number sequence (atomic — exclusive row lock, concurrency safe)
        ///   2. insert the note-sheet with the generated number
        ///   3. commit — or roll back on any failure.
        /// </summary>
        private async Task<ResultViewModel> GenerateNumberAndInsertAsync(rab.Models.NoteSheetInfo model, CancellationToken ct)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);

            async Task<ResultViewModel> RollbackAndFail(int code, string message)
            {
                await transaction.RollbackAsync(ct);
                return new ResultViewModel { StatusCode = code, Description = message };
            }

            try
            {
                var configId = await ResolveConfigIdAsync(model, ct);
                if (configId == null)
                    return await RollbackAndFail(400, $"No active number config found for NoteSheetType '{model.NoteSheetType}'.");

                // 1. Advance the sequence atomically (the UPDATE takes an exclusive row lock, so two
                //    concurrent generators serialise and can never grab the same number) and read it back.
                var config = await AdvanceNumberAsync(configId.Value, ct);
                if (config == null)
                    return await RollbackAndFail(500, "Config not found after update.");

                // Copy the member-type ids from the linked Draft posting master (New/Inter) so the
                // note-sheet records which member types it targets.
                await PopulateEmployeeTypeIdsAsync(model, ct);

                // 2. Insert the note-sheet with the generated number.
                model.NoteSheetNo = BuildNoteSheetNo(config, isBangla: model.TextType == 1, model.NoteSheetNoStaticWord);
                _db.NoteSheetInfo.Add(model);
                await _db.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return new ResultViewModel { StatusCode = 200 };
            }
            catch (DbUpdateException ex) when (IsDuplicateKeyException(ex))
            {
                // The sequence is kept aligned with the rows, so this is unexpected — return a
                // clear 409 instead of skipping numbers (skipping was the cause of the jumps).
                return await RollbackAndFail(409, "Duplicate NoteSheet No, please try again.");
            }
            catch
            {
                return await RollbackAndFail(500, "Failed to generate NoteSheet. Please try again.");
            }
        }

        /// <summary>Identity/status/audit defaults + normalise optional employee FK ids.</summary>
        private static void ApplyDefaults(rab.Models.NoteSheetInfo model)
        {
            model.NoteSheetId = 0;

            // The frontend often sends 0 (the JSON default) for optional employee FKs; 0 has no
            // matching EmployeeInfo row and would trip the FK constraint — normalise to null.
            if (model.EmployeeId <= 0) model.EmployeeId = null;
            if (model.PreparedByEmployeeId <= 0) model.PreparedByEmployeeId = null;
            if (model.NoteSheetSubjectId <= 0) model.NoteSheetSubjectId = null;

            model.NoteSheetType ??= NoteSheetType.General;
            model.CurrentStatus = NoteSheetCurrentStatus.Draft;
            model.InitiatorStatus = ApprovalStatus.Pending;
            model.CreatedDate = DateTimeOffset.UtcNow;
            model.Lastupdate = DateTimeOffset.UtcNow;
        }

        /// <summary>
        /// Tag the note-sheet with the member types of the record it was generated from (draft
        /// posting master / leave applicant). General note-sheets carry the member type on the
        /// form, so nothing resolves and model.EmployeeTypeIds is left as sent.
        /// </summary>
        private async Task PopulateEmployeeTypeIdsAsync(rab.Models.NoteSheetInfo model, CancellationToken ct)
        {
            var ids = await NoteSheetEmployeeTypeResolver.ResolveAsync(_db, model, ct);
            if (!string.IsNullOrWhiteSpace(ids))
                model.EmployeeTypeIds = ids;
        }

        /// <summary>The config id the client sent, else the active config for this note-sheet type.</summary>
        private async Task<int?> ResolveConfigIdAsync(rab.Models.NoteSheetInfo model, CancellationToken ct)
        {
            if (model.NoteSheetNumberConfigId is int id && id > 0)
                return id;

            return await _db.NoteSheetNumberConfig
                .Where(x => x.NoteSheetType == model.NoteSheetType && x.Status)
                .Select(x => (int?)x.ConfigId)
                .FirstOrDefaultAsync(ct);
        }

        /// <summary>
        /// Atomically advance the sequence and return the updated config. ExecuteUpdateAsync issues a
        /// single UPDATE that takes an exclusive row lock, so concurrent generators serialise on it —
        /// no two requests get the same number. The yearly reset applies ONLY to dated sequences
        /// (IncludeDateInNumber); a continuous sequence never resets.
        /// </summary>
        private async Task<rab.Models.NoteSheetNumberConfig> AdvanceNumberAsync(int configId, CancellationToken ct)
        {
            var now = DateTimeOffset.UtcNow;

            await _db.NoteSheetNumberConfig
                .Where(x => x.ConfigId == configId && x.Status)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(c => c.CurrentNumber,
                        c => c.IncludeDateInNumber && c.CurrentYear != now.Year
                            ? c.StartNumber
                            : c.CurrentNumber + 1)
                    .SetProperty(c => c.CurrentYear, now.Year)
                    .SetProperty(c => c.CurrentMonth, now.Month)
                    .SetProperty(c => c.Lastupdate, now),
                ct);

            return await _db.NoteSheetNumberConfig
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ConfigId == configId, ct);
        }

        /// <summary>
        /// "prefix/number" or "prefix/year/number" (Bangla digits when isBangla).
        /// An optional <paramref name="staticWord"/> is inserted immediately before the serial
        /// number (prefix/[…]/word/number); empty/whitespace is omitted so there is no extra slash.
        /// </summary>
        private static string BuildNoteSheetNo(rab.Models.NoteSheetNumberConfig config, bool isBangla, string staticWord)
        {
            var prefix = (isBangla && !string.IsNullOrEmpty(config.PrefixBN) ? config.PrefixBN : config.Prefix)
                .TrimEnd('/', '-');
            var numberStr = config.CurrentNumber.ToString();
            // Static word sits just before the serial; kept literal (as typed).
            var word = (staticWord ?? string.Empty).Trim();
            var wordSeg = string.IsNullOrEmpty(word) ? string.Empty : $"{word}/";

            if (!config.IncludeDateInNumber)
            {
                if (isBangla) numberStr = ToBanglaDigits(numberStr);
                return $"{prefix}/{wordSeg}{numberStr}";
            }

            // Use the year just stamped on the config so the number matches the sequence period.
            var yearStr = config.CurrentYear.ToString();
            if (isBangla)
            {
                yearStr = ToBanglaDigits(yearStr);
                numberStr = ToBanglaDigits(numberStr);
            }
            return $"{prefix}/{yearStr}/{wordSeg}{numberStr}";
        }

        /// <summary>Back-link the new note-sheet id onto its ExBdLeaveApplication (non-critical).</summary>
        private async Task LinkExBdLeaveApplicationAsync(rab.Models.NoteSheetInfo model)
        {
            if (model.ExBdLeaveApplicationId is not > 0)
                return;

            try
            {
                var apps = await _exBdLeaveApp.FindByConditionAsync(
                    x => x.ExBdLeaveApplicationId == model.ExBdLeaveApplicationId.Value);
                var app = apps?.FirstOrDefault();
                if (app != null)
                {
                    app.NoteSheetId = model.NoteSheetId;
                    await _exBdLeaveApp.UpdateAsync(app);
                }
            }
            catch { /* non-critical — note-sheet is already saved */ }
        }

        /// <summary>True if the exception chain is a SQL unique-key/duplicate violation.</summary>
        private static bool IsDuplicateKeyException(Exception ex)
        {
            for (var e = ex; e != null; e = e.InnerException)
            {
                var msg = e.Message ?? string.Empty;
                if (msg.IndexOf("duplicate key", StringComparison.OrdinalIgnoreCase) >= 0
                    || msg.IndexOf("unique index", StringComparison.OrdinalIgnoreCase) >= 0
                    || msg.IndexOf("UX_NoteSheetInfo_NoteSheetNo", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static string ToBanglaDigits(string input)
        {
            var sb = new System.Text.StringBuilder(input.Length);
            foreach (var c in input)
            {
                if (c >= '0' && c <= '9')
                    sb.Append((char)('০' + (c - '0')));
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
