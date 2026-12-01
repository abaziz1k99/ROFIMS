using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Remove a single employee from an existing Posting Order (immediate DB persist).
/// Marks the PostingOrderDetail line with a full Cancel status (JoinStatus = Cancel
/// + CancelledBy/Date) and soft-deletes it so it drops off the posting-order details,
/// and clears the pending PostingReceive — the member stays in the note-sheet/draft
/// (DraftPostingDetail is NOT touched). The employee's PostingStatus is reset
/// (New Posting → Supernumerary, Inter Posting force order → Servings) and
/// IsSendingNotesheetStatus is cleared. If the removed member was the last one on
/// the order, the master ApprovalStatus is set to cancel. Logs removal history.
/// Blocked once the posting order is approved.
/// </summary>
public record RemovePostingOrderEmployeeRequest(
    int PostingOrderMasterId,
    int EmployeeId,
    string RemovedBy,
    int? DraftPostingMasterId = null,
    string PostingType = null
) : IRequest<ResultViewModel>;
