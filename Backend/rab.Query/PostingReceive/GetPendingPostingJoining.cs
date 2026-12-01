using MediatR;
using rab.Model.Enums;
using rab.Models;

namespace Queries.PostingReceive;

/// <summary>
/// Lists employees whose posting order has been generated but whose
/// ReceiveStatus is still 'Pending'. Optional filter by PostingType ('New' | 'Inter').
/// </summary>
public record GetPendingPostingJoiningRequest(
    string PostingType = null
) : IRequest<List<VwPendingPostingJoining>>
{
    /// <summary>JWT user id; when set, the handler restricts the list to employees
    /// inside the caller's org-tree closure + member-type allowlist.</summary>
    public string? CurrentUserId { get; init; }

    /// <summary>When true, returns the cancelled joinings (JoinStatus = Cancel) instead
    /// of the active pending list. Same org/member-type scoping applies.</summary>
    public bool OnlyCancelled { get; init; }

    /// <summary>For inter posting, which side the org-tree scope matches on: the
    /// receiving/transfer-unit page passes <see cref="PendingJoiningScopeSide.Destination"/>
    /// (Transfer To only) and the HQ page passes <see cref="PendingJoiningScopeSide.Source"/>
    /// (From only). Defaults to <see cref="PendingJoiningScopeSide.Both"/> (legacy either-side).
    /// Ignored for new posting, which is always destination-scoped.</summary>
    public PendingJoiningScopeSide ScopeSide { get; init; } = PendingJoiningScopeSide.Both;
}
