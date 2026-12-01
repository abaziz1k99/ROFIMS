using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetExMembersBasicServiceInfoPaginatedFilteredHandler
    : IRequestHandler<GetExMembersBasicServiceInfoPaginatedFiltered, (List<EmployeeServiceOverview> Items, int TotalCount)>
{
    private readonly IExMemberServiceOverviewQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;

    public GetExMembersBasicServiceInfoPaginatedFilteredHandler(
        IExMemberServiceOverviewQuery query,
        IIdentityUserMemberTypeAccessQuery accessQuery)
    {
        _query = query;
        _accessQuery = accessQuery;
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> Handle(
        GetExMembersBasicServiceInfoPaginatedFiltered request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedMemberTypeIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            if (allowedMemberTypeIds.Count == 0)
                return (new List<EmployeeServiceOverview>(), 0);
        }

        var pg = request.Pagination;
        return await _query.GetExMembersPaginatedWithFilterAsync(
            request.Filter,
            pg.page_no,
            pg.row_per_page,
            allowedMemberTypeIds,
            cancellationToken);
    }
}
