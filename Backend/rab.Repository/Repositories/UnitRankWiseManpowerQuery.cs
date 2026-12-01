#nullable enable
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

public class UnitRankWiseManpowerQuery : IUnitRankWiseManpowerQuery
{
    private readonly Entity _db;

    public UnitRankWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public Task<UnitRankWiseManpowerResponse> GetUnitRankWiseManpowerAsync(
        List<string> excludeEquivalentNamesEN,
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        List<int> mergeMemberTypeIds,
        List<int> filterMemberTypeIds,
        CancellationToken ct = default)
        => GetCoreAsync(excludeEquivalentNamesEN, allowedRabUnitIds, rabUnitId, mergeMemberTypeIds, filterMemberTypeIds, useEquivalentNameAuth: false, ct);

    public Task<UnitRankWiseManpowerResponse> GetUnitRankWiseManpowerByEquivalentNameAsync(
        List<string> excludeEquivalentNamesEN,
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        List<int> mergeMemberTypeIds,
        List<int> filterMemberTypeIds,
        CancellationToken ct = default)
        => GetCoreAsync(excludeEquivalentNamesEN, allowedRabUnitIds, rabUnitId, mergeMemberTypeIds, filterMemberTypeIds, useEquivalentNameAuth: true, ct);

    private async Task<UnitRankWiseManpowerResponse> GetCoreAsync(
        List<string> excludeEquivalentNamesEN,
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        List<int> mergeMemberTypeIds,
        List<int> filterMemberTypeIds,
        bool useEquivalentNameAuth,
        CancellationToken ct = default)
    {
        // Determine row-mode: by default rows are top-level CommonCode.RabUnit entries; when
        // rabUnitId is supplied, rows become the CommonCode.RabWing entries under that unit
        // (drill-down). The Held field switches from RABUnitCodeId → RABWingCodeId accordingly.
        var drillDown = rabUnitId.HasValue;

        // Member types the caller asked to MERGE into single columns (Officer/DAD/SS/...).
        // Default = empty = every rank gets its own EquivalentName column. When an EmployeeType
        // id is in this set, every rank under it collapses into one merged column for that
        // EmployeeType and the per-rank columns are hidden.
        var mergeSet = new HashSet<int>(mergeMemberTypeIds ?? new List<int>());

        // Member types the caller asked to FILTER BY (show only these). Empty = no filter = every
        // rank is a candidate column. When non-empty, only ranks whose MotherOrgRank.ParentCodeId
        // is in this set produce columns/cells — ranks with no parent are dropped too.
        var filterSet = new HashSet<int>(filterMemberTypeIds ?? new List<int>());

        // When restricted, the selected drill-down unit must be in the allowed set; otherwise
        // surface an empty (but correctly-shaped) result.
        if (drillDown
            && allowedRabUnitIds != null && allowedRabUnitIds.Count > 0
            && !allowedRabUnitIds.Contains(rabUnitId!.Value))
        {
            return EmptyResponse();
        }

        // 1. Rows: top-level RabUnit (no drill-down) or RabWing children of the selected unit.
        IQueryable<CommonCode> unitsQuery;
        if (drillDown)
        {
            unitsQuery = _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "RabWing"
                            && c.ParentCodeId == rabUnitId
                            && c.Status == true);
        }
        else
        {
            unitsQuery = _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "RabUnit" && c.ParentCodeId == null && c.Status == true);

            if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
                unitsQuery = unitsQuery.Where(c => allowedRabUnitIds.Contains(c.CodeId));
        }

        var units = await unitsQuery
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToListAsync(ct);

        var topUnitIds = units.Select(u => u.CodeId).ToList();

        // 2. Columns: either EquivalentName (rank mode) or EmployeeType (member-type mode).
        var skip = new HashSet<string>(
            (excludeEquivalentNamesEN ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim()),
            StringComparer.OrdinalIgnoreCase);

        // Always load RankEquivalent — needed for sort order in rank mode AND for the
        // MotherOrgRankId → EquivalentNameId map.
        var rankEquivalents = await _db.RankEquivalent
            .AsNoTracking()
            .ToListAsync(ct);

        // MotherOrgRankId → column id (EquivalentNameId in rank mode, EmployeeTypeId in
        // member-type mode). Populated below depending on the chosen group-by.
        Dictionary<int, int> rankToColumn;
        List<UnitRankColumn> rankColumns;

        // Load EquivalentName + every active EmployeeType (every member type is a potential
        // merged column under the new "merge-by-default" semantics) + every active MotherOrgRank.
        var equivalentNames = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EquivalentName" && c.Status == true)
            .ToListAsync(ct);

        var memberTypes = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status == true)
            .ToListAsync(ct);

        var ranksWithParent = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "MotherOrgRank" && c.Status == true)
            .Select(c => new { c.CodeId, c.ParentCodeId, c.SortOrder })
            .ToListAsync(ct);

        // Member-type filter: keep only the ranks under the selected EmployeeTypes. Everything
        // downstream (columns, Auth pivot, Held pivot) is driven by this list, so narrowing it
        // here is enough to make the report show those ranks only.
        if (filterSet.Count > 0)
        {
            ranksWithParent = ranksWithParent
                .Where(r => r.ParentCodeId != null && filterSet.Contains(r.ParentCodeId.Value))
                .ToList();
        }

        // rankId → memberTypeId (the rank's ParentCodeId).
        var memberTypeByRank = ranksWithParent
            .Where(r => r.ParentCodeId != null)
            .ToDictionary(r => r.CodeId, r => r.ParentCodeId!.Value);

        // rankId → CommonCode.SortOrder (from MotherOrgRank, used as a fallback seniority).
        var rankSortOrder = ranksWithParent
            .ToDictionary(r => r.CodeId, r => r.SortOrder ?? int.MaxValue);

        // rankId → equivalentNameId (from rank-equivalent).
        var rankToEquivalent = rankEquivalents
            .GroupBy(r => r.MotherOrgRankId)
            .ToDictionary(g => g.Key, g => g.First().EquivalentNameID);

        // Seniority per EquivalentName comes from RankEquivalent.SortOrder (MIN across mappings).
        var seniorityByEquivalent = rankEquivalents
            .Where(r => r.SortOrder != null)
            .GroupBy(r => r.EquivalentNameID)
            .ToDictionary(g => g.Key, g => g.Min(r => r.SortOrder!.Value));

        // Pre-build which EquivalentName ids are eligible (not in the exclude list).
        var eligibleEquivalents = equivalentNames
            .Where(c => !skip.Contains((c.CodeValueEN ?? string.Empty).Trim()))
            .ToDictionary(c => c.CodeId, c => c);

        // Build rankToColumn: when the rank's member type is in mergeSet, collapse into the
        // member-type column. Otherwise — the default — keep the per-rank EquivalentName column.
        // Ranks without a ParentCodeId fall through to EquivalentName-only mapping.
        rankToColumn = new Dictionary<int, int>();
        var usedEquivalentIds = new HashSet<int>();
        var usedMemberTypeIds = new HashSet<int>();
        var memberTypeIdSet = memberTypes.Select(c => c.CodeId).ToHashSet();
        var columnSeniority = new Dictionary<int, int>();

        // colId → member-type sort order (used as the PRIMARY column sort so columns
        // group by member type first, then by rank seniority within each member type).
        var memberTypeSortOrder = memberTypes.ToDictionary(c => c.CodeId, c => c.SortOrder ?? int.MaxValue);
        var columnMemberTypeOrder = new Dictionary<int, int>();

        // Equivalents whose ranks include any rank under a merged member type get fully absorbed
        // into that merged column — even ranks under OTHER (non-merged) member types that share
        // the equivalent fold in, so the equivalent column disappears entirely. When multiple
        // merged member types claim the same equivalent, the first one encountered wins (other
        // merged types still take their own ranks via the rank-parent path below).
        var equivalentAbsorbedBy = new Dictionary<int, int>();
        foreach (var r in ranksWithParent)
        {
            if (r.ParentCodeId == null) continue;
            if (!mergeSet.Contains(r.ParentCodeId.Value)) continue;
            if (!memberTypeIdSet.Contains(r.ParentCodeId.Value)) continue;
            if (!rankToEquivalent.TryGetValue(r.CodeId, out var eqId)) continue;
            if (!eligibleEquivalents.ContainsKey(eqId)) continue;
            if (!equivalentAbsorbedBy.ContainsKey(eqId))
                equivalentAbsorbedBy[eqId] = r.ParentCodeId.Value;
        }

        foreach (var r in ranksWithParent)
        {
            var hasEqId = rankToEquivalent.TryGetValue(r.CodeId, out var eqId)
                          && eligibleEquivalents.ContainsKey(eqId);

            int? colId = null;
            if (r.ParentCodeId != null
                && mergeSet.Contains(r.ParentCodeId.Value)
                && memberTypeIdSet.Contains(r.ParentCodeId.Value))
            {
                colId = r.ParentCodeId.Value;
                usedMemberTypeIds.Add(colId.Value);
            }
            else if (hasEqId && equivalentAbsorbedBy.TryGetValue(eqId, out var absorbedBy))
            {
                colId = absorbedBy;
                usedMemberTypeIds.Add(absorbedBy);
            }
            else if (hasEqId)
            {
                colId = eqId;
                usedEquivalentIds.Add(eqId);
            }
            if (colId == null) continue;

            rankToColumn[r.CodeId] = colId.Value;

            // Sort key: prefer RankEquivalent.SortOrder (cross-org); fall back to per-org rank sort.
            int seniority = hasEqId && seniorityByEquivalent.TryGetValue(eqId, out var s)
                ? s
                : rankSortOrder.GetValueOrDefault(r.CodeId, int.MaxValue);

            if (!columnSeniority.TryGetValue(colId.Value, out var existing) || seniority < existing)
                columnSeniority[colId.Value] = seniority;

            // Member-type sort order for this column = the (most-senior) member type of
            // its constituent ranks. Falls back to the rank's own ParentCodeId member type.
            if (r.ParentCodeId != null
                && memberTypeSortOrder.TryGetValue(r.ParentCodeId.Value, out var mtOrder))
            {
                if (!columnMemberTypeOrder.TryGetValue(colId.Value, out var existingMt) || mtOrder < existingMt)
                    columnMemberTypeOrder[colId.Value] = mtOrder;
            }
        }

        // A MERGED member-type column always sorts in its OWN member type's slot — the whole
        // point of merging is "one column that IS this member type". The MIN-across-constituents
        // rule above is right for equivalent columns but wrong here, because absorbed ranks from
        // a more-senior member type would drag the merged column out of place: merging ORs pulls
        // in the Officer rank that shares an equivalent with an ORs rank, which would otherwise
        // park the merged ORs column among the Officer columns and push DAD after it.
        // Result: Officer ranks, then DAD, then ORs, then Civil — by EmployeeType.SortOrder.
        foreach (var mtId in usedMemberTypeIds)
            columnMemberTypeOrder[mtId] = memberTypeSortOrder.GetValueOrDefault(mtId, int.MaxValue);

        // Materialise + sort columns. Merged member-type columns sit in their member type's slot;
        // equivalent columns are interleaved at the seniority of their most-senior rank.
        var memberTypeById = memberTypes.ToDictionary(c => c.CodeId, c => c);

        rankColumns = new List<UnitRankColumn>();
        foreach (var c in eligibleEquivalents.Values.Where(c => usedEquivalentIds.Contains(c.CodeId)))
        {
            rankColumns.Add(new UnitRankColumn
            {
                EquivalentNameId = c.CodeId,
                EquivalentNameEN = c.CodeValueEN ?? string.Empty,
                EquivalentNameBN = c.CodeValueBN ?? string.Empty,
                Abbreviation     = c.CommCode ?? string.Empty
            });
        }
        foreach (var mtId in usedMemberTypeIds)
        {
            if (!memberTypeById.TryGetValue(mtId, out var c)) continue;
            rankColumns.Add(new UnitRankColumn
            {
                EquivalentNameId = c.CodeId,
                EquivalentNameEN = c.CodeValueEN ?? string.Empty,
                EquivalentNameBN = c.CodeValueBN ?? string.Empty,
                Abbreviation     = c.CommCode ?? string.Empty
            });
        }

        rankColumns = rankColumns
            .OrderBy(col => columnMemberTypeOrder.GetValueOrDefault(col.EquivalentNameId, int.MaxValue))
            .ThenBy(col => columnSeniority.GetValueOrDefault(col.EquivalentNameId, int.MaxValue))
            .ThenBy(col => col.EquivalentNameId)
            .ToList();

        // Resolve the restricted-scope names for the title bar even when no rows exist.
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            var meta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedRabUnitIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            accessibleUnitNamesEN = meta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleUnitNamesBN = meta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // Early return: no rows or no columns means an empty (but correctly-shaped) response.
        if (units.Count == 0 || rankColumns.Count == 0)
        {
            return new UnitRankWiseManpowerResponse
            {
                Ranks = rankColumns,
                Units = units.Select(u => new UnitRankRow
                {
                    UnitId = u.CodeId,
                    UnitNameEN = u.CodeValueEN ?? string.Empty,
                    UnitNameBN = u.CodeValueBN ?? string.Empty,
                    Cells = rankColumns.ToDictionary(r => r.EquivalentNameId, _ => new UnitRankCell()),
                    Total = new UnitRankCell()
                }).ToList(),
                ColumnTotals = rankColumns.ToDictionary(r => r.EquivalentNameId, _ => new UnitRankCell()),
                GrandTotal = new UnitRankCell(),
                AccessibleRabUnitNames = accessibleUnitNamesEN,
                AccessibleRabUnitNamesBN = accessibleUnitNamesBN
            };
        }

        // 3. Expand each top-level RAB Unit to its full descendant CommonCode subtree
        //    (Unit → Wing → Branch → Sub-Branch → Section → Sub-Section). The vacancy
        //    distribution can sit at any of those levels, so the cell aggregation must
        //    attribute each descendant back to its top-level Unit.
        var codeIdToTopUnit = await BuildSubtreeOwnershipAsync(topUnitIds, ct);
        var allSubtreeIds = codeIdToTopUnit.Keys.ToList();

        // 4. (Rank → Column mapping already built above, scoped per groupBy mode.)

        // 5. Auth by (RowId, ColumnId).
        //
        //    Default: SUM(MotherOrgRankVacancyDistribution.Quantity), pivoting MotherOrgRankId
        //    → column via rankToColumn.
        //
        //    useEquivalentNameAuth=true: SUM(EquivalentNameVacancyDistribution.Quantity), keyed by
        //    EquivalentNameId directly — mapped to the final column (own equivalent column, or the
        //    merged member-type column when its ranks are merged) via equivalentToColumn. Excluded
        //    equivalents have no mapping and are skipped. Held (below) is unchanged.
        var authCells = new Dictionary<(int unitId, int colId), int>();
        if (useEquivalentNameAuth)
        {
            // equivalentNameId → final column id, derived from the already-built rank assignment
            // (every rank sharing an equivalent maps to the same column).
            var equivalentToColumn = new Dictionary<int, int>();
            foreach (var r in ranksWithParent)
            {
                if (!rankToEquivalent.TryGetValue(r.CodeId, out var eqId)) continue;
                if (!rankToColumn.TryGetValue(r.CodeId, out var colId)) continue;
                equivalentToColumn[eqId] = colId;
            }

            var eqvAuthRowsRaw = await _db.EquivalentNameVacancyDistribution
                .AsNoTracking()
                .Where(v => allSubtreeIds.Contains(v.RABCodeId))
                .Select(v => new { v.RABCodeId, v.EquivalentNameId, v.Quantity })
                .ToListAsync(ct);

            foreach (var row in eqvAuthRowsRaw)
            {
                if (!codeIdToTopUnit.TryGetValue(row.RABCodeId, out var topUnitId)) continue;
                if (!equivalentToColumn.TryGetValue(row.EquivalentNameId, out var colId)) continue;
                (int, int) key = (topUnitId, colId);
                authCells[key] = authCells.GetValueOrDefault(key) + row.Quantity;
            }
        }
        else
        {
            var authRowsRaw = await _db.MotherOrgRankVacancyDistribution
                .AsNoTracking()
                .Where(v => allSubtreeIds.Contains(v.RABCodeId))
                .Select(v => new { v.RABCodeId, v.MotherOrgRankId, v.Quantity })
                .ToListAsync(ct);

            foreach (var row in authRowsRaw)
            {
                if (!codeIdToTopUnit.TryGetValue(row.RABCodeId, out var topUnitId)) continue;
                if (!rankToColumn.TryGetValue(row.MotherOrgRankId, out var colId)) continue;
                (int, int) key = (topUnitId, colId);
                authCells[key] = authCells.GetValueOrDefault(key) + row.Quantity;
            }
        }

        // 6. Held: COUNT(serving employees) by (RowId, EquivalentNameId).
        //    For top-level mode, the row matches PreviousRABServiceInfo.RABUnitCodeId.
        //    For wing drill-down, the row matches PreviousRABServiceInfo.RABWingCodeId.
        //    Rank always comes from EmployeeInfo.Rank (a MotherOrgRankId).
        var topUnitSet = topUnitIds.ToHashSet();

        // EmployeeID → row id (top-level RAB Unit OR wing under selected unit) for the active posting.
        var activePostings = drillDown
            ? await _db.PreviousRABServiceInfo
                .AsNoTracking()
                .Where(p => p.IsCurrentlyActive
                            && p.RABWingCodeId != null
                            && topUnitSet.Contains(p.RABWingCodeId.Value))
                .Select(p => new { p.EmployeeID, UnitId = p.RABWingCodeId!.Value })
                .ToListAsync(ct)
            : await _db.PreviousRABServiceInfo
                .AsNoTracking()
                .Where(p => p.IsCurrentlyActive
                            && p.RABUnitCodeId != null
                            && topUnitSet.Contains(p.RABUnitCodeId.Value))
                .Select(p => new { p.EmployeeID, UnitId = p.RABUnitCodeId!.Value })
                .ToListAsync(ct);

        var employeeUnit = activePostings
            .GroupBy(p => p.EmployeeID)
            .ToDictionary(g => g.Key, g => g.First().UnitId);

        var heldEmployeeIds = employeeUnit.Keys.ToList();

        var heldRowsRaw = heldEmployeeIds.Count == 0
            ? new List<(int EmployeeID, int Rank)>()
            : (await _db.EmployeeInfo
                .AsNoTracking()
                .Where(e => e.PostingStatus == PostingStatus.Servings
                            && e.Rank != null
                            && heldEmployeeIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, Rank = e.Rank!.Value })
                .ToListAsync(ct))
                .Select(x => (x.EmployeeID, x.Rank))
                .ToList();

        var heldCells = new Dictionary<(int unitId, int colId), int>();
        foreach (var row in heldRowsRaw)
        {
            if (!employeeUnit.TryGetValue(row.EmployeeID, out var unitId)) continue;
            if (!rankToColumn.TryGetValue(row.Rank, out var colId)) continue;
            (int, int) key = (unitId, colId);
            heldCells[key] = heldCells.GetValueOrDefault(key) + 1;
        }

        // 7. Assemble unit rows.
        var unitRows = new List<UnitRankRow>(units.Count);
        var columnTotals = rankColumns.ToDictionary(r => r.EquivalentNameId, _ => new UnitRankCell());
        var grandTotal = new UnitRankCell();

        foreach (var u in units)
        {
            var cells = new Dictionary<int, UnitRankCell>(rankColumns.Count);
            int rowAuth = 0, rowHeld = 0;
            foreach (var col in rankColumns)
            {
                int auth = authCells.GetValueOrDefault((u.CodeId, col.EquivalentNameId));
                int held = heldCells.GetValueOrDefault((u.CodeId, col.EquivalentNameId));
                cells[col.EquivalentNameId] = new UnitRankCell { Auth = auth, Held = held };
                rowAuth += auth;
                rowHeld += held;

                var colTotal = columnTotals[col.EquivalentNameId];
                colTotal.Auth += auth;
                colTotal.Held += held;
            }

            unitRows.Add(new UnitRankRow
            {
                UnitId = u.CodeId,
                UnitNameEN = u.CodeValueEN ?? string.Empty,
                UnitNameBN = u.CodeValueBN ?? string.Empty,
                Cells = cells,
                Total = new UnitRankCell { Auth = rowAuth, Held = rowHeld }
            });

            grandTotal.Auth += rowAuth;
            grandTotal.Held += rowHeld;
        }

        return new UnitRankWiseManpowerResponse
        {
            Ranks = rankColumns,
            Units = unitRows,
            ColumnTotals = columnTotals,
            GrandTotal = grandTotal,
            AccessibleRabUnitNames = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN = accessibleUnitNamesBN
        };
    }

    /// <summary>
    /// Shape-preserving empty response used when the caller is restricted away from the
    /// selected drill-down target.
    /// </summary>
    private static UnitRankWiseManpowerResponse EmptyResponse() => new()
    {
        Ranks = [],
        Units = [],
        ColumnTotals = [],
        GrandTotal = new UnitRankCell()
    };

    /// <summary>
    /// Returns a map "any CommonCode id in the subtree → the top-level RAB Unit id it belongs to".
    /// The seed unit ids are included as identity entries. Walks ParentCodeId breadth-first.
    /// </summary>
    private async Task<Dictionary<int, int>> BuildSubtreeOwnershipAsync(List<int> topUnitIds, CancellationToken ct)
    {
        var owner = topUnitIds.ToDictionary(id => id, id => id);
        var frontier = new List<int>(topUnitIds);

        while (frontier.Count > 0)
        {
            var children = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.ParentCodeId != null && frontier.Contains(c.ParentCodeId.Value))
                .Select(c => new { c.CodeId, ParentCodeId = c.ParentCodeId!.Value })
                .ToListAsync(ct);

            var nextFrontier = new List<int>();
            foreach (var child in children)
            {
                if (owner.ContainsKey(child.CodeId)) continue;
                if (!owner.TryGetValue(child.ParentCodeId, out var top)) continue;
                owner[child.CodeId] = top;
                nextFrontier.Add(child.CodeId);
            }

            if (nextFrontier.Count == 0) break;
            frontier = nextFrontier;
        }

        return owner;
    }
}
