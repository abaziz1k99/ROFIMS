using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Repositories;

public class UnitWiseBarChartQuery : IUnitWiseBarChartQuery
{
    private readonly Entity _db;

    private static readonly string[] RabOrgCodeTypes =
    {
        "RabUnit", "RABUNIT", "RabWing", "RABWING", "RabBranch", "RABBRANCH", "RabSubBranch", "RABSUBBRANCH",
        "RabSection", "RABSECTION", "RabSubSection", "RABSUBSECTION"
    };

    public UnitWiseBarChartQuery(Entity db)
    {
        _db = db;
    }

    public async Task<UnitWiseBarChartResponse> GetUnitWiseBarChartAsync(
        List<int>? orgIds,
        List<int>? memberTypeIds,
        List<int>? rankIds,
        List<int>? tradeIds,
        List<int>? allowedRabUnitIds,
        CancellationToken ct = default)
    {
        // 1@. Mother organisation options (active mother orgs, basic-setup/mother-org).
        //     Mirrors MotherOrg/GetAllActiveMotherOrgs so the dropdown shows top-level orgs only.
        var orgOptions = await _db.MotherOrg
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

        // 1a. Member type options (CodeType = "EmployeeType")
        var memberTypes = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status == true)
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .Select(c => new MemberTypeOption
            {
                MemberTypeId     = c.CodeId,
                MemberTypeName   = c.CodeValueEN ?? string.Empty,
                MemberTypeNameBN = c.CodeValueBN ?? string.Empty
            })
            .ToListAsync(ct);

        // 1b. Rank options (basic-setup/mother-org-rank). Join with MotherOrg so the dropdown can
        //     show "Army - Captain" to disambiguate same-named ranks across organisations, and
        //     expose MemberTypeId so the UI can cascade-filter ranks by member type.
        var rankRows = await (
            from r in _db.CommonCode.AsNoTracking()
            where r.CodeType == "MotherOrgRank" && r.Status == true
            join o in _db.MotherOrg.AsNoTracking() on r.OrgId equals o.OrgId into og
            from o in og.DefaultIfEmpty()
            orderby (o.SortOrder ?? int.MaxValue), r.OrgId, (r.SortOrder ?? int.MaxValue), r.CodeId
            select new RankOption
            {
                RankId       = r.CodeId,
                RankName     = r.CodeValueEN ?? string.Empty,
                RankNameBN   = r.CodeValueBN ?? string.Empty,
                OrgId        = r.OrgId,
                OrgName      = o.OrgNameEN ?? string.Empty,
                OrgNameBN    = o.OrgNameBN ?? string.Empty,
                MemberTypeId = r.ParentCodeId
            }).ToListAsync(ct);

        // 1c. Trade options (CodeType = "Trade"). Trades are scoped per corps in the master data,
        //     so the same name (e.g. "N/A") shows up once per corps and would flood the dropdown.
        //     Group by trimmed-case-insensitive EN name and expose ONE option per unique name; the
        //     representative TradeId is the smallest CodeId in the group. The full list of sibling
        //     IDs sharing that name is remembered server-side so the trade filter below expands the
        //     selected option back to every matching CodeId.
        var allTrades = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "Trade" && c.Status == true)
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeValueEN)
            .ThenBy(c => c.CodeId)
            .Select(c => new
            {
                c.CodeId,
                NameEN = c.CodeValueEN ?? string.Empty,
                NameBN = c.CodeValueBN ?? string.Empty
            })
            .ToListAsync(ct);

        var tradeNameKey = (string s) => (s ?? string.Empty).Trim().ToUpperInvariant();
        var tradeGroups = allTrades
            .GroupBy(t => tradeNameKey(t.NameEN))
            .Where(g => g.Key.Length > 0)
            .Select(g => new
            {
                Rep    = g.OrderBy(t => t.CodeId).First(),
                AllIds = g.Select(t => t.CodeId).ToList()
            })
            .ToList();

        var tradeRows = tradeGroups
            .Select(g => new TradeOption
            {
                TradeId     = g.Rep.CodeId,
                TradeName   = g.Rep.NameEN,
                TradeNameBN = g.Rep.NameBN
            })
            .ToList();

        // tradeId -> every sibling CodeId sharing the same name (for filter expansion below)
        var tradeIdToSiblings = tradeGroups.ToDictionary(g => g.Rep.CodeId, g => g.AllIds);

        // 2. Active RAB Units (top-level only, CodeType = "RabUnit").
        // When restricted, only the user's accessible units are shown as bars.
        var rabUnitsQuery = _db.CommonCode
            .AsNoTracking()
            .Where(c => (c.CodeType == "RabUnit" || c.CodeType == "RABUNIT") && c.Status == true);

        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
            rabUnitsQuery = rabUnitsQuery.Where(c => allowedRabUnitIds.Contains(c.CodeId));
        else if (allowedRabUnitIds != null) // explicit empty list = no rows
            rabUnitsQuery = rabUnitsQuery.Where(_ => false);

        var rabUnits = await rabUnitsQuery
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToListAsync(ct);

        // Resolve accessible-unit display names for the scope chip.
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (allowedRabUnitIds != null)
        {
            accessibleUnitNamesEN = rabUnits.Select(u => u.CodeValueEN ?? string.Empty).ToList();
            accessibleUnitNamesBN = rabUnits.Select(u => u.CodeValueBN ?? string.Empty).ToList();
        }

        // 3. Direct counts from vw_ServingMemberFilter using OrganogramPlacementCodeId
        //    (same logic as GetServingOrganogramCountsAsync)
        var baseQuery = _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings
                     && v.OrganogramPlacementCodeId != null);

        if (orgIds is { Count: > 0 })
            baseQuery = baseQuery.Where(v => v.MotherOrganizationId != null && orgIds.Contains(v.MotherOrganizationId.Value));
        if (memberTypeIds is { Count: > 0 })
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && memberTypeIds.Contains(v.MemberTypeId.Value));
        if (rankIds is { Count: > 0 })
            baseQuery = baseQuery.Where(v => v.ArmyRankId != null && rankIds.Contains(v.ArmyRankId.Value));
        if (tradeIds is { Count: > 0 })
        {
            // Expand each chosen trade to every sibling Trade CommonCode that shares the same name,
            // so picking "N/A" matches every corps-scoped "N/A" trade (and similarly for any other
            // duplicated trade label). Falls back to the literal id if the trade isn't in the map.
            var siblingIds = new HashSet<int>();
            foreach (var tradeId in tradeIds)
            {
                siblingIds.Add(tradeId);
                if (tradeIdToSiblings.TryGetValue(tradeId, out var ids))
                {
                    siblingIds.UnionWith(ids);
                    continue;
                }
                var t = allTrades.FirstOrDefault(x => x.CodeId == tradeId);
                if (t != null)
                    siblingIds.UnionWith(allTrades
                        .Where(o => tradeNameKey(o.NameEN) == tradeNameKey(t.NameEN))
                        .Select(o => o.CodeId));
            }
            var siblingList = siblingIds.ToList();
            baseQuery = baseQuery.Where(v => v.TradeId != null && siblingList.Contains(v.TradeId.Value));
        }

        var directCounts = await baseQuery
            .GroupBy(v => v.OrganogramPlacementCodeId!.Value)
            .Select(g => new { CodeId = g.Key, Cnt = g.Count() })
            .ToListAsync(ct);

        // 4. Load full RAB hierarchy for rollup
        var orgRows = await _db.CommonCode
            .AsNoTracking()
            .Where(c => RabOrgCodeTypes.Contains(c.CodeType))
            .Select(c => new { c.CodeId, c.ParentCodeId })
            .ToListAsync(ct);

        var parentByCodeId = orgRows.ToDictionary(x => x.CodeId, x => x.ParentCodeId);

        // 5. Rollup: walk each direct count up the parent chain to accumulate at every level
        var rollup = new Dictionary<int, int>();
        foreach (var row in directCounts)
        {
            int? cur = row.CodeId;
            var cnt = row.Cnt;
            var guard = 0;
            while (cur != null && guard++ < 500)
            {
                var id = cur.Value;
                rollup[id] = rollup.GetValueOrDefault(id) + cnt;
                if (!parentByCodeId.TryGetValue(id, out var p))
                    break;
                cur = p;
            }
        }

        // 6. Build bar items — all RAB units shown (0 when no employees)
        var barItems = new List<UnitBarItem>();
        int total = 0;

        foreach (var unit in rabUnits)
        {
            int count = rollup.GetValueOrDefault(unit.CodeId);
            barItems.Add(new UnitBarItem
            {
                UnitId     = unit.CodeId,
                UnitName   = unit.CodeValueEN ?? string.Empty,
                UnitNameBN = unit.CodeValueBN ?? string.Empty,
                Count      = count
            });
            total += count;
        }

        return new UnitWiseBarChartResponse
        {
            Orgs        = orgOptions,
            MemberTypes = memberTypes,
            Ranks       = rankRows,
            Trades      = tradeRows,
            Units       = barItems,
            Total       = total,
            AccessibleRabUnitNames   = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN = accessibleUnitNamesBN
        };
    }
}
