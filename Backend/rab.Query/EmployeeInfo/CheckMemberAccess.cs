using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

/// <summary>
/// Checks whether the current user may view a given employee (member), based on
/// the SAME two-axis access scope used by the serving/ex-member lists:
///   - member-type allowlist (IIdentityUserMemberTypeAccessQuery), fail-closed when empty, and
///   - org-tree descendant closure (IIdentityUserRabUnitAccessQuery), empty = full access.
/// </summary>
public record CheckMemberAccess(int EmployeeId) : IRequest<MemberAccessResultDto>
{
    /// <summary>Server-resolved identity user id (set by controller from JWT). Null/empty = unrestricted.</summary>
    public string? CurrentUserId { get; init; }
}
