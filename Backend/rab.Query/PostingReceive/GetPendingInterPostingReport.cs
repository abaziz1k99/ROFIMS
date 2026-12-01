using MediatR;
using rab.Models;

namespace Queries.PostingReceive;

/// <summary>
/// Report variant of the pending inter-posting list. Same scoped rows as
/// <see cref="GetPendingPostingJoiningRequest"/> (PostingType = InterPosting,
/// active pending only), but each row is enriched with the employee's
/// Additional Remarks for the report's Remarks column. Kept as a SEPARATE
/// handler so the operational pending-joining endpoint pays no extra cost.
/// </summary>
public record GetPendingInterPostingReportRequest(
    string PostingType = null
) : IRequest<List<VwPendingPostingJoining>>
{
    /// <summary>JWT user id; restricts the list to the caller's org-tree closure
    /// + member-type allowlist (same scoping as the operational endpoint).</summary>
    public string? CurrentUserId { get; init; }
}
