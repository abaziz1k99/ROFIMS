using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetSupernumeraryListPaginatedHandler
    : IRequestHandler<GetSupernumeraryListPaginatedRequest, (List<EmployeeList> Items, int TotalCount)>
{
    private readonly ISupernumeraryListQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetSupernumeraryListPaginatedHandler(
        ISupernumeraryListQuery query,
        IIdentityUserMemberTypeAccessQuery accessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _query = query;
        _accessQuery = accessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<(List<EmployeeList> Items, int TotalCount)> Handle(
        GetSupernumeraryListPaginatedRequest request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedMemberTypeIds = null;
        List<int>? allowedRabUnitIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            // No rows configured → fail-closed for member types.
            if (allowedMemberTypeIds.Count == 0)
                return (new List<EmployeeList>(), 0);

            // Org-tree access: empty = no restriction (full access). Non-empty =
            // restrict the result set to records that match ANY of the user's selected
            // nodes OR any of their descendants. vw_ServingMemberFilter carries every
            // hierarchy level, so the query filters with an OR-chain against the closure.
            var rabIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedRabUnitIds = rabIds.Count == 0 ? null : rabIds;
        }

        var pg = request.Pagination;
        return await _query.GetByOrgIdsAndMemberTypePaginatedAsync(
            request.OrgIds,
            request.MemberTypeId,
            request.RankId,
            request.TradeId,
            request.JoiningDateFrom,
            request.JoiningDateTo,
            request.JoiningDateInRABFrom,
            request.JoiningDateInRABTo,
            pg.page_no,
            pg.row_per_page,
            allowedMemberTypeIds,
            allowedRabUnitIds,
            request.ServiceId,
            request.RabId,
            request.NameEnglish,
            request.CorpsId,
            request.PermanentDistrictType,
            request.WifePermanentDistrictType,
            cancellationToken);
    }
}
