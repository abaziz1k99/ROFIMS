using Interfaces;
using MediatR;
using Queries.EmployeeInfo;

namespace Handler.EmployeeInfo;

public class GetServingMembersBasicServiceInfoCountHandler
    : IRequestHandler<GetServingMembersBasicServiceInfoCount, int>
{
    private readonly IEmployeeServiceOverviewQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public GetServingMembersBasicServiceInfoCountHandler(
        IEmployeeServiceOverviewQuery query,
        IIdentityUserMemberTypeAccessQuery accessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _query = query;
        _accessQuery = accessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<int> Handle(
        GetServingMembersBasicServiceInfoCount request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedMemberTypeIds = null;
        List<int>? allowedRabUnitIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            if (allowedMemberTypeIds.Count == 0)
                return 0;

            var rabIds = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedRabUnitIds = rabIds.Count == 0 ? null : rabIds;
        }

        return await _query.GetServingMembersCountAsync(allowedMemberTypeIds, allowedRabUnitIds, cancellationToken);
    }
}
