using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Cancel a member's joining on an approved Posting Order. Approved orders cannot
/// have members removed; instead this sets PostingOrderDetail.JoinStatus = Cancel,
/// which drops the member from the Pending Posting Joining list. Invoked from the
/// pending-posting-joining page.
/// </summary>
public record CancelPostingJoiningRequest(
    int PostingOrderMasterId,
    int EmployeeId,
    string CancelledBy,
    string Remarks = null
) : IRequest<ResultViewModel>;
