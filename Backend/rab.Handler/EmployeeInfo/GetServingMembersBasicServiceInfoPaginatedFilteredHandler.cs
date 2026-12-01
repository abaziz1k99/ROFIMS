using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetServingMembersBasicServiceInfoPaginatedFilteredHandler
    : IRequestHandler<GetServingMembersBasicServiceInfoPaginatedFiltered, (List<EmployeeServiceOverview> Items, int TotalCount)>
{
    private readonly IEmployeeServiceOverviewQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetServingMembersBasicServiceInfoPaginatedFilteredHandler(
        IEmployeeServiceOverviewQuery query,
        IIdentityUserMemberTypeAccessQuery accessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _query = query;
        _accessQuery = accessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> Handle(
        GetServingMembersBasicServiceInfoPaginatedFiltered request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedMemberTypeIds = null;
        List<int>? allowedRabUnitIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            if (allowedMemberTypeIds.Count == 0)
                return (new List<EmployeeServiceOverview>(), 0);

            // Org-tree access: empty = no restriction (full access). Non-empty =
            // restrict the result set to records that match ANY of the user's
            // selected nodes OR any of their descendants. The view carries every
            // hierarchy level so the query filters with an OR-chain against the
            // descendant closure returned here.
            var rabIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedRabUnitIds = rabIds.Count == 0 ? null : rabIds;
        }

        var pg = request.Pagination;
        return await _query.GetServingMembersPaginatedWithFilterAsync(
            request.Filter,
            pg.page_no,
            pg.row_per_page,
            allowedMemberTypeIds,
            allowedRabUnitIds,
            cancellationToken);
    }
}
