using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeePersonalServiceOverviewHandler
    : IRequestHandler<GetEmployeePersonalServiceOverview, EmployeePersonalServiceOverview?>
{
    private readonly IEmployeePersonalServiceOverviewQuery _query;
    private readonly IEmployeeServiceOverviewQuery _serviceOverviewQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetEmployeePersonalServiceOverviewHandler(
        IEmployeePersonalServiceOverviewQuery query,
        IEmployeeServiceOverviewQuery serviceOverviewQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _serviceOverviewQuery = serviceOverviewQuery;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<EmployeePersonalServiceOverview?> Handle(
        GetEmployeePersonalServiceOverview request,
        CancellationToken cancellationToken)
    {
        // No CurrentUserId → skip access check (legacy / internal callers).
        // The controller path populates it from the JWT for browser requests.
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            var allowed = await IsCallerAllowedToViewAsync(request.EmployeeID, request.CurrentUserId, cancellationToken);
            if (!allowed) return null;   // 404 — don't leak existence to out-of-scope callers
        }

        return await _query.GetByEmployeeIdAsync(request.EmployeeID, cancellationToken);
    }

    /// <summary>
    /// Returns true when the caller may view this employee — i.e. neither
    /// access list is configured, OR the employee falls inside the configured
    /// scope on both axes (org-tree and member-type).
    /// </summary>
    private async Task<bool> IsCallerAllowedToViewAsync(int employeeId, string userId, CancellationToken cancellationToken)
    {
        var placement = await _serviceOverviewQuery.GetEmployeeAccessPlacementAsync(employeeId, cancellationToken);
        // No matching employee row at all — let the main query also return null,
        // controller will 404.
        if (placement == null) return true;

        // ── Member-type axis ──
        // Empty allowlist = no restriction (current behaviour for users with no
        // member-type rows). Non-empty = strict allowlist.
        var allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(userId);
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            if (placement.MemberTypeId == null || !allowedMemberTypeIds.Contains(placement.MemberTypeId.Value))
                return false;
        }

        // ── Org-tree axis ──
        // Descendant CLOSURE of the caller's selected nodes. Empty = full access.
        var allowedOrgNodeIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(userId);
        if (allowedOrgNodeIds is { Count: > 0 })
        {
            // Supernumerary / pre-placement employees have NO org-tree
            // assignment yet — every hierarchy field on their view row is null.
            // We can't enforce a scope check when there's nothing to compare
            // against, so we let them pass the org axis (member-type axis
            // above is still enforced). This matches the supernumerary-list
            // UX which doesn't show a unit column for the same reason.
            bool hasAnyPlacement =
                   placement.OrganogramPlacementCodeId != null
                || placement.RABSubSectionCodeId       != null
                || placement.RABSectionCodeId          != null
                || placement.RABSubBranchCodeId        != null
                || placement.RABBranchCodeId           != null
                || placement.RABWingCodeId             != null
                || placement.RABUnitId                 != null;

            if (hasAnyPlacement)
            {
                var allowedSet = new HashSet<int>(allowedOrgNodeIds);
                // The employee matches when ANY of their hierarchy levels falls
                // in the closure — same OR-chain semantic as the list endpoint.
                bool inScope =
                       (placement.OrganogramPlacementCodeId is int og  && allowedSet.Contains(og))
                    || (placement.RABSubSectionCodeId       is int ss  && allowedSet.Contains(ss))
                    || (placement.RABSectionCodeId          is int sec && allowedSet.Contains(sec))
                    || (placement.RABSubBranchCodeId        is int sb  && allowedSet.Contains(sb))
                    || (placement.RABBranchCodeId           is int b   && allowedSet.Contains(b))
                    || (placement.RABWingCodeId             is int w   && allowedSet.Contains(w))
                    || (placement.RABUnitId                 is int u   && allowedSet.Contains(u));
                if (!inScope) return false;
            }
        }

        return true;
    }
}
