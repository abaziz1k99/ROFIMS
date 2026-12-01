using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetSupernumeraryEmpProfileHandler
    : IRequestHandler<GetSupernumeraryEmpProfile, SupernumeraryEmpProfile?>
{
    private readonly ISupernumeraryEmpProfileQuery _query;
    private readonly IEmployeeServiceOverviewQuery _placementQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetSupernumeraryEmpProfileHandler(
        ISupernumeraryEmpProfileQuery query,
        IEmployeeServiceOverviewQuery placementQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _placementQuery = placementQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<SupernumeraryEmpProfile?> Handle(
        GetSupernumeraryEmpProfile request,
        CancellationToken cancellationToken)
    {
        // Member-type-only gate (no org-scope — supernumeraries aren't placed
        // on the org tree, see the Query XML comment for the full reasoning).
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            var allowed = await IsCallerAllowedByMemberTypeAsync(request.EmployeeID, request.CurrentUserId, cancellationToken);
            if (!allowed) return null;   // 404 — don't leak existence
        }

        return await _query.GetAsync(request.EmployeeID, cancellationToken);
    }

    private async Task<bool> IsCallerAllowedByMemberTypeAsync(int employeeId, string userId, CancellationToken cancellationToken)
    {
        var allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(userId);

        // Empty allowlist = no member-type restriction (matches the personal-
        // overview gate's "no rows configured = full access on this axis"
        // semantic).
        if (allowedMemberTypeIds is not { Count: > 0 }) return true;

        // Use the EmployeeServiceOverview placement lookup to pull the employee's
        // MemberTypeId without bloating SupernumeraryEmpProfile. If the row
        // doesn't exist there, fall through to let the main query return null
        // (controller will 404 anyway).
        var placement = await _placementQuery.GetEmployeeAccessPlacementAsync(employeeId, cancellationToken);
        if (placement?.MemberTypeId == null) return true;

        return allowedMemberTypeIds.Contains(placement.MemberTypeId.Value);
    }
}
