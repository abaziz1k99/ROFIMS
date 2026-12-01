using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Repositories;

public class ManpowerSummaryQuery : IManpowerSummaryQuery
{
    private readonly Entity _db;

    public ManpowerSummaryQuery(Entity db)
    {
        _db = db;
    }

    public Task<ManpowerSummaryResponse> GetManpowerSummaryAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? allowedRabCodeClosure = null,
        CancellationToken ct = default)
        => GetCoreAsync(allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameAuth: false, allowedRabCodeClosure, ct);

    public Task<ManpowerSummaryResponse> GetManpowerSummaryByEquivalentNameAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? allowedRabCodeClosure = null,
        CancellationToken ct = default)
        => GetCoreAsync(allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameAuth: true, allowedRabCodeClosure, ct);

    private async Task<ManpowerSummaryResponse> GetCoreAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId,
        bool useEquivalentNameAuth,
        List<int>? allowedRabCodeClosure,
        CancellationToken ct = default)
    {
        // Normalise empty → null (treat as unrestricted on that axis) so the
        // query can short-circuit cleanly.
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        // If the caller's member-type allowlist covers EVERY active EmployeeType
        // common code, treat it as unrestricted. The admin checked every box,
        // which is semantically identical to "no restriction" — so we skip the
        // filter (small perf win) and the title scope line stays hidden on the
        // UI ("Member Types: Civil, DAD, Officer, ORs" would just clutter the
        // header when it's effectively the same as having no member-type rule).
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }
        // 1. Active mother organisations only (ParentOrg == null — mirrors GetAllActiveMotherOrgs)
        var orgs = await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == null && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .ToListAsync(ct);

        // 2a. Resolve the org-tree closure used for Auth / Held scoping.
        // Prefer the pre-computed descendant closure from the controller (same
        // source as presently-serving member queries); fall back to expanding
        // the raw selected nodes when no closure was supplied.
        List<int>? allowedRabCodeIds = null;
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (allowedRabCodeClosure is { Count: > 0 })
        {
            allowedRabCodeIds = allowedRabCodeClosure;
        }
        else if (allowedRabUnitIds is { Count: > 0 })
        {
            allowedRabCodeIds = await ExpandToDescendantCodeIdsAsync(allowedRabUnitIds, ct);
        }

        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            var unitMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedRabUnitIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);

            accessibleUnitNamesEN = unitMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleUnitNamesBN = unitMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // 2a-c. User-chosen org-tree node filter (Unit/Wing/Branch/…). Expand the
        // picked node to its descendant closure and intersect with the access
        // closure so the user can never widen beyond their granted scope:
        //   - access null, filter set  → filter closure
        //   - access set,  filter null → access closure (unchanged)
        //   - both set                 → intersection (empty ⇒ no visible rows)
        if (filterRabCodeId is int filterId && filterId > 0)
        {
            var filterClosure = await ExpandToDescendantCodeIdsAsync(new List<int> { filterId }, ct);
            allowedRabCodeIds = allowedRabCodeIds == null
                ? filterClosure
                : allowedRabCodeIds.Intersect(filterClosure).ToList();
        }

        // 2a-b. If member-type access is configured, resolve the allowed
        // MotherOrgRank CodeIds (rank → ParentCodeId = MemberType). The Auth
        // figure pulls from VacancyDistribution which references MotherOrgRankId,
        // not MemberType directly, so we need this rank → member-type mapping.
        // We also fetch member-type display names so the UI can list them in
        // the title scope line.
        List<int>? allowedMotherOrgRankIds = null;
        List<string>? accessibleMemberTypeNamesEN = null;
        List<string>? accessibleMemberTypeNamesBN = null;
        if (allowedMemberTypeIds != null)
        {
            allowedMotherOrgRankIds = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "MotherOrgRank"
                            && c.ParentCodeId != null
                            && allowedMemberTypeIds.Contains(c.ParentCodeId.Value))
                .Select(c => c.CodeId)
                .ToListAsync(ct);

            var mtMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedMemberTypeIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            accessibleMemberTypeNamesEN = mtMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleMemberTypeNamesBN = mtMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // 2b. Auth: SUM VacancyDistribution.Quantity per OrgId, optionally restricted to
        // RABCodeIds inside the user's accessible unit subtree AND/OR to
        // MotherOrgRankIds that belong to the user's accessible member types.
        //
        // useEquivalentNameAuth=true sources Auth from the equivalent-name man-power
        // setup (EquivalentNameVacancyDistribution) instead. EquivalentName codes have
        // no rank→member-type linkage, so the member-type restriction does NOT apply
        // to Auth in that mode — only the RAB-unit/node scope does. (Held/PostingIn/
        // PostingOut below still honour member-type as usual.)
        List<dynamic> authByOrg;
        if (useEquivalentNameAuth)
        {
            var eqvAuthQuery = _db.EquivalentNameVacancyDistribution.AsNoTracking();
            if (allowedRabCodeIds != null)
                eqvAuthQuery = allowedRabCodeIds.Count == 0
                    ? eqvAuthQuery.Where(_ => false)
                    : eqvAuthQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));

            authByOrg = (await eqvAuthQuery
                .GroupBy(v => v.OrgId)
                .Select(g => new { OrgId = g.Key, Auth = g.Sum(v => v.Quantity) })
                .ToListAsync(ct)).Cast<dynamic>().ToList();
        }
        else
        {
            var authQuery = _db.MotherOrgRankVacancyDistribution.AsNoTracking();
            if (allowedRabCodeIds != null)
                authQuery = allowedRabCodeIds.Count == 0
                    ? authQuery.Where(_ => false)
                    : authQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));
            if (allowedMotherOrgRankIds != null)
                authQuery = allowedMotherOrgRankIds.Count == 0
                    ? authQuery.Where(_ => false)
                    : authQuery.Where(v => allowedMotherOrgRankIds.Contains(v.MotherOrgRankId));

            authByOrg = (await authQuery
                .GroupBy(v => v.OrgId)
                .Select(g => new { OrgId = g.Key, Auth = g.Sum(v => v.Quantity) })
                .ToListAsync(ct)).Cast<dynamic>().ToList();
        }
        var authDict = authByOrg.ToDictionary(x => (int)x.OrgId, x => (int)x.Auth);

        // 3. Held: COUNT presently-serving members grouped by mother org.
        // Uses vw_EmployeeServiceOverview with the same org-tree OR-chain as the
        // presently-serving list / dashboard KPI so Held aligns with access scope.
        List<int>? allowedEmployeeIds = null;
        if (allowedRabCodeIds != null && allowedRabCodeIds.Count == 0)
        {
            allowedEmployeeIds = new List<int>();
        }
        else if (allowedRabCodeIds != null && allowedRabCodeIds.Count > 0)
        {
            allowedEmployeeIds = await _db.VwEmployeeServiceOverview
                .AsNoTracking()
                .Where(v => v.PostingStatus == PostingStatus.Servings
                            && (
                                   (v.OrganogramPlacementCodeId != null && allowedRabCodeIds.Contains(v.OrganogramPlacementCodeId.Value))
                                || (v.RABSubSectionCodeId       != null && allowedRabCodeIds.Contains(v.RABSubSectionCodeId.Value))
                                || (v.RABSectionCodeId          != null && allowedRabCodeIds.Contains(v.RABSectionCodeId.Value))
                                || (v.RABSubBranchCodeId        != null && allowedRabCodeIds.Contains(v.RABSubBranchCodeId.Value))
                                || (v.RABBranchCodeId           != null && allowedRabCodeIds.Contains(v.RABBranchCodeId.Value))
                                || (v.RABWingCodeId             != null && allowedRabCodeIds.Contains(v.RABWingCodeId.Value))
                                || (v.RABUnitId                 != null && allowedRabCodeIds.Contains(v.RABUnitId.Value))
                               ))
                .Select(v => v.EmployeeID)
                .Distinct()
                .ToListAsync(ct);
        }

        // Posting In: count of PermanentPostingJoineeDetail rows where the
        // "Added" column on /posting/new-joining-person-list is still Pending
        // (IsAddedInNewJoineeDataEntry = false), grouped by MotherOrgId.
        // New joinees have no RAB unit yet, so RAB-unit scope is not applied
        // here; member-type filter IS applied (joinee.MemberType is known
        // before the RAB placement decision).
        var postingInQuery = _db.PermanentPostingJoineeDetail
            .AsNoTracking()
            .Where(j => !j.IsAddedInNewJoineeDataEntry && j.MotherOrgId != null);
        if (allowedMemberTypeIds != null)
            postingInQuery = postingInQuery.Where(j => j.MemberType != null && allowedMemberTypeIds.Contains(j.MemberType.Value));

        var postingInByOrg = await postingInQuery
            .GroupBy(j => j.MotherOrgId!.Value)
            .Select(g => new { OrgId = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var postingInDict = postingInByOrg.ToDictionary(x => x.OrgId, x => x.Count);

        // No matching employees → held = 0 for every org. Skip the held + posting-out
        // queries entirely; Posting In is still surfaced (joinees aren't RAB-unit scoped).
        if (allowedEmployeeIds != null && allowedEmployeeIds.Count == 0)
        {
            var emptyRows = orgs.Select(org => new ManpowerSummaryRow
            {
                OrgId      = org.OrgId,
                OrgName    = org.OrgNameEN ?? string.Empty,
                OrgNameBN  = org.OrgNameBN ?? string.Empty,
                Auth       = authDict.GetValueOrDefault(org.OrgId),
                Held       = 0,
                Def        = authDict.GetValueOrDefault(org.OrgId),
                Sur        = 0,
                PostingIn  = postingInDict.GetValueOrDefault(org.OrgId),
                PostingOut = 0
            }).ToList();

            return new ManpowerSummaryResponse
            {
                Rows = emptyRows,
                Totals = new ManpowerSummaryTotals
                {
                    Auth       = emptyRows.Sum(r => r.Auth),
                    Held       = 0,
                    Def        = emptyRows.Sum(r => r.Def),
                    Sur        = 0,
                    PostingIn  = emptyRows.Sum(r => r.PostingIn),
                    PostingOut = 0
                },
                AccessibleRabUnitNames      = accessibleUnitNamesEN,
                AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
                AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
                AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN
            };
        }

        var heldQuery = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings && e.OrgId != null);

        if (allowedEmployeeIds != null)
            heldQuery = heldQuery.Where(e => allowedEmployeeIds.Contains(e.EmployeeID));
        if (allowedMemberTypeIds != null)
            heldQuery = heldQuery.Where(e => e.MemberType != null && allowedMemberTypeIds.Contains(e.MemberType.Value));

        var heldByOrg = await heldQuery
            .GroupBy(e => e.OrgId!.Value)
            .Select(g => new { OrgId = g.Key, Held = g.Count() })
            .ToListAsync(ct);
        var heldDict = heldByOrg.ToDictionary(x => x.OrgId, x => x.Held);

        // Posting Out: count of PermanentPostingMORecord rows where the posted-out
        // employee's PostingStatus != ExMember, grouped by the employee's mother org
        // (EmployeeInfo.OrgId). Mirrors what /posting/posted-out-person-list shows
        // for in-flight posting orders before the final ExMember transition fires.
        // Respects RAB-unit scope via allowedEmployeeIds.
        var postingOutQuery = from r in _db.PermanentPostingMORecord.AsNoTracking()
                              join e in _db.EmployeeInfo.AsNoTracking() on r.PostedOutEmployeeId equals e.EmployeeID
                              where e.PostingStatus != PostingStatus.ExMember && e.OrgId != null
                              select new { e.EmployeeID, OrgId = e.OrgId!.Value, e.MemberType };

        if (allowedEmployeeIds != null)
            postingOutQuery = postingOutQuery.Where(x => allowedEmployeeIds.Contains(x.EmployeeID));
        if (allowedMemberTypeIds != null)
            postingOutQuery = postingOutQuery.Where(x => x.MemberType != null && allowedMemberTypeIds.Contains(x.MemberType.Value));

        var postingOutByOrg = await postingOutQuery
            .GroupBy(x => x.OrgId)
            .Select(g => new { OrgId = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var postingOutDict = postingOutByOrg.ToDictionary(x => x.OrgId, x => x.Count);

        // 4. Build result rows
        var rows = orgs.Select(org =>
        {
            int auth = authDict.GetValueOrDefault(org.OrgId);
            int held = heldDict.GetValueOrDefault(org.OrgId);
            int def  = Math.Max(0, auth - held);
            int sur  = Math.Max(0, held - auth);

            return new ManpowerSummaryRow
            {
                OrgId      = org.OrgId,
                OrgName    = org.OrgNameEN ?? string.Empty,
                OrgNameBN  = org.OrgNameBN ?? string.Empty,
                Auth       = auth,
                Held       = held,
                Def        = def,
                Sur        = sur,
                PostingIn  = postingInDict.GetValueOrDefault(org.OrgId),
                PostingOut = postingOutDict.GetValueOrDefault(org.OrgId)
            };
        }).ToList();

        // 5. Totals
        var totals = new ManpowerSummaryTotals
        {
            Auth       = rows.Sum(r => r.Auth),
            Held       = rows.Sum(r => r.Held),
            Def        = rows.Sum(r => r.Def),
            Sur        = rows.Sum(r => r.Sur),
            PostingIn  = rows.Sum(r => r.PostingIn),
            PostingOut = rows.Sum(r => r.PostingOut)
        };

        return new ManpowerSummaryResponse
        {
            Rows = rows,
            Totals = totals,
            AccessibleRabUnitNames      = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
            AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
            AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN
        };
    }

    /// <summary>
    /// Expands a set of seed CommonCode IDs to include every descendant via ParentCodeId,
    /// breadth-first. The seed set itself is included in the result.
    /// </summary>
    private async Task<List<int>> ExpandToDescendantCodeIdsAsync(List<int> seedIds, CancellationToken ct)
    {
        var all = new HashSet<int>(seedIds);
        var frontier = new List<int>(seedIds);

        while (frontier.Count > 0)
        {
            var children = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.ParentCodeId != null && frontier.Contains(c.ParentCodeId.Value))
                .Select(c => c.CodeId)
                .ToListAsync(ct);

            var newOnes = children.Where(id => all.Add(id)).ToList();
            if (newOnes.Count == 0) break;
            frontier = newOnes;
        }

        return all.ToList();
    }
}
