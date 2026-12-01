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

/// <summary>
/// RAB-Unit × Trade serving-manpower matrix. Rows are top-level RAB Units (or the Wings under a
/// selected unit); columns are Trades merged by name so the same trade defined under multiple
/// mother orgs (e.g. an "Army Driver" and a "Navy Driver" both named "Driver") share one column.
/// Held is attributed to the row via each serving member's currently-active RAB posting.
/// </summary>
public class UnitTradeWiseManpowerQuery : IUnitTradeWiseManpowerQuery
{
    private readonly Entity _db;

    public UnitTradeWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<UnitTradeWiseManpowerResponse> GetUnitTradeWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        CancellationToken ct = default)
    {
        if (allowedRabUnitIds is { Count: 0 }) allowedRabUnitIds = null;

        var drillDown = rabUnitId.HasValue;

        // Restricted caller may only drill into an allowed unit.
        if (drillDown
            && allowedRabUnitIds != null && allowedRabUnitIds.Count > 0
            && !allowedRabUnitIds.Contains(rabUnitId!.Value))
        {
            return EmptyResponse();
        }

        // 1. Rows: top-level RabUnit (no drill-down) or the RabWing children of the selected unit.
        IQueryable<CommonCode> unitsQuery;
        if (drillDown)
        {
            unitsQuery = _db.CommonCode
                .AsNoTracking()
                .Where(c => c.CodeType == "RabWing" && c.ParentCodeId == rabUnitId && c.Status == true);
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

        // 2. Columns: Trades merged by (case-insensitive) English name. tradeToColumn maps every
        //    Trade CodeId to its merged column id (the smallest CodeId in the name-group).
        var trades = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "Trade" && c.Status == true)
            .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN, c.SortOrder })
            .ToListAsync(ct);

        var tradeToColumn = new Dictionary<int, int>();
        var tradeColumns = new List<UnitTradeColumn>();
        var columnSort = new Dictionary<int, int>();

        foreach (var g in trades
                     .Where(t => !string.IsNullOrWhiteSpace(t.CodeValueEN))
                     .GroupBy(t => (t.CodeValueEN ?? string.Empty).Trim().ToLowerInvariant()))
        {
            var members = g.OrderBy(x => x.CodeId).ToList();
            var colId = members.First().CodeId;
            foreach (var m in members) tradeToColumn[m.CodeId] = colId;

            // The group shares one English name but may carry several distinct Bangla names
            // (e.g. EN "Cook" → BN "কুক(মেস)", "কুক(ইউনিট)"). Show the DISTINCT ones, comma-separated.
            // De-dupe on a whitespace-stripped key so names differing only by spaces collapse.
            var bnNames = string.Join(", ", members
                .Select(x => (x.CodeValueBN ?? string.Empty).Trim())
                .Where(x => x.Length > 0)
                .GroupBy(x => System.Text.RegularExpressions.Regex.Replace(x, @"\s+", ""))
                .Select(gr => gr.First()));

            tradeColumns.Add(new UnitTradeColumn
            {
                TradeColId  = colId,
                TradeNameEN = (members.First().CodeValueEN ?? string.Empty).Trim(),
                TradeNameBN = bnNames
            });
            columnSort[colId] = members.Min(x => x.SortOrder ?? int.MaxValue);
        }

        // N/A-like trade columns always render last.
        static bool IsNaName(string en) =>
            en.Equals("N/A", StringComparison.OrdinalIgnoreCase)
         || en.Equals("NA", StringComparison.OrdinalIgnoreCase)
         || en.Equals("Not Applicable", StringComparison.OrdinalIgnoreCase);

        tradeColumns = tradeColumns
            .OrderBy(c => IsNaName(c.TradeNameEN) ? 1 : 0)
            .ThenBy(c => columnSort.GetValueOrDefault(c.TradeColId, int.MaxValue))
            .ThenBy(c => c.TradeNameEN)
            .ToList();

        // Scope names for the title bar even when there are no rows.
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

        if (units.Count == 0 || tradeColumns.Count == 0)
        {
            return new UnitTradeWiseManpowerResponse
            {
                Trades = tradeColumns,
                Units = units.Select(u => new UnitTradeRow
                {
                    UnitId = u.CodeId,
                    UnitNameEN = u.CodeValueEN ?? string.Empty,
                    UnitNameBN = u.CodeValueBN ?? string.Empty,
                    Cells = tradeColumns.ToDictionary(t => t.TradeColId, _ => 0),
                    Total = 0
                }).ToList(),
                ColumnTotals = tradeColumns.ToDictionary(t => t.TradeColId, _ => 0),
                GrandTotal = 0,
                AccessibleRabUnitNames = accessibleUnitNamesEN,
                AccessibleRabUnitNamesBN = accessibleUnitNamesBN
            };
        }

        // 3. Attribute each serving member to a row via their currently-active RAB posting.
        //    Top-level: match PreviousRABServiceInfo.RABUnitCodeId. Drill-down: RABWingCodeId.
        var topUnitSet = topUnitIds.ToHashSet();
        var activePostings = drillDown
            ? await _db.PreviousRABServiceInfo
                .AsNoTracking()
                .Where(p => p.IsCurrentlyActive && p.RABWingCodeId != null && topUnitSet.Contains(p.RABWingCodeId.Value))
                .Select(p => new { p.EmployeeID, UnitId = p.RABWingCodeId!.Value })
                .ToListAsync(ct)
            : await _db.PreviousRABServiceInfo
                .AsNoTracking()
                .Where(p => p.IsCurrentlyActive && p.RABUnitCodeId != null && topUnitSet.Contains(p.RABUnitCodeId.Value))
                .Select(p => new { p.EmployeeID, UnitId = p.RABUnitCodeId!.Value })
                .ToListAsync(ct);

        var employeeUnit = activePostings
            .GroupBy(p => p.EmployeeID)
            .ToDictionary(gp => gp.Key, gp => gp.First().UnitId);

        var heldEmployeeIds = employeeUnit.Keys.ToList();

        // 4. Held: serving members with a Trade, grouped by (row, trade-column).
        var heldRaw = heldEmployeeIds.Count == 0
            ? new List<(int EmployeeID, int Trade)>()
            : (await _db.EmployeeInfo
                .AsNoTracking()
                .Where(e => e.PostingStatus == PostingStatus.Servings
                            && e.Trade != null
                            && heldEmployeeIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, Trade = e.Trade!.Value })
                .ToListAsync(ct))
                .Select(x => (x.EmployeeID, x.Trade))
                .ToList();

        var heldCells = new Dictionary<(int unitId, int colId), int>();
        foreach (var row in heldRaw)
        {
            if (!employeeUnit.TryGetValue(row.EmployeeID, out var unitId)) continue;
            if (!tradeToColumn.TryGetValue(row.Trade, out var colId)) continue;
            var key = (unitId, colId);
            heldCells[key] = heldCells.GetValueOrDefault(key) + 1;
        }

        // 5. Assemble rows + totals.
        var unitRows = new List<UnitTradeRow>(units.Count);
        var columnTotals = tradeColumns.ToDictionary(t => t.TradeColId, _ => 0);
        int grandTotal = 0;

        foreach (var u in units)
        {
            var cells = new Dictionary<int, int>(tradeColumns.Count);
            int rowTotal = 0;
            foreach (var col in tradeColumns)
            {
                int held = heldCells.GetValueOrDefault((u.CodeId, col.TradeColId));
                cells[col.TradeColId] = held;
                rowTotal += held;
                columnTotals[col.TradeColId] += held;
            }
            unitRows.Add(new UnitTradeRow
            {
                UnitId = u.CodeId,
                UnitNameEN = u.CodeValueEN ?? string.Empty,
                UnitNameBN = u.CodeValueBN ?? string.Empty,
                Cells = cells,
                Total = rowTotal
            });
            grandTotal += rowTotal;
        }

        return new UnitTradeWiseManpowerResponse
        {
            Trades = tradeColumns,
            Units = unitRows,
            ColumnTotals = columnTotals,
            GrandTotal = grandTotal,
            AccessibleRabUnitNames = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN = accessibleUnitNamesBN
        };
    }

    private static UnitTradeWiseManpowerResponse EmptyResponse() => new()
    {
        Trades = new(),
        Units = new(),
        ColumnTotals = new(),
        GrandTotal = 0
    };
}
