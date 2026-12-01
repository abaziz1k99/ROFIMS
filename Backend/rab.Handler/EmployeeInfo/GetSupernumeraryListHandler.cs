using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetSupernumeraryListHandler
    : IRequestHandler<GetSupernumeraryListRequest, List<EmployeeList>>
{
    private readonly ISupernumeraryListQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetSupernumeraryListHandler(
        ISupernumeraryListQuery query,
        IIdentityUserMemberTypeAccessQuery accessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _query = query;
        _accessQuery = accessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<List<EmployeeList>> Handle(
        GetSupernumeraryListRequest request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedMemberTypeIds = null;
        HashSet<int>? allowedEmployeeIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            // No rows configured → caller sees nothing (fail-closed), matches dropdown convention.
            if (allowedMemberTypeIds.Count == 0)
                return new List<EmployeeList>();

            // Org-tree access: empty = no restriction (full access). Non-empty =
            // restrict to the descendant closure of the user's selected nodes.
            // vw_EmployeeList has no hierarchy code columns, so resolve the closure
            // to an EmployeeID set via vw_ServingMemberFilter (consistent OR-chain).
            // GetEmployeeIdsByOrgScopeAsync returns null when the closure is empty
            // (= unrestricted), so allowedEmployeeIds stays null = no org filter.
            var rabIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedEmployeeIds = await _query.GetEmployeeIdsByOrgScopeAsync(
                rabIds.Count == 0 ? null : rabIds,
                cancellationToken);
        }

        // The screens' Member Type control is a multiselect (MemberTypeIds); a few callers still
        // send the single MemberTypeId. Collapse both onto one list — the list wins when set.
        var memberTypeIds = request.MemberTypeIds is { Count: > 0 }
            ? request.MemberTypeIds
            : request.MemberTypeId.HasValue ? new List<int> { request.MemberTypeId.Value } : null;

        return await _query.GetByFiltersAsync(
            request.OrgIds,
            memberTypeIds,
            request.RankId,
            request.TradeId,
            request.JoiningDateFrom,
            request.JoiningDateTo,
            request.JoiningDateInRABFrom,
            request.JoiningDateInRABTo,
            request.CreatedDateFrom,
            request.CreatedDateTo,
            allowedMemberTypeIds,
            allowedEmployeeIds,
            cancellationToken);
    }
}
