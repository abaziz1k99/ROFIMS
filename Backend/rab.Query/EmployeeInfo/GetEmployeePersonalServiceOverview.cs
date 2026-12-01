using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

/// <summary>
/// Gets employee profile (Basic Service + Other Personal Information) from
/// vw_EmployeePersonalServiceOverview by EmployeeID.
///
/// <para>
/// Returns null when the employee row doesn't exist OR when the calling user
/// (identified by <paramref name="CurrentUserId"/>) lacks scope to view the
/// employee. "Lacks scope" means:
///  - the user has any RAB-org-scope rows configured AND none of the employee's
///    hierarchy levels (Unit / Wing / Branch / Sub-Branch / Section / Sub-Section
///    / OrganogramPlacement) fall inside the user's accessible-node closure, OR
///  - the user has any member-type allowlist rows configured AND the employee's
///    MemberTypeId is not in the allowlist.
/// Null is returned for both "not found" and "access denied" so the controller
/// can respond 404 in both cases — avoids leaking whether an out-of-scope
/// EmployeeID exists.
/// </para>
/// <para>
/// CurrentUserId is optional. If null/empty, no access check runs (used by
/// internal callers and unauthenticated paths that pre-date this gating).
/// </para>
/// </summary>
public record GetEmployeePersonalServiceOverview(int EmployeeID, string? CurrentUserId = null) : IRequest<EmployeePersonalServiceOverview?>;
