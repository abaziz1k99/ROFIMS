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

public class TradeWiseManpowerQuery : ITradeWiseManpowerQuery
{
    private readonly Entity _db;

    public TradeWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<CorpsOption>> GetCorpsOptionsAsync(int orgId, CancellationToken ct = default)
    {
        return await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "Corps" && c.OrgId == orgId && c.Status == true)
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .Select(c => new CorpsOption
            {
                CorpsId     = c.CodeId,
                CorpsName   = c.CodeValueEN ?? string.Empty,
                CorpsNameBN = c.CodeValueBN ?? string.Empty
            })
            .ToListAsync(ct);
    }

    public Task<TradeWiseManpowerResponse> GetTradeWiseManpowerAsync(
        int orgId,
        int? corpsId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default)
        => GetCoreAsync(orgId, corpsId, allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, mergeMemberTypeIds, useEquivalentNameColumns: false, ct);

    public Task<TradeWiseManpowerResponse> GetTradeWiseManpowerByEquivalentNameAsync(
        int orgId,
        int? corpsId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default)
        => GetCoreAsync(orgId, corpsId, allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, mergeMemberTypeIds, useEquivalentNameColumns: true, ct);

    private async Task<TradeWiseManpowerResponse> GetCoreAsync(
        int orgId,
        int? corpsId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId,
        List<int>? mergeMemberTypeIds,
        bool useEquivalentNameColumns,
        CancellationToken ct = default)
    {
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        // All member-types selected ⇒ unrestricted.
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }

        // 1. Mother organisation
        var motherOrg = await _db.MotherOrg
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrgId == orgId, ct);

        if (motherOrg == null)
            return new TradeWiseManpowerResponse();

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

            // Only equivalents mapped from this org's (member-type-filtered) ranks become columns.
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

        // 2a. Merge: collapse every rank under a selected EmployeeType into a single column
        //     named after that member type. Applied AFTER the per-mode columns are built so
        //     both column modes (MotherOrgRank and EquivalentName) share one code path, and
        //     BEFORE Held is re-keyed / totals are summed so the counts fold in automatically.
        var mergeSet = new HashSet<int>(mergeMemberTypeIds ?? new List<int>());
        if (mergeSet.Count > 0)
        {
            var memberTypeByRank = ranks
                .Where(r => r.ParentCodeId != null)
                .ToDictionary(r => r.CodeId, r => r.ParentCodeId!.Value);

            // Column ids claimed by at least one merged rank get absorbed wholesale. This
            // matters in EquivalentName mode, where one column can be shared by a merged and
            // a non-merged rank: the column disappears into the merged one rather than the
            // shared ranks being counted in both. First merged member type to claim it wins.
            var absorbedBy = new Dictionary<int, int>();   // old column id → member type id
            foreach (var r in ranks)
            {
                if (!memberTypeByRank.TryGetValue(r.CodeId, out var mtId)) continue;
                if (!mergeSet.Contains(mtId)) continue;
                if (!columnKeyByRank.TryGetValue(r.CodeId, out var oldCol)) continue;
                if (!absorbedBy.ContainsKey(oldCol)) absorbedBy[oldCol] = mtId;
            }

            var mergedMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "EmployeeType" && c.Status == true && mergeSet.Contains(c.CodeId))
                .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            var mergedById = mergedMeta.ToDictionary(
                x => x.CodeId,
                x => (en: x.CodeValueEN ?? string.Empty, bn: x.CodeValueBN ?? string.Empty));

            // Re-point each rank at its merged column: either its own member type is merged,
            // or the column it shared was absorbed by one.
            foreach (var r in ranks)
            {
                if (!columnKeyByRank.TryGetValue(r.CodeId, out var oldCol)) continue;
                if (memberTypeByRank.TryGetValue(r.CodeId, out var mt)
                    && mergeSet.Contains(mt) && mergedById.ContainsKey(mt))
                    columnKeyByRank[r.CodeId] = mt;
                else if (absorbedBy.TryGetValue(oldCol, out var owner) && mergedById.ContainsKey(owner))
                    columnKeyByRank[r.CodeId] = owner;
            }

            // Rebuild the column list in place: the merged column takes the slot of the first
            // column it absorbed, so it keeps the member-type grouping the ordering above
            // already established; the remaining absorbed columns drop out.
            var rebuilt = new List<MotherUnitRankColumn>();
            var emitted = new HashSet<int>();
            foreach (var col in rankColumns)
            {
                if (!absorbedBy.TryGetValue(col.RankId, out var mtId) || !mergedById.ContainsKey(mtId))
                {
                    rebuilt.Add(col);          // untouched column (or an inactive member type)
                    continue;
                }
                if (!emitted.Add(mtId)) continue;   // already emitted for this member type
                rebuilt.Add(new MotherUnitRankColumn
                {
                    RankId     = mtId,
                    RankName   = mergedById[mtId].en,
                    RankNameBN = mergedById[mtId].bn
                });
            }
            rankColumns = rebuilt;
        }

        // 3. Trades for this mother org (rows)
        //    When corps filter is active, only load trades belonging to that corps (ParentCodeId = corpsId)
        var tradesQuery = _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "Trade" && c.OrgId == orgId && c.Status == true);

        if (corpsId.HasValue)
            tradesQuery = tradesQuery.Where(c => c.ParentCodeId == corpsId.Value);

        var trades = await tradesQuery
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToListAsync(ct);

        var tradeIds = trades.Select(t => t.CodeId).ToHashSet();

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

        // Resolve held employees from the FINAL RAB closure (access ∩ filter).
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

        // 4. Held: COUNT EmployeeInfo WHERE PostingStatus = Servings AND OrgId = orgId
        //    grouped by (Trade, Rank), optional corps filter via Branch
        var query = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings
                     && e.OrgId == orgId
                     && e.Trade != null
                     && e.Rank  != null
                     && tradeIds.Contains(e.Trade!.Value));

        if (corpsId.HasValue)
            query = query.Where(e => e.Branch == corpsId.Value);

        if (allowedEmployeeIds != null)
            query = allowedEmployeeIds.Count == 0
                ? query.Where(_ => false)
                : query.Where(e => allowedEmployeeIds.Contains(e.EmployeeID));
        if (allowedMemberTypeIds != null)
            query = query.Where(e => e.MemberType != null && allowedMemberTypeIds.Contains(e.MemberType.Value));

        var heldRaw = await query
            .GroupBy(e => new { TradeId = e.Trade!.Value, RankId = e.Rank!.Value })
            .Select(g => new { g.Key.TradeId, g.Key.RankId, Count = g.Count() })
            .ToListAsync(ct);

        // Re-key held counts from (Trade, MotherOrgRank) to (Trade, ColumnId). In rank mode the
        // column id is the rank itself; in equivalent mode it's the mapped EquivalentNameId.
        var heldDict = new Dictionary<(int, int), int>();
        foreach (var x in heldRaw)
        {
            if (!columnKeyByRank.TryGetValue(x.RankId, out var colId)) continue;
            var key = (x.TradeId, colId);
            heldDict[key] = heldDict.GetValueOrDefault(key) + x.Count;
        }

        // 5. Build trade rows. Trades that share the same English name MERGE into one row
        //    (their held counts are summed). The Bangla label then lists every distinct
        //    Bangla name of the merged trades, comma-separated (e.g. EN "Cook" →
        //    "কুক(মেস), কুক(ইউনিট)"). N/A-like trades still fold into a single N/A row.
        const string naKey = "__na__";
        bool IsNA(string en) => !corpsId.HasValue &&
            (en.Equals("N/A", StringComparison.OrdinalIgnoreCase)
          || en.Equals("NA", StringComparison.OrdinalIgnoreCase)
          || en.Equals("Not Applicable", StringComparison.OrdinalIgnoreCase));

        // Group trades in first-appearance order (trades are already sorted by sort order).
        var groupOrder = new List<string>();
        var groups = new Dictionary<string, List<CommonCode>>();
        foreach (var trade in trades)
        {
            var nameEN = (trade.CodeValueEN ?? string.Empty).Trim();
            var key = IsNA(nameEN) ? naKey : nameEN.ToLowerInvariant();
            if (!groups.TryGetValue(key, out var list))
            {
                list = new List<CommonCode>();
                groups[key] = list;
                groupOrder.Add(key);
            }
            list.Add(trade);
        }
        // N/A row always renders last.
        groupOrder = groupOrder.Where(k => k != naKey).Concat(groupOrder.Where(k => k == naKey)).ToList();

        var tradeRows = new List<TradeRow>();
        var columnTotals = rankColumns.ToDictionary(r => r.RankId, _ => 0);
        int grandTotal = 0;

        foreach (var key in groupOrder)
        {
            var members = groups[key];
            var isNA = key == naKey;

            // De-dupe Bangla names on a whitespace-stripped key so names that differ only by
            // spaces (e.g. "কুক(ইউনিট)" vs "কুক (ইউনিট)") collapse to one.
            var bnNames = isNA
                ? "প্রযোজ্য নয়"
                : string.Join(", ", members
                    .Select(m => (m.CodeValueBN ?? string.Empty).Trim())
                    .Where(s => s.Length > 0)
                    .GroupBy(s => System.Text.RegularExpressions.Regex.Replace(s, @"\s+", ""))
                    .Select(gr => gr.First()));

            var row = new TradeRow
            {
                TradeId     = members[0].CodeId,
                TradeName   = isNA ? "N/A" : (members[0].CodeValueEN ?? string.Empty).Trim(),
                TradeNameBN = bnNames
            };

            int rowTotal = 0;
            foreach (var rank in rankColumns)
            {
                int count = 0;
                foreach (var m in members)
                    count += heldDict.GetValueOrDefault((m.CodeId, rank.RankId));
                row.RankCounts[rank.RankId] = count;
                rowTotal += count;
                columnTotals[rank.RankId] += count;
            }
            row.Total = rowTotal;
            grandTotal += rowTotal;
            tradeRows.Add(row);
        }

        return new TradeWiseManpowerResponse
        {
            OrgId      = motherOrg.OrgId,
            OrgName    = motherOrg.OrgNameEN ?? string.Empty,
            OrgNameBN  = motherOrg.OrgNameBN ?? string.Empty,
            Ranks      = rankColumns,
            Trades     = tradeRows,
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
