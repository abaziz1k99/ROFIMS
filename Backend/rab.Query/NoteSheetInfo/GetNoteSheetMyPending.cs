using MediatR;

namespace Queries.NoteSheetInfo
{
    /// <summary>
    /// Get system-generate note sheets currently waiting on <paramref name="EmployeeId"/> as the
    /// current pending approver (initiator / current recommender / final approver), optionally
    /// filtered by note-sheet type. Pass null/empty NoteSheetType for all types.
    /// </summary>
    public record GetNoteSheetMyPending(int EmployeeId, string NoteSheetType) : IRequest<IQueryable<rab.Models.NoteSheetInfo>>;
}
