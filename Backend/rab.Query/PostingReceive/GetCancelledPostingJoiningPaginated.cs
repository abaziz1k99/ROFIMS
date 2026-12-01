using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.PostingReceive;

/// <summary>
/// Server-side paginated list of cancelled joinings (JoinStatus = Cancel) for the
/// "Pending List for Joining" page's collapsible Cancelled Joinings section.
/// Same org-tree closure + member-type scoping as the pending list.
/// </summary>
public record GetCancelledPostingJoiningPaginatedRequest(
    string PostingType = null
) : IRequest<(List<VwPendingPostingJoining> Items, int TotalCount)>
{
    public Pagination Pagination { get; init; } = new();

    /// <summary>JWT user id; set by the controller to scope the list.</summary>
    public string? CurrentUserId { get; init; }
}
