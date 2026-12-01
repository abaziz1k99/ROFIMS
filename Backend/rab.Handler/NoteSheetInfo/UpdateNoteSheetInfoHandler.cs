using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetInfo
{
	public class UpdateNoteSheetInfoHandler : IRequestHandler<UpdateNoteSheetInfo, ResultViewModel>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		private readonly Entity _db;

		public UpdateNoteSheetInfoHandler(INoteSheetInfo _inotesheetinfo, Entity db)
		{
			inotesheetinfo = _inotesheetinfo;
			_db = db;
		}

		public async Task<ResultViewModel> Handle(UpdateNoteSheetInfo request, CancellationToken cancellationToken)
		{
			var model = request.Model;

			// UpdateAsync is a full-entity replace — EF marks EVERY mapped property modified — but the
			// generate screens only post the fields they own. Anything they leave out (the member-type
			// tag, the creation stamps, the frozen signature blocks) would be written back as NULL.
			// Restore those server-owned fields from the stored row before saving.
			var stored = await _db.NoteSheetInfo
				.AsNoTracking()
				.FirstOrDefaultAsync(x => x.NoteSheetId == model.NoteSheetId, cancellationToken);

			if (stored == null)
				return new ResultViewModel { StatusCode = 404, Description = "Note sheet not found." };

			// Assigned at insert time (the number comes off the sequence) and never edited. This
			// handler must not touch NoteSheetNumberConfig either, or the sequence would drift.
			model.NoteSheetNo = stored.NoteSheetNo;
			model.NoteSheetType = stored.NoteSheetType;

			// The creation audit belongs to the original insert, not to this edit.
			model.CreatedBy = stored.CreatedBy;
			model.CreatedDate = stored.CreatedDate;

			// Soft-delete flags and the signatory snapshots frozen at sign time are server-owned.
			model.IsDeleted = stored.IsDeleted;
			model.DeletedBy = stored.DeletedBy;
			model.InitiatorSignatorySnapshot = stored.InitiatorSignatorySnapshot;
			model.FinalApprovalSignatorySnapshot = stored.FinalApprovalSignatorySnapshot;
			model.PreparedBySignatorySnapshot = stored.PreparedBySignatorySnapshot;
			model.InterPostingWorkplaceSnapshotJson = stored.InterPostingWorkplaceSnapshotJson;

			// Member type. General note-sheets pick it on the form, so whatever the client sent stands.
			// For every other type the source record is authoritative and the client never sends it —
			// re-derive so an edit re-syncs the tag, and fall back to the stored value if nothing resolves.
			if (model.NoteSheetType != NoteSheetType.General)
			{
				var ids = await NoteSheetEmployeeTypeResolver.ResolveAsync(_db, model, cancellationToken);
				model.EmployeeTypeIds = !string.IsNullOrWhiteSpace(ids) ? ids : stored.EmployeeTypeIds;
			}

			// Promotion inputs drive the rank update on office order approval, so they are frozen
			// once the note sheet is final-approved; screens that don't post them keep the stored values.
			var isFinalApproved = stored.CurrentStatus == NoteSheetCurrentStatus.FinalApproval
				&& stored.FinalApprovalStatus == ApprovalStatus.Approve;
			if (isFinalApproved)
			{
				model.PromotionPreviousRankId = stored.PromotionPreviousRankId;
				model.PromotionPromotedRankId = stored.PromotionPromotedRankId;
				model.PromotionDate = stored.PromotionDate;
			}
			else
			{
				var promotionError = await NoteSheetPromotionFields.ApplyAsync(_db, model, stored, cancellationToken);
				if (promotionError != null)
					return new ResultViewModel { StatusCode = 400, Description = promotionError };
			}

			return await inotesheetinfo.UpdateAsync(model);
		}
	}
}
