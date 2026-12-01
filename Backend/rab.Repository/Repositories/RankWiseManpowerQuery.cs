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

public class RankWiseManpowerQuery : IRankWiseManpowerQuery
{
    private readonly Entity _db;

    public RankWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<RankWiseManpowerResponse> GetRankWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
    {
        // Normalise empty → null (treat as unrestricted) so the query short-circuits cleanly.
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        // If the caller's member-type allowlist covers EVERY active EmployeeType code,
        // treat it as unrestricted — admin checked every box, no point filtering or
        // cluttering the UI title with the full list.
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }

        // 1. Active mother organisations (ParentOrg == null mirrors GetAllActiveMotherOrgs)
        var orgs = await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == null && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .ToListAsync(ct);

        // 2. Ranks per org — CommonCode WHERE CodeType = "MotherOrgRank" AND OrgId = motherOrgId.
        //    This is exactly what basic-setup/mother-org-rank saves (OrgId = the mother org's ID).
        //    Load all at once and group in memory to avoid N+1 queries.
        //    When member-type access is configured, only show ranks whose ParentCodeId
        //    (i.e. EmployeeType) is in the allowed set.
        var allRanksQuery = _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "MotherOrgRank" && c.Status == true);
        if (allowedMemberTypeIds != null)
            allRanksQuery = allRanksQuery.Where(c => c.ParentCodeId != null && allowedMemberTypeIds.Contains(c.ParentCodeId.Value));

        // Order ranks by member type (rank's ParentCodeId = EmployeeType) sort order
        // first, then by the rank's own sort order within each member type.
        var memberTypeOrder = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status == true)
            .Select(c => new { c.CodeId, c.SortOrder })
            .ToDictionaryAsync(c => c.CodeId, c => c.SortOrder ?? int.MaxValue, ct);

        var allRanks = (await allRanksQuery.ToListAsync(ct))
            .OrderBy(c => c.ParentCodeId != null
                ? memberTypeOrder.GetValueOrDefault(c.ParentCodeId.Value, int.MaxValue)
                : int.MaxValue)
            .ThenBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToList();

        // ranksByOrg[orgId] = ordered list of CommonCode rows for that org
        var ranksByOrg = allRanks
            .GroupBy(c => c.OrgId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // 2a. Restrict scope (Auth + Held) to the user's accessible RAB Units when configured.
        // Auth: vacancy distribution rows whose RABCodeId is inside the unit subtree
        //       (Unit -> Wing/Branch/SubBranch/Section/SubSection).
        // Held: employees whose currently-active PreviousRABServiceInfo points at one of those units.
        // Also resolve unit display names for the scope chip in the UI/exports.
        List<int>? allowedRabCodeIds = null;
        List<int>? allowedEmployeeIds = null;
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            allowedRabCodeIds = await ExpandToDescendantCodeIdsAsync(allowedRabUnitIds, ct);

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

        // User-chosen org-tree node filter: expand to its descendant closure and
        // intersect with the access closure (filter can never widen beyond access).
        if (filterRabCodeId is int fid && fid > 0)
        {
            var filterClosure = await ExpandToDescendantCodeIdsAsync(new List<int> { fid }, ct);
            allowedRabCodeIds = allowedRabCodeIds == null
                ? filterClosure
                : allowedRabCodeIds.Intersect(filterClosure).ToList();
        }

        // Resolve the held-employee set from the FINAL RAB closure (access ∩ filter).
        // OR-chain across every hierarchy level so a Branch/Wing/Section pick matches
        // employees actually placed at that level. Empty closure ⇒ no held members.
        if (allowedRabCodeIds != null)
        {
            allowedEmployeeIds = allowedRabCodeIds.Count == 0
                ? new List<int>()
                : await _db.PreviousRABServiceInfo
                    .AsNoTracking()
                    .Where(p => p.IsCurrentlyActive
                                && (
                                       (p.RABSubSectionCodeId != null && allowedRabCodeIds.Contains(p.RABSubSectionCodeId.Value))
                                    || (p.RABSectionCodeId    != null && allowedRabCodeIds.Contains(p.RABSectionCodeId.Value))
                                    || (p.RABSubBranchCodeId  != null && allowedRabCodeIds.Contains(p.RABSubBranchCodeId.Value))
                                    || (p.RABBranchCodeId     != null && allowedRabCodeIds.Contains(p.RABBranchCodeId.Value))
                                    || (p.RABWingCodeId       != null && allowedRabCodeIds.Contains(p.RABWingCodeId.Value))
                                    || (p.RABUnitCodeId       != null && allowedRabCodeIds.Contains(p.RABUnitCodeId.Value))
                                   ))
                    .Select(p => p.EmployeeID)
                    .Distinct()
                    .ToListAsync(ct);
        }

        // 2b. Resolve the rank-id allowlist + member-type display names from the
        // member-type access set, so Auth (which keys by MotherOrgRankId, not member
        // type directly) can be narrowed without a join, and the UI can show the
        // member-type scope chip in its title.
        List<int>? allowedMotherOrgRankIds = null;
        List<string>? accessibleMemberTypeNamesEN = null;
        List<string>? accessibleMemberTypeNamesBN = null;
        if (allowedMemberTypeIds != null)
        {
            allowedMotherOrgRankIds = allRanks
                .Where(r => r.ParentCodeId != null && allowedMemberTypeIds.Contains(r.ParentCodeId.Value))
                .Select(r => r.CodeId)
                .ToList();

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

        // 3. Auth: SUM VacancyDistribution.Quantity grouped by (OrgId, MotherOrgRankId)
        var authQuery = _db.MotherOrgRankVacancyDistribution.AsNoTracking();
        if (allowedRabCodeIds != null)
            authQuery = allowedRabCodeIds.Count == 0
                ? authQuery.Where(_ => false)
                : authQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));
        if (allowedMotherOrgRankIds != null)
            authQuery = allowedMotherOrgRankIds.Count == 0
                ? authQuery.Where(_ => false)
                : authQuery.Where(v => allowedMotherOrgRankIds.Contains(v.MotherOrgRankId));

        var authRaw = await authQuery
            .GroupBy(v => new { v.OrgId, v.MotherOrgRankId })
            .Select(g => new { g.Key.OrgId, RankId = g.Key.MotherOrgRankId, Auth = g.Sum(v => v.Quantity) })
            .ToListAsync(ct);

        // 4. Held: COUNT EmployeeInfo WHERE PostingStatus = Servings grouped by (OrgId, Rank)
        var heldQuery = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings
                     && e.OrgId != null
                     && e.Rank  != null);
        if (allowedEmployeeIds != null)
            heldQuery = allowedEmployeeIds.Count == 0
                ? heldQuery.Where(_ => false)
                : heldQuery.Where(e => allowedEmployeeIds.Contains(e.EmployeeID));
        if (allowedMemberTypeIds != null)
            heldQuery = heldQuery.Where(e => e.MemberType != null && allowedMemberTypeIds.Contains(e.MemberType.Value));

        var heldRaw = await heldQuery
            .GroupBy(e => new { OrgId = e.OrgId!.Value, RankId = e.Rank!.Value })
            .Select(g => new { g.Key.OrgId, g.Key.RankId, Held = g.Count() })
            .ToListAsync(ct);

        var authDict = authRaw.ToDictionary(x => (x.OrgId, x.RankId), x => x.Auth);
        var heldDict = heldRaw.ToDictionary(x => (x.OrgId, x.RankId), x => x.Held);

        // Posted Out: count of PermanentPostingMORecord rows where the posted-out
        // employee's PostingStatus != ExMember, grouped by (EmployeeInfo.OrgId, Rank).
        // Same in-flight semantics used in the overall manpower-summary Posting Out column.
        // Respects RAB-unit scope via allowedEmployeeIds.
        var postedOutQuery = from r in _db.PermanentPostingMORecord.AsNoTracking()
                             join e in _db.EmployeeInfo.AsNoTracking() on r.PostedOutEmployeeId equals e.EmployeeID
                             where e.PostingStatus != PostingStatus.ExMember
                                && e.OrgId != null
                                && e.Rank  != null
                             select new { e.EmployeeID, OrgId = e.OrgId!.Value, RankId = e.Rank!.Value, e.MemberType };

        if (allowedEmployeeIds != null)
            postedOutQuery = allowedEmployeeIds.Count == 0
                ? postedOutQuery.Where(_ => false)
                : postedOutQuery.Where(x => allowedEmployeeIds.Contains(x.EmployeeID));
        if (allowedMemberTypeIds != null)
            postedOutQuery = postedOutQuery.Where(x => x.MemberType != null && allowedMemberTypeIds.Contains(x.MemberType.Value));

        var postedOutRaw = await postedOutQuery
            .GroupBy(x => new { x.OrgId, x.RankId })
            .Select(g => new { g.Key.OrgId, g.Key.RankId, Count = g.Count() })
            .ToListAsync(ct);
        var postedOutDict = postedOutRaw.ToDictionary(x => (x.OrgId, x.RankId), x => x.Count);

        // 5. Build one block per org
        var blocks = new List<RankWiseOrgBlock>();

        foreach (var org in orgs)
        {
            // Ranks configured for this specific org via basic-setup/mother-org-rank.
            // All of them appear; Auth and Held default to 0 when not set.
            var orgRanks = ranksByOrg.TryGetValue(org.OrgId, out var list) ? list : new List<CommonCode>();

            var rows = orgRanks.Select(rank =>
            {
                int auth   = authDict.GetValueOrDefault((org.OrgId, rank.CodeId));
                int held   = heldDict.GetValueOrDefault((org.OrgId, rank.CodeId));
                int def    = Math.Max(0, auth - held);
                int sur    = Math.Max(0, held - auth);
                double defPct = auth > 0 ? Math.Round((double)def / auth * 100.0, 1) : 0;

                return new RankWiseRankRow
                {
                    RankId     = rank.CodeId,
                    RankName   = rank.CodeValueEN ?? string.Empty,
                    RankNameBN = rank.CodeValueBN ?? string.Empty,
                    Auth       = auth,
                    Held       = held,
                    Def        = def,
                    Sur        = sur,
                    DefPct     = defPct,
                    PostedOut  = postedOutDict.GetValueOrDefault((org.OrgId, rank.CodeId))
                };
            }).ToList();

            int stAuth = rows.Sum(r => r.Auth);
            int stHeld = rows.Sum(r => r.Held);
            int stDef  = rows.Sum(r => r.Def);
            int stSur  = rows.Sum(r => r.Sur);
            int stOut  = rows.Sum(r => r.PostedOut);

            blocks.Add(new RankWiseOrgBlock
            {
                OrgId     = org.OrgId,
                OrgName   = org.OrgNameEN ?? string.Empty,
                OrgNameBN = org.OrgNameBN ?? string.Empty,
                Rows      = rows,
                Subtotal  = new RankWiseRankRow
                {
                    Auth      = stAuth,
                    Held      = stHeld,
                    Def       = stDef,
                    Sur       = stSur,
                    DefPct    = stAuth > 0 ? Math.Round((double)stDef / stAuth * 100.0, 1) : 0,
                    PostedOut = stOut
                }
            });
        }

        // 6. Grand total
        int gtAuth = blocks.Sum(b => b.Subtotal.Auth);
        int gtHeld = blocks.Sum(b => b.Subtotal.Held);
        int gtDef  = blocks.Sum(b => b.Subtotal.Def);
        int gtSur  = blocks.Sum(b => b.Subtotal.Sur);
        int gtOut  = blocks.Sum(b => b.Subtotal.PostedOut);

        return new RankWiseManpowerResponse
        {
            Orgs = blocks,
            GrandTotal = new RankWiseRankRow
            {
                Auth      = gtAuth,
                Held      = gtHeld,
                Def       = gtDef,
                Sur       = gtSur,
                DefPct    = gtAuth > 0 ? Math.Round((double)gtDef / gtAuth * 100.0, 1) : 0,
                PostedOut = gtOut
            },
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
