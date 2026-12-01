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

/// <summary>
/// Equivalent-name variant of the rank-wise manpower report. Mirrors
/// <see cref="RankWiseManpowerQuery"/> but:
///   - rows = EquivalentName (per org), not MotherOrgRank;
///   - Auth comes from EquivalentNameVacancyDistribution (no member-type filter,
///     since EquivalentName carries no member-type link — RAB-unit/node scope still applies);
///   - Held / Posted Out map each employee's MotherOrgRank to its EquivalentName via RankEquivalent.
/// Reuses the RankWiseManpowerResponse view models.
/// </summary>
public class EquivalentNameWiseManpowerQuery : IEquivalentNameWiseManpowerQuery
{
    private readonly Entity _db;

    public EquivalentNameWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<RankWiseManpowerResponse> GetEquivalentNameWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
    {
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }

        // 1. Active mother organisations.
        var orgs = await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == null && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .ToListAsync(ct);

        // 2. EquivalentName master (id → names) + the rank→equivalent map.
        var equivalentNames = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EquivalentName" && c.Status == true)
            .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN, c.SortOrder })
            .ToListAsync(ct);
        var eqvNameById = equivalentNames.ToDictionary(
            c => c.CodeId, c => (en: c.CodeValueEN ?? string.Empty, bn: c.CodeValueBN ?? string.Empty));
        var eqvCodeSortOrder = equivalentNames.ToDictionary(c => c.CodeId, c => c.SortOrder ?? int.MaxValue);

        var rankEquivalents = await _db.RankEquivalent.AsNoTracking().ToListAsync(ct);
        // MotherOrgRankId → EquivalentNameId (employee rank pivots to equivalent name).
        var rankToEquivalent = rankEquivalents
            .GroupBy(r => r.MotherOrgRankId)
            .ToDictionary(g => g.Key, g => g.First().EquivalentNameID);
        // Seniority per EquivalentName from RankEquivalent.SortOrder (MIN across mappings).
        var seniorityByEquivalent = rankEquivalents
            .Where(r => r.SortOrder != null)
            .GroupBy(r => r.EquivalentNameID)
            .ToDictionary(g => g.Key, g => g.Min(r => r.SortOrder!.Value));
        // EquivalentName ids mapped per mother org (rows seed).
        var equivalentsByOrg = rankEquivalents
            .GroupBy(r => r.MotherOrgId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.EquivalentNameID).Distinct().ToHashSet());

        // 2a. RAB-unit / node scope (same as rank-wise).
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

        if (filterRabCodeId is int fid && fid > 0)
        {
            var filterClosure = await ExpandToDescendantCodeIdsAsync(new List<int> { fid }, ct);
            allowedRabCodeIds = allowedRabCodeIds == null
                ? filterClosure
                : allowedRabCodeIds.Intersect(filterClosure).ToList();
        }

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

        // Member-type display names for the scope chip (Held/PostedOut still filter by it).
        List<string>? accessibleMemberTypeNamesEN = null;
        List<string>? accessibleMemberTypeNamesBN = null;
        if (allowedMemberTypeIds != null)
        {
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

        // 3. Auth: SUM EquivalentNameVacancyDistribution.Quantity grouped by (OrgId, EquivalentNameId).
        var authQuery = _db.EquivalentNameVacancyDistribution.AsNoTracking();
        if (allowedRabCodeIds != null)
            authQuery = allowedRabCodeIds.Count == 0
                ? authQuery.Where(_ => false)
                : authQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));

        var authRaw = await authQuery
            .GroupBy(v => new { v.OrgId, v.EquivalentNameId })
            .Select(g => new { g.Key.OrgId, EqvId = g.Key.EquivalentNameId, Auth = g.Sum(v => v.Quantity) })
            .ToListAsync(ct);
        var authDict = authRaw.ToDictionary(x => (x.OrgId, x.EqvId), x => x.Auth);

        // 4. Held: COUNT EmployeeInfo Servings grouped by (OrgId, MotherOrgRank), then remap to equivalent.
        var heldQuery = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings && e.OrgId != null && e.Rank != null);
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
        var heldDict = RemapByEquivalent(heldRaw.Select(x => (x.OrgId, x.RankId, x.Held)), rankToEquivalent);

        // Posted Out: same in-flight semantics, remapped to equivalent.
        var postedOutQuery = from r in _db.PermanentPostingMORecord.AsNoTracking()
                             join e in _db.EmployeeInfo.AsNoTracking() on r.PostedOutEmployeeId equals e.EmployeeID
                             where e.PostingStatus != PostingStatus.ExMember && e.OrgId != null && e.Rank != null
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
        var postedOutDict = RemapByEquivalent(postedOutRaw.Select(x => (x.OrgId, x.RankId, x.Count)), rankToEquivalent);

        // 5. One block per org. Row set = equivalents mapped to the org ∪ those with Auth/Held/PostedOut.
        var blocks = new List<RankWiseOrgBlock>();
        foreach (var org in orgs)
        {
            var eqvIds = new HashSet<int>();
            if (equivalentsByOrg.TryGetValue(org.OrgId, out var mapped)) eqvIds.UnionWith(mapped);
            eqvIds.UnionWith(authDict.Keys.Where(k => k.Item1 == org.OrgId).Select(k => k.Item2));
            eqvIds.UnionWith(heldDict.Keys.Where(k => k.Item1 == org.OrgId).Select(k => k.Item2));
            eqvIds.UnionWith(postedOutDict.Keys.Where(k => k.Item1 == org.OrgId).Select(k => k.Item2));

            var orderedEqvIds = eqvIds
                .OrderBy(id => seniorityByEquivalent.GetValueOrDefault(id, eqvCodeSortOrder.GetValueOrDefault(id, int.MaxValue)))
                .ThenBy(id => eqvNameById.GetValueOrDefault(id).en)
                .ToList();

            var rows = orderedEqvIds.Select(eqvId =>
            {
                int auth = authDict.GetValueOrDefault((org.OrgId, eqvId));
                int held = heldDict.GetValueOrDefault((org.OrgId, eqvId));
                int def  = Math.Max(0, auth - held);
                int sur  = Math.Max(0, held - auth);
                double defPct = auth > 0 ? Math.Round((double)def / auth * 100.0, 1) : 0;
                var names = eqvNameById.GetValueOrDefault(eqvId);
                return new RankWiseRankRow
                {
                    RankId     = eqvId,
                    RankName   = names.en,
                    RankNameBN = names.bn,
                    Auth       = auth,
                    Held       = held,
                    Def        = def,
                    Sur        = sur,
                    DefPct     = defPct,
                    PostedOut  = postedOutDict.GetValueOrDefault((org.OrgId, eqvId))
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

    /// <summary>Re-key per-(org, MotherOrgRank) counts to per-(org, EquivalentName) using the rank→equivalent map.</summary>
    private static Dictionary<(int, int), int> RemapByEquivalent(
        IEnumerable<(int OrgId, int RankId, int Count)> rows,
        Dictionary<int, int> rankToEquivalent)
    {
        var dict = new Dictionary<(int, int), int>();
        foreach (var r in rows)
        {
            if (!rankToEquivalent.TryGetValue(r.RankId, out var eqvId)) continue; // unmapped rank → skip
            var key = (r.OrgId, eqvId);
            dict[key] = dict.GetValueOrDefault(key) + r.Count;
        }
        return dict;
    }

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
