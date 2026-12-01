using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

/// <summary>
/// Removes one member from a Draft New/Inter Posting list while it is still a draft (no note-sheet),
/// reverting the employee's status so they reappear in the Add-Draft selectable top list.
/// Unlike RemoveDraftPostingDetailsHandler (which reverts all the way to supernumerary/serving and
/// logs removal history for the note-sheet flow), this is the lightweight pre-note-sheet removal.
/// </summary>
public class RemoveDraftMemberHandler : IRequestHandler<RemoveDraftMemberRequest, ResultViewModel>
{
    private const string StatusDraft = "draft";                       // Add Draft New Posting top list
    private const string StatusDraftInterPosting = "draftInterPosting"; // Add Draft Inter Posting top list

    private readonly Entity _db;

    public RemoveDraftMemberHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(RemoveDraftMemberRequest request, CancellationToken cancellationToken)
    {
        // Guard: removal is only allowed before a note-sheet is generated for this list.
        var nsType = request.IsInterPosting ? NoteSheetType.InterPosting : NoteSheetType.NewPosting;
        var hasNoteSheet = await _db.NoteSheetInfo.AnyAsync(
            n => n.DraftPostingMasterId == request.DraftPostingMasterId && n.NoteSheetType == nsType,
            cancellationToken);
        if (hasNoteSheet)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot remove: a note-sheet has already been generated for this list." };

        int employeeId;

        if (request.IsInterPosting)
        {
            var detail = await _db.DraftInterPostingDetail.FirstOrDefaultAsync(
                d => d.DraftInterPostingMasterId == request.DraftPostingMasterId && d.Id == request.DetailId, cancellationToken);
            if (detail == null)
                return new ResultViewModel { StatusCode = 404, Description = "Member not found in this draft." };

            employeeId = detail.EmployeeId;
            _db.DraftInterPostingDetail.Remove(detail);

            var emp = await _db.EmployeeInfo.FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);
            if (emp != null)
                emp.IsSendingNotesheetStatus = StatusDraftInterPosting;  // reappears in "Presently Serving (for inter)" list
        }
        else
        {
            var detail = await _db.DraftPostingDetail.FirstOrDefaultAsync(
                d => d.DraftPostingMasterId == request.DraftPostingMasterId && d.Id == request.DetailId, cancellationToken);
            if (detail == null)
                return new ResultViewModel { StatusCode = 404, Description = "Member not found in this draft." };

            employeeId = detail.EmployeeId;
            _db.DraftPostingDetail.Remove(detail);

            var emp = await _db.EmployeeInfo.FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);
            if (emp != null)
                emp.IsSendingNotesheetStatus = StatusDraft;  // reappears in "Employees with draft status" list
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Member removed from the draft." };
    }
}
