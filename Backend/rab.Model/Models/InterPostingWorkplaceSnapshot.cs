using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace rab.Models;

/// <summary>The rendered column is stored so subsequent history, unit, or district edits cannot change it.</summary>
public sealed class InterPostingWorkplaceSnapshot
{
    public int EmployeeId { get; set; }
    public string PreviousWorkplace { get; set; }
    public string PreviousWorkplaceBN { get; set; }

    public static string Capture(IEnumerable<VwDraftInterPostingWithEmployees> rows) =>
        JsonSerializer.Serialize(rows.Select(row => new InterPostingWorkplaceSnapshot
        {
            EmployeeId = row.EmployeeId,
            PreviousWorkplace = Build(row.MotherUnitName, row.MotherUnitDistrictName,
                row.PrevRabServiceChain, row.TransferRabUnitName),
            PreviousWorkplaceBN = Build(Fallback(row.MotherUnitNameBN, row.MotherUnitName),
                Fallback(row.MotherUnitDistrictNameBN, row.MotherUnitDistrictName),
                Fallback(row.PrevRabServiceChainBN, row.PrevRabServiceChain),
                Fallback(row.TransferRabUnitNameBN, row.TransferRabUnitName))
        }));

    public static Dictionary<int, InterPostingWorkplaceSnapshot> Parse(string json) =>
        string.IsNullOrWhiteSpace(json)
            ? new()
            : (JsonSerializer.Deserialize<List<InterPostingWorkplaceSnapshot>>(json) ?? new())
                .ToDictionary(row => row.EmployeeId);

    public static void Apply(string json, IEnumerable<VwDraftInterPostingWithEmployees> rows)
    {
        var snapshots = Parse(json);
        foreach (var row in rows)
            if (snapshots.TryGetValue(row.EmployeeId, out var snapshot))
            {
                row.ApprovedPreviousWorkplace = snapshot.PreviousWorkplace;
                row.ApprovedPreviousWorkplaceBN = snapshot.PreviousWorkplaceBN;
            }
    }

    public static void Apply(IReadOnlyDictionary<int, string> jsonByNoteSheet,
        IEnumerable<VwNewPostingOrderWithEmployees> rows)
    {
        var snapshots = jsonByNoteSheet.ToDictionary(pair => pair.Key, pair => Parse(pair.Value));
        foreach (var row in rows)
            if (snapshots.TryGetValue(row.NoteSheetId, out var members)
                && members.TryGetValue(row.EmployeeId, out var snapshot))
            {
                row.ApprovedPreviousWorkplace = snapshot.PreviousWorkplace;
                row.ApprovedPreviousWorkplaceBN = snapshot.PreviousWorkplaceBN;
            }
    }

    private static string Fallback(string value, string fallback) => string.IsNullOrEmpty(value) ? fallback : value;

    // Matches the preview's omitCurrentFromRabChain: remove only the last matching
    // destination. Earlier visits to that workplace remain part of the history.
    private static string Build(string unit, string district, string chain, string destination)
    {
        string Clean(string value) => Regex.Replace(value ?? "", "[\u200B-\u200D\uFEFF]", "").Trim();
        string Normalize(string value) => Regex.Replace(Clean(value), @"\s+", " ").ToLowerInvariant();
        string Deepest(string value) => value.Split(',').Last().Trim();
        var blocked = new HashSet<string>();
        if (!string.IsNullOrWhiteSpace(destination))
        {
            blocked.Add(Normalize(destination));
            blocked.Add(Normalize(Deepest(destination)));
        }
        var parts = (chain ?? "").Split('/').Select(Clean).ToList();
        var drop = parts.FindLastIndex(part => part.Length > 0
            && (blocked.Contains(Normalize(part)) || blocked.Contains(Normalize(Deepest(part)))));
        var history = string.Join("/ ", parts.Where((part, index) => part.Length > 0 && index != drop));
        var mother = string.Join(", ", new[] { unit, district }.Where(value => !string.IsNullOrEmpty(value)));
        return string.Join("/ ", new[] { mother, history }.Where(value => !string.IsNullOrEmpty(value)));
    }
}
