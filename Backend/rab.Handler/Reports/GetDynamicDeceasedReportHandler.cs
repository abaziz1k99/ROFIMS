using Interfaces;
using MediatR;
using Queries.Reports;

namespace Handler.Reports;

/// <summary>
/// Handler for the dynamic Death Member report. Resolves the same access
/// scope as <see cref="GetDynamicEmployeeBaseReportHandler"/> (org-tree
/// closure + member-type allowlist) — per the decision to scope the Death
/// Member report like the other dynamic reports — but resolves the org-scope
/// employee set via the DECEASED most-recent-placement resolver, since a
/// deceased member's placement is usually closed out and the active-only
/// resolver would wrongly exclude them. Delegates to
/// <see cref="IDynamicReportQuery.RunDeceasedAsync"/>.
/// </summary>
public class GetDynamicDeceasedReportHandler
    : IRequestHandler<GetDynamicDeceasedReport, DynamicEmployeeReportResult>
{
    private readonly IDynamicReportQuery _query;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetDynamicDeceasedReportHandler(
        IDynamicReportQuery query,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<DynamicEmployeeReportResult> Handle(
        GetDynamicDeceasedReport request,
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
            // Deceased-specific resolver — matches on each member's most recent
            // placement regardless of IsCurrentlyActive.
            allowedEmployeeIds = await _query.ResolveAllowedDeceasedEmployeeIdsAsync(allowedOrgNodeIds, cancellationToken);
        }

        var repoResult = await _query.RunDeceasedAsync(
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
