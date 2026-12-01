using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetAddressLocationReportHandler
    : IRequestHandler<GetAddressLocationReportRequest, AddressLocationReportResult>
{
    private readonly IReportQuery _query;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetAddressLocationReportHandler(
        IReportQuery query,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<AddressLocationReportResult> Handle(
        GetAddressLocationReportRequest request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedOrgNodeIds = null;
        List<int>? rawSelectedRabUnitIds = null;
        List<int>? allowedMemberTypeIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            // Raw picks — exactly the nodes an admin selected on identity-user-
            // create. Drives the UI scope chip so users see what was assigned,
            // not the descendant closure (which would expose every child node).
            var rawIds = await _rabAccessQuery.GetRabUnitIdsByUserIdAsync(request.CurrentUserId);
            rawSelectedRabUnitIds = rawIds.Count == 0 ? null : rawIds;

            // Descendant closure of the raw picks — drives the actual employee
            // filter. Empty = full access on this axis.
            var closure = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedOrgNodeIds = closure.Count == 0 ? null : closure;

            // Member-type allowlist — empty = full access.
            var mtIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            allowedMemberTypeIds = mtIds.Count == 0 ? null : mtIds;
        }

        return await _query.GetAddressLocationReportAsync(
            request.Request,
            allowedOrgNodeIds,
            rawSelectedRabUnitIds,
            allowedMemberTypeIds,
            cancellationToken);
    }
}
