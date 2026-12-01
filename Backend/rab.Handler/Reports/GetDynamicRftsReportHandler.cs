using Interfaces;
using MediatR;
using Queries.Reports;

namespace Handler.Reports;

/// <summary>
/// Handler for the dynamic RFTS-completion report. Resolves member-type access
/// only (fail-open) — matching the legacy report, which does NOT apply org-tree
/// scope — and delegates to <see cref="IDynamicReportQuery.RunRftsAsync"/>.
/// </summary>
public class GetDynamicRftsReportHandler
    : IRequestHandler<GetDynamicRftsReport, DynamicEmployeeReportResult>
{
    private readonly IDynamicReportQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetDynamicRftsReportHandler(
        IDynamicReportQuery query,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<DynamicEmployeeReportResult> Handle(
        GetDynamicRftsReport request,
        CancellationToken cancellationToken)
    {
        List<int> allowedMemberTypeIds = new();
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
            allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);

        var repoResult = await _query.RunRftsAsync(
            request.Request,
            allowedMemberTypeIds.Count == 0 ? null : allowedMemberTypeIds,
            cancellationToken);

        return new DynamicEmployeeReportResult
        {
            Items                   = repoResult.Items,
            TotalCount              = repoResult.TotalCount,
            Columns                 = repoResult.Columns,
            AccessibleRabUnitIds    = new List<int>(),
            AccessibleMemberTypeIds = allowedMemberTypeIds,
            OrgScopeRestricted      = false,
            UnrestrictedHasMatches  = repoResult.UnrestrictedHasMatches,
        };
    }
}
