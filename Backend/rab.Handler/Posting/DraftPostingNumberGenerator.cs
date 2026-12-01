using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Posting;

/// <summary>
/// Server-side generation of Draft (New / Inter) Posting List numbers, formatted
/// "&lt;seq&gt;/&lt;year&gt;" (e.g. 001/2026), zero-padded to at least 3 digits.
///
/// Two INDEPENDENT running serials are maintained per calendar year:
///   • Officer
///   • Non-Officer  (DAD / ORs / Civil — the other three member types)
///
/// Both start at 001 each year and reset to 001 when the year rolls over. Because the two buckets
/// are separate, an identical number across buckets (Officer 001/2026 and Non-Officer 001/2026)
/// is expected and legitimate — records are told apart by member type, not by the number.
///
/// The number is assigned on the server (authoritative); the value the client sends is ignored.
/// </summary>
public static class DraftPostingNumberGenerator
{
    private const string MemberTypeCodeType = "EmployeeType";
    private const string OfficerLabel = "officer";

    private static readonly Regex NoPattern = new(@"^(\d+)/(\d{4})$", RegexOptions.Compiled);

    /// <summary>
    /// CommonCode ids (CodeType = 'EmployeeType') whose English label is "Officer".
    /// Usually one, but returned as a set so multiple Officer rows (e.g. per Mother Org) all count.
    /// </summary>
    public static async Task<HashSet<int>> LoadOfficerMemberTypeIdsAsync(Entity db, CancellationToken ct)
    {
        var officerIds = await db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == MemberTypeCodeType && c.Status
                        && c.CodeValueEN != null && c.CodeValueEN.Trim().ToLower() == OfficerLabel)
            .Select(c => c.CodeId)
            .ToListAsync(ct);
        return officerIds.ToHashSet();
    }

    /// <summary>
    /// The bucket a draft belongs to: Officer when its member types include an Officer type,
    /// otherwise Non-Officer (the DAD / ORs / Civil group, or anything not Officer).
    /// </summary>
    public static bool IsOfficer(string employeeTypeIds, HashSet<int> officerIds)
        => ParseIds(employeeTypeIds).Any(officerIds.Contains);

    /// <summary>
    /// Next number for the given bucket (<paramref name="isOfficer"/>) and <paramref name="year"/>,
    /// derived from the existing master rows. Scans only rows in the SAME bucket AND SAME year,
    /// takes the highest serial seen, and adds one (first of the year → 001).
    /// </summary>
    public static string Next(
        bool isOfficer,
        int year,
        IEnumerable<(string No, string EmployeeTypeIds)> existing,
        HashSet<int> officerIds)
    {
        var maxSeq = 0;
        foreach (var (no, typeIds) in existing)
        {
            var m = NoPattern.Match((no ?? string.Empty).Trim());
            if (!m.Success) continue;
            if (!int.TryParse(m.Groups[2].Value, out var y) || y != year) continue;
            if (IsOfficer(typeIds, officerIds) != isOfficer) continue;
            if (int.TryParse(m.Groups[1].Value, out var seq) && seq > maxSeq) maxSeq = seq;
        }
        return $"{(maxSeq + 1).ToString().PadLeft(3, '0')}/{year}";
    }

    private static IEnumerable<int> ParseIds(string csv)
    {
        if (string.IsNullOrWhiteSpace(csv)) yield break;
        foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            if (int.TryParse(part, out var n)) yield return n;
    }
}
