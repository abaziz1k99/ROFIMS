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
/// RAB-Unit × Special Qualification serving-manpower matrix. Rows are top-level RAB Units (or Wings
/// under a selected unit); columns are SpecialQualification CommonCodes. EmployeeInfo.SpecialQualifications
/// is a CSV of CodeIds — a member may appear in multiple columns. Row Total = distinct members with
/// at least one listed qualification.
/// </summary>
public class UnitSpecialQualificationWiseManpowerQuery : IUnitSpecialQualificationWiseManpowerQuery
{
    private readonly Entity _db;

    public UnitSpecialQualificationWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public async Task<UnitSpecialQualificationWiseManpowerResponse> GetUnitSpecialQualificationWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        CancellationToken ct = default)
    {
        if (allowedRabUnitIds is { Count: 0 }) allowedRabUnitIds = null;

        var drillDown = rabUnitId.HasValue;

        if (drillDown
            && allowedRabUnitIds != null && allowedRabUnitIds.Count > 0
            && !allowedRabUnitIds.Contains(rabUnitId!.Value))
        {
            return EmptyResponse();
        }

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

        var qualifications = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "SpecialQualification" && c.Status == true)
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeValueEN)
            .Select(c => new UnitSpecialQualificationColumn
            {
                QualificationColId = c.CodeId,
                QualificationNameEN = c.CodeValueEN ?? string.Empty,
                QualificationNameBN = c.CodeValueBN ?? string.Empty
            })
            .ToListAsync(ct);

        var qualColSet = qualifications.Select(q => q.QualificationColId).ToHashSet();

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

        if (units.Count == 0 || qualifications.Count == 0)
        {
            return new UnitSpecialQualificationWiseManpowerResponse
            {
                Qualifications = qualifications,
                Units = units.Select(u => new UnitSpecialQualificationRow
                {
                    UnitId = u.CodeId,
                    UnitNameEN = u.CodeValueEN ?? string.Empty,
                    UnitNameBN = u.CodeValueBN ?? string.Empty,
                    Cells = qualifications.ToDictionary(q => q.QualificationColId, _ => 0),
                    Total = 0
                }).ToList(),
                ColumnTotals = qualifications.ToDictionary(q => q.QualificationColId, _ => 0),
                GrandTotal = 0,
                AccessibleRabUnitNames = accessibleUnitNamesEN,
                AccessibleRabUnitNamesBN = accessibleUnitNamesBN
            };
        }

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

        var heldRaw = heldEmployeeIds.Count == 0
            ? new List<(int EmployeeID, string? SpecialQualifications)>()
            : (await _db.EmployeeInfo
                .AsNoTracking()
                .Where(e => e.PostingStatus == PostingStatus.Servings
                            && e.SpecialQualifications != null
                            && e.SpecialQualifications != ""
                            && heldEmployeeIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, e.SpecialQualifications })
                .ToListAsync(ct))
                .Select(x => (x.EmployeeID, x.SpecialQualifications))
                .ToList();

        var heldCells = new Dictionary<(int unitId, int colId), int>();
        var rowDistinctMembers = new Dictionary<int, HashSet<int>>();

        foreach (var row in heldRaw)
        {
            if (!employeeUnit.TryGetValue(row.EmployeeID, out var unitId)) continue;

            var qualIds = ParseQualificationIds(row.SpecialQualifications, qualColSet);
            if (qualIds.Count == 0) continue;

            if (!rowDistinctMembers.TryGetValue(unitId, out var set))
            {
                set = new HashSet<int>();
                rowDistinctMembers[unitId] = set;
            }
            set.Add(row.EmployeeID);

            foreach (var colId in qualIds)
            {
                var key = (unitId, colId);
                heldCells[key] = heldCells.GetValueOrDefault(key) + 1;
            }
        }

        var unitRows = new List<UnitSpecialQualificationRow>(units.Count);
        var columnTotals = qualifications.ToDictionary(q => q.QualificationColId, _ => 0);
        int grandTotal = 0;

        foreach (var u in units)
        {
            var cells = new Dictionary<int, int>(qualifications.Count);
            foreach (var col in qualifications)
            {
                int held = heldCells.GetValueOrDefault((u.CodeId, col.QualificationColId));
                cells[col.QualificationColId] = held;
                columnTotals[col.QualificationColId] += held;
            }

            int rowTotal = rowDistinctMembers.GetValueOrDefault(u.CodeId)?.Count ?? 0;
            unitRows.Add(new UnitSpecialQualificationRow
            {
                UnitId = u.CodeId,
                UnitNameEN = u.CodeValueEN ?? string.Empty,
                UnitNameBN = u.CodeValueBN ?? string.Empty,
                Cells = cells,
                Total = rowTotal
            });
            grandTotal += rowTotal;
        }

        return new UnitSpecialQualificationWiseManpowerResponse
        {
            Qualifications = qualifications,
            Units = unitRows,
            ColumnTotals = columnTotals,
            GrandTotal = grandTotal,
            AccessibleRabUnitNames = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN = accessibleUnitNamesBN
        };
    }

    private static List<int> ParseQualificationIds(string? csv, HashSet<int> validColIds)
    {
        if (string.IsNullOrWhiteSpace(csv)) return new List<int>();

        var result = new List<int>();
        foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!int.TryParse(part, out var id)) continue;
            if (validColIds.Contains(id)) result.Add(id);
        }
        return result;
    }

    private static UnitSpecialQualificationWiseManpowerResponse EmptyResponse() => new()
    {
        Qualifications = new(),
        Units = new(),
        ColumnTotals = new(),
        GrandTotal = 0
    };
}
