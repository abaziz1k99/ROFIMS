using System.Linq;

namespace rab.Model.Enums;

/// <summary>
/// Tag picked under the Subject on an office order generated without a note sheet.
/// Single choice or none (null). Tracking only for now — no behaviour hangs off it yet.
/// </summary>
public static class OrderFormat
{
    public const string Formal      = "Formal";
    public const string Clearance   = "Clearance";

    public static readonly string[] All = { Formal, Clearance };

    /// <summary>Known value (trimmed), or null for anything else.</summary>
    public static string Normalize(string value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim()) ? value.Trim() : null;
}
