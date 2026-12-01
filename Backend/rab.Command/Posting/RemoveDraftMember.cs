using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Remove a single member from a Draft New/Inter Posting list BEFORE a note-sheet is generated.
/// Reverts the employee to the draft-selectable status so they reappear in the Add-Draft top list
/// ('draft' for New, 'draftInterPosting' for Inter). Rejected once a note-sheet exists.
/// </summary>
public record RemoveDraftMemberRequest(
    int DraftPostingMasterId,
    int DetailId,
    bool IsInterPosting
) : IRequest<ResultViewModel>;
