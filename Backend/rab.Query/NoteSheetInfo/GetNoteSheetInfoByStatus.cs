using MediatR;

namespace Queries.NoteSheetInfo
{
    /// <summary>
    /// Get note sheets by workflow status.
    /// Values: draft | initiator | recommender | final_approval | cancel | null (all)
    /// </summary>
    public record GetNoteSheetInfoByStatus(string CurrentStatus) : IRequest<IQueryable<rab.Models.NoteSheetInfo>>
    {
        /// <summary>
        /// Optional note-sheet type filter (General | ExBDLeave | NewPosting | InterPosting).
        /// Used to scope ExBDLeave notesheets by the applicant employee's access.
        /// </summary>
        public string NoteSheetType { get; init; }

        /// <summary>JWT user id, set by the controller. Empty/null = unrestricted (legacy/internal callers).</summary>
        public string CurrentUserId { get; init; }
    }
}
