using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Models;

namespace Handler.PostingReceive;

/// <summary>
/// Builds the scoped pending inter-posting list (reusing the operational
/// query) and fills each row's <see cref="VwPendingPostingJoining.AdditionalRemarks"/>
/// from AdditionalRemarksInfo. Confidential remarks are excluded; an employee's
/// multiple remarks are bullet-joined ("• item" per line), a single remark is
/// emitted plain. One indexed query over the EmployeeID FK, scoped to the
/// rows actually returned.
/// </summary>
public class GetPendingInterPostingReportHandler
    : IRequestHandler<GetPendingInterPostingReportRequest, List<VwPendingPostingJoining>>
{
    private readonly Entity _db;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetPendingInterPostingReportHandler(
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _db = db;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<List<VwPendingPostingJoining>> Handle(
        GetPendingInterPostingReportRequest request, CancellationToken cancellationToken)
    {
        // Reuse the operational scoped query — identical rows/ordering.
        var query = await GetPendingPostingJoiningHandler.BuildScopedQueryAsync(
            _db, _rabAccessQuery, _memberTypeAccessQuery,
            request.PostingType, request.CurrentUserId, onlyCancelled: false, cancellationToken);

        var rows = await query.ToListAsync(cancellationToken);
        if (rows.Count == 0) return rows;

        var empIds = rows.Select(r => r.EmployeeId).Distinct().ToList();

        // FromHierarchy/BN are no longer view columns (the vw_DynamicReportEmployeeBase
        // join was removed from vw_PendingPostingJoining for performance). Enrich them
        // here for just the returned employees — the report is the only consumer.
        var hierarchies = await _db.VwDynamicReportEmployeeBase
            .AsNoTracking()
            .Where(b => empIds.Contains(b.EmployeeID))
            .Select(b => new { b.EmployeeID, b.RABUnitHierarchy, b.RABUnitHierarchyBN })
            .ToListAsync(cancellationToken);
        var hierByEmp = hierarchies.ToDictionary(h => h.EmployeeID);
        foreach (var row in rows)
        {
            if (hierByEmp.TryGetValue(row.EmployeeId, out var h))
            {
                row.FromHierarchy = h.RABUnitHierarchy;
                row.FromHierarchyBN = h.RABUnitHierarchyBN;
            }
        }

        // STRING_AGG has no LINQ translation; pull the (non-confidential) remarks
        // and bullet-join them in memory. Result set is the page's employees only.
        var remarks = await _db.AdditionalRemarksInfo
            .AsNoTracking()
            .Where(a => empIds.Contains(a.EmployeeID)
                && !a.IsConfidential
                && a.AdditionalRemarks != null
                && a.AdditionalRemarks != "")
            .OrderBy(a => a.EmployeeID)
            .ThenBy(a => a.AdditionalRemarksId)
            .Select(a => new { a.EmployeeID, a.AdditionalRemarks })
            .ToListAsync(cancellationToken);

        var byEmp = remarks
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var texts = g.Select(x => x.AdditionalRemarks.Trim())
                                 .Where(t => t.Length > 0)
                                 .ToList();
                    if (texts.Count == 0) return string.Empty;
                    if (texts.Count == 1) return texts[0];
                    return string.Join("\n", texts.Select(t => $"• {t}"));
                });

        foreach (var row in rows)
        {
            row.AdditionalRemarks = byEmp.TryGetValue(row.EmployeeId, out var text) ? text : string.Empty;
        }

        return rows;
    }
}
