using MediatR;

namespace Queries.EmployeeInfo;

/// <summary>
/// Total count of presently-serving members for the dashboard KPI card.
/// Applies the same member-type and org-tree access scoping as the paginated serving-member list.
/// </summary>
public record GetServingMembersBasicServiceInfoCount() : IRequest<int>
{
    /// <summary>Server-resolved identity user id (set by controller from JWT) used for access scoping.</summary>
    public string? CurrentUserId { get; init; }
}
