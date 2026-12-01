using System.Linq;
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
/// Deletes a Draft Inter Posting master that has no members and no note-sheet.
/// Removing the last member of a draft leaves an empty master that otherwise could
/// not be cleaned up from the UI.
/// </summary>
public class DeleteDraftInterPostingHandler : IRequestHandler<DeleteDraftInterPostingRequest, ResultViewModel>
{
    private readonly Entity _db;

    public DeleteDraftInterPostingHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(DeleteDraftInterPostingRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.DraftInterPostingMaster
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Draft Inter Posting not found." };

        // Guard: never delete a list that already produced a note-sheet.
        var hasNoteSheet = await _db.NoteSheetInfo.AnyAsync(
            n => n.DraftPostingMasterId == request.Id && n.NoteSheetType == NoteSheetType.InterPosting,
            cancellationToken);
        if (hasNoteSheet)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot delete: a note-sheet has already been generated for this list." };

        // Guard: only empty drafts may be deleted this way. Removing members goes through
        // RemoveDraftMember, which reverts the employee's status.
        var hasMembers = await _db.DraftInterPostingDetail
            .AnyAsync(d => d.DraftInterPostingMasterId == request.Id, cancellationToken);
        if (hasMembers)
            return new ResultViewModel { StatusCode = 400, Description = "Cannot delete: this draft still has members." };

        _db.DraftInterPostingMaster.Remove(master);
        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Draft Inter Posting deleted." };
    }
}