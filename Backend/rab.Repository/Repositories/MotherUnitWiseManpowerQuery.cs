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

public class MotherUnitWiseManpowerQuery : IMotherUnitWiseManpowerQuery
{
    private readonly Entity _db;

    public MotherUnitWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<MotherUnitOrgOption>> GetMotherOrgOptionsAsync(CancellationToken ct = default)
    {
        return await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == null && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .Select(o => new MotherUnitOrgOption
            {
                OrgId     = o.OrgId,
                OrgName   = o.OrgNameEN ?? string.Empty,
                OrgNameBN = o.OrgNameBN ?? string.Empty
            })
            .ToListAsync(ct);
    }

    public Task<MotherUnitWiseManpowerResponse> GetMotherUnitWiseManpowerAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
        => GetCoreAsync(orgId, allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameColumns: false, ct);

    public Task<MotherUnitWiseManpowerResponse> GetMotherUnitWiseManpowerByEquivalentNameAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
        => GetCoreAsync(orgId, allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameColumns: true, ct);

    private async Task<MotherUnitWiseManpowerResponse> GetCoreAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId,
        bool useEquivalentNameColumns,
        CancellationToken ct = default)
    {
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        // All member-types selected ⇒ unrestricted. Saves the title-scope clutter.
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }

        // 1. The selected mother organisation
        var motherOrg = await _db.MotherOrg
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrgId == orgId, ct);

        if (motherOrg == null)
            return new MotherUnitWiseManpowerResponse();

        // 2. Ranks for this mother org (columns). When member-type access is
        //    configured, only show ranks whose ParentCodeId (EmployeeType) is allowed.
        var ranksQuery = _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "MotherOrgRank" && c.OrgId == orgId && c.Status == true);
        if (allowedMemberTypeIds != null)
            ranksQuery = ranksQuery.Where(c => c.ParentCodeId != null && allowedMemberTypeIds.Contains(c.ParentCodeId.Value));

        // Order columns by member type (rank's ParentCodeId = EmployeeType) sort order
        // first, then by the rank's own sort order within each member type.
        var memberTypeOrder = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status == true)
            .Select(c => new { c.CodeId, c.SortOrder })
            .ToDictionaryAsync(c => c.CodeId, c => c.SortOrder ?? int.MaxValue, ct);

        var ranks = (await ranksQuery.ToListAsync(ct))
            .OrderBy(c => c.ParentCodeId != null
                ? memberTypeOrder.GetValueOrDefault(c.ParentCodeId.Value, int.MaxValue)
                : int.MaxValue)
            .ThenBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToList();

        // Columns: MotherOrgRank by default, or EquivalentName (via RankEquivalent) when requested.
        // columnKeyByRank maps each employee rank → its column id so Held can be re-keyed below.
        List<MotherUnitRankColumn> rankColumns;
        Dictionary<int, int> columnKeyByRank;
        if (useEquivalentNameColumns)
        {
            var rankEquivalents = await _db.RankEquivalent.AsNoTracking().ToListAsync(ct);
            var rankToEquivalent = rankEquivalents
                .GroupBy(r => r.MotherOrgRankId)
                .ToDictionary(g => g.Key, g => g.First().EquivalentNameID);
            var seniorityByEquivalent = rankEquivalents
                .Where(r => r.SortOrder != null)
                .GroupBy(r => r.EquivalentNameID)
                .ToDictionary(g => g.Key, g => g.Min(r => r.SortOrder!.Value));

            var eqvNames = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "EquivalentName" && c.Status == true)
                .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN, c.SortOrder })
                .ToListAsync(ct);
            var eqvNameById = eqvNames.ToDictionary(c => c.CodeId, c => (en: c.CodeValueEN ?? string.Empty, bn: c.CodeValueBN ?? string.Empty));
            var eqvCodeSort = eqvNames.ToDictionary(c => c.CodeId, c => c.SortOrder ?? int.MaxValue);

            columnKeyByRank = new Dictionary<int, int>();
            var eqvIds = new HashSet<int>();
            foreach (var r in ranks)
            {
                if (!rankToEquivalent.TryGetValue(r.CodeId, out var eqId)) continue;
                columnKeyByRank[r.CodeId] = eqId;
                eqvIds.Add(eqId);
            }

            rankColumns = eqvIds
                .OrderBy(id => seniorityByEquivalent.GetValueOrDefault(id, eqvCodeSort.GetValueOrDefault(id, int.MaxValue)))
                .ThenBy(id => eqvNameById.GetValueOrDefault(id).en)
                .Select(id => new MotherUnitRankColumn
                {
                    RankId     = id,
                    RankName   = eqvNameById.GetValueOrDefault(id).en,
                    RankNameBN = eqvNameById.GetValueOrDefault(id).bn
                })
                .ToList();
        }
        else
        {
            rankColumns = ranks.Select(r => new MotherUnitRankColumn
            {
                RankId     = r.CodeId,
                RankName   = r.CodeValueEN ?? string.Empty,
                RankNameBN = r.CodeValueBN ?? string.Empty
            }).ToList();
            columnKeyByRank = ranks.ToDictionary(r => r.CodeId, r => r.CodeId);
        }

        // 3. Child units (mother units) under this mother org
        var childUnits = await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == orgId && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .ToListAsync(ct);

        var childUnitIds = childUnits.Select(u => u.OrgId).ToHashSet();

        // 3a. Resolve RAB-Unit access scoping. Held = employees whose currently-active
        // PreviousRABServiceInfo points at one of the user's allowed RAB Units.
        // Also resolve display names for the scope chip in the UI/exports.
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

        // Resolve held employees from the FINAL RAB closure (access ∩ filter). OR-chain
        // across every hierarchy level so a Branch/Wing/Section pick matches employees
        // placed beneath it. Empty closure ⇒ no held members.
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

        // 3b. Resolve member-type display names for the scope chip.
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

        // 4. Held: COUNT EmployeeInfo WHERE PostingStatus = Servings, grouped by (LastMotherUnit, Rank)
        //    OrgId = mother org, LastMotherUnit = child unit (posting unit)
        //    Filter by OrgId = selected mother org AND LastMotherUnit in child unit list
        var heldQuery = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings
                     && e.OrgId == orgId
                     && e.LastMotherUnit != null
                     && e.Rank  != null
                     && childUnitIds.Contains(e.LastMotherUnit!.Value));

        if (allowedEmployeeIds != null)
            heldQuery = allowedEmployeeIds.Count == 0
                ? heldQuery.Where(_ => false)
                : heldQuery.Where(e => allowedEmployeeIds.Contains(e.EmployeeID));
        if (allowedMemberTypeIds != null)
            heldQuery = heldQuery.Where(e => e.MemberType != null && allowedMemberTypeIds.Contains(e.MemberType.Value));

        var heldRaw = await heldQuery
            .GroupBy(e => new { UnitId = e.LastMotherUnit!.Value, RankId = e.Rank!.Value })
            .Select(g => new { g.Key.UnitId, g.Key.RankId, Count = g.Count() })
            .ToListAsync(ct);

        // Re-key held counts from (Unit, MotherOrgRank) to (Unit, ColumnId).
        var heldDict = new Dictionary<(int, int), int>();
        foreach (var x in heldRaw)
        {
            if (!columnKeyByRank.TryGetValue(x.RankId, out var colId)) continue;
            var key = (x.UnitId, colId);
            heldDict[key] = heldDict.GetValueOrDefault(key) + x.Count;
        }

        // 5. Build unit rows
        var unitRows = new List<MotherUnitRow>();
        var columnTotals = rankColumns.ToDictionary(r => r.RankId, _ => 0);
        int grandTotal = 0;

        foreach (var unit in childUnits)
        {
            var row = new MotherUnitRow
            {
                UnitId     = unit.OrgId,
                UnitName   = unit.OrgNameEN ?? string.Empty,
                UnitNameBN = unit.OrgNameBN ?? string.Empty
            };

            int rowTotal = 0;
            foreach (var rank in rankColumns)
            {
                int count = heldDict.GetValueOrDefault((unit.OrgId, rank.RankId));
                row.RankCounts[rank.RankId] = count;
                rowTotal += count;
                columnTotals[rank.RankId] += count;
            }
            row.Total = rowTotal;
            grandTotal += rowTotal;
            unitRows.Add(row);
        }

        return new MotherUnitWiseManpowerResponse
        {
            OrgId      = motherOrg.OrgId,
            OrgName    = motherOrg.OrgNameEN ?? string.Empty,
            OrgNameBN  = motherOrg.OrgNameBN ?? string.Empty,
            Ranks      = rankColumns,
            Units      = unitRows,
            Totals     = columnTotals,
            GrandTotal = grandTotal,
            AccessibleRabUnitNames      = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
            AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
            AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN
        };
    }

    /// <summary>
    /// Expands seed CommonCode IDs to include every descendant via ParentCodeId,
    /// breadth-first. Mirrors the helper in sibling query files.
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
