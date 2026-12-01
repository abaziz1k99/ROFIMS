using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Posting;

/// <summary>
/// Resolves comma-separated EmployeeType (Member Type) CommonCode ids to display names (EN/BN)
/// for the Draft New/Inter Posting masters.
/// </summary>
internal static class EmployeeTypeNamesHelper
{
    public static List<int> ParseIds(string ids)
    {
        if (string.IsNullOrWhiteSpace(ids)) return new List<int>();
        return ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var v) ? v : (int?)null)
            .Where(v => v.HasValue)
            .Select(v => v.Value)
            .ToList();
    }

    /// <summary>Build a CodeId → (EN, BN) map for every id found across the given raw id strings.</summary>
    public static async Task<Dictionary<int, (string En, string Bn)>> BuildMapAsync(
        Entity db, IEnumerable<string> rawIdStrings, CancellationToken ct)
    {
        var allIds = rawIdStrings.SelectMany(ParseIds).Distinct().ToList();
        if (allIds.Count == 0) return new Dictionary<int, (string, string)>();

        var rows = await db.CommonCode.AsNoTracking()
            .Where(c => allIds.Contains(c.CodeId))
            .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
            .ToListAsync(ct);

        return rows.ToDictionary(
            r => r.CodeId,
            r => (r.CodeValueEN ?? "", r.CodeValueBN ?? r.CodeValueEN ?? ""));
    }

    /// <summary>Return (EN names, BN names) comma-joined for one raw id string, using the prebuilt map.</summary>
    public static (string En, string Bn) ResolveNames(string ids, Dictionary<int, (string En, string Bn)> map)
    {
        var parsed = ParseIds(ids);
        if (parsed.Count == 0) return (null, null);

        var en = new List<string>();
        var bn = new List<string>();
        foreach (var id in parsed)
        {
            if (!map.TryGetValue(id, out var v)) continue;
            if (!string.IsNullOrEmpty(v.En)) en.Add(v.En);
            if (!string.IsNullOrEmpty(v.Bn)) bn.Add(v.Bn);
        }
        return (en.Count > 0 ? string.Join(", ", en) : null,
                bn.Count > 0 ? string.Join(", ", bn) : null);
    }
}
