using Interfaces;
using MediatR;
using Queries.Reports;

namespace Handler.Reports;

/// <summary>
/// Handler for the dynamic movement report ("Members on Movement"). Same
/// access-scope resolution as <see cref="GetDynamicJoiningLeaveReportHandler"/>
/// (org-tree closure via active placement + member-type allowlist). Delegates
/// to <see cref="IDynamicReportQuery.RunMovementAsync"/>.
/// </summary>
public class GetDynamicMovementReportHandler
    : IRequestHandler<GetDynamicMovementReport, DynamicEmployeeReportResult>
{
    private readonly IDynamicReportQuery _query;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetDynamicMovementReportHandler(
        IDynamicReportQuery query,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<DynamicEmployeeReportResult> Handle(
        GetDynamicMovementReport request,
        CancellationToken cancellationToken)
    {
        List<int>? allowedOrgNodeIds = null;
        List<int> rawSelectedRabUnitIds = new();
        List<int>? allowedEmployeeIds = null;
        List<int> allowedMemberTypeIds = new();

        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            rawSelectedRabUnitIds = await _rabAccessQuery.GetRabUnitIdsByUserIdAsync(request.CurrentUserId);

            var closure = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(request.CurrentUserId);
            allowedOrgNodeIds = closure.Count == 0 ? null : closure;

            allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
        }

        var orgScopeRestricted = allowedOrgNodeIds != null;

        if (allowedOrgNodeIds != null)
        {
            allowedEmployeeIds = await _query.ResolveAllowedEmployeeIdsAsync(allowedOrgNodeIds, cancellationToken);
        }

        var repoResult = await _query.RunMovementAsync(
            request.Request,
            allowedEmployeeIds,
            allowedMemberTypeIds.Count == 0 ? null : allowedMemberTypeIds,
            orgScopeRestricted,
            cancellationToken);

        return new DynamicEmployeeReportResult
        {
            Items                   = repoResult.Items,
            TotalCount              = repoResult.TotalCount,
            Columns                 = repoResult.Columns,
            AccessibleRabUnitIds    = rawSelectedRabUnitIds,
            AccessibleMemberTypeIds = allowedMemberTypeIds,
            OrgScopeRestricted      = orgScopeRestricted,
            UnrestrictedHasMatches  = repoResult.UnrestrictedHasMatches,
        };
    }
}
