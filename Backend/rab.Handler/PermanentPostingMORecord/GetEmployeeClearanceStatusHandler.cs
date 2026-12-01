using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PermanentPostingMORecord;
using rab.Model.Enums;
using rab.Models;

namespace Handler.PermanentPostingMORecord
{
    public class GetEmployeeClearanceStatusHandler
        : IRequestHandler<GetEmployeeClearanceStatus, EmployeeClearanceStatusDto>
    {
        private readonly Entity _db;
        public GetEmployeeClearanceStatusHandler(Entity db)
        {
            _db = db;
        }

        public async Task<EmployeeClearanceStatusDto> Handle(GetEmployeeClearanceStatus request, CancellationToken cancellationToken)
        {
            var dto = new EmployeeClearanceStatusDto { EmployeeId = request.EmployeeId, Step = "None" };

            // Step 1 — Posted Out generated? (latest Permanent Posting MO Change record).
            // The posting unit and possible release date come along for the ride: the
            // profile's clearance chip shows them beside the "Posted Out" step.
            var postedOut = await _db.PermanentPostingMORecord
                .Where(r => r.PostedOutEmployeeId == request.EmployeeId)
                .OrderByDescending(r => r.Id)
                .Select(r => new
                {
                    r.Id,
                    r.PostingUnitId,
                    r.PossibleReleaseDate,
                    UnitEN = _db.MotherOrg.Where(o => o.OrgId == r.PostingUnitId).Select(o => o.OrgNameEN).FirstOrDefault(),
                    UnitBN = _db.MotherOrg.Where(o => o.OrgId == r.PostingUnitId).Select(o => o.OrgNameBN).FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (postedOut == null) return dto;
            var postedOutId = (int?)postedOut.Id;
            dto.HasPostedOut = true;
            dto.PostedOutId = postedOutId;
            dto.PostingUnitId = postedOut.PostingUnitId;
            dto.PostedUnit = postedOut.UnitEN;
            dto.PostedUnitBN = postedOut.UnitBN;
            dto.PossibleReleaseDate = postedOut.PossibleReleaseDate;
            dto.Step = "PostedOut";

            // Step 2 — added to a clearance note-sheet? (reference row carries this PostedOutId)
            var noteSheetId = await _db.NoteSheetReferenceEmployee
                .Where(x => x.PostedOutId == postedOutId)
                .OrderByDescending(x => x.Id)
                .Select(x => (int?)x.NoteSheetId)
                .FirstOrDefaultAsync(cancellationToken);

            if (!noteSheetId.HasValue) return dto;
            dto.HasClearanceNoteSheet = true;
            dto.ClearanceNoteSheetId = noteSheetId;
            dto.Step = "ClearanceNoteSheet";

            // Step 3 — outcome of that note-sheet.
            var ns = await _db.NoteSheetInfo
                .Where(n => n.NoteSheetId == noteSheetId.Value)
                .Select(n => new { n.NoteSheetNo, n.FinalApprovalStatus, n.CurrentStatus })
                .FirstOrDefaultAsync(cancellationToken);

            if (ns != null)
            {
                dto.ClearanceNoteSheetNo = ns.NoteSheetNo;
                // A note-sheet is cancelled at ANY workflow step (initiator / recommender / final
                // approval) — CurrentStatus is the reliable flag; FinalApprovalStatus only becomes
                // "cancel" when it was cancelled at the final-approval step.
                if (ns.CurrentStatus == NoteSheetCurrentStatus.Cancel)
                {
                    // Cancelled — clearance did not complete; the member is free to be added again.
                    dto.ClearanceCancelled = true;
                    dto.Step = "ClearanceCancelled";
                }
                else if (ns.FinalApprovalStatus == ApprovalStatus.Approve)
                {
                    dto.ClearanceApproved = true;
                    dto.Step = "ClearanceApproved";
                }
            }

            return dto;
        }
    }
}
