using MediatR;

namespace Queries.NoteSheetInfo
{
    /// <summary>
    /// Resource-level authorization check: may the current user view a single note-sheet?
    /// Mirrors the SAME scope the list uses (GetNoteSheetInfoByStatusHandler) so the
    /// single-fetch endpoints can no longer be reached by simply changing the id in the
    /// URL / calling the API directly (IDOR).
    /// Returns true = allowed, false = denied (callers fail-closed with an empty result).
    /// </summary>
    public record CheckNoteSheetAccess(int NoteSheetId) : IRequest<bool>
    {
        /// <summary>JWT user id, set by the controller. Empty/null = unrestricted (legacy/internal callers).</summary>
        public string CurrentUserId { get; init; }
    }
}
