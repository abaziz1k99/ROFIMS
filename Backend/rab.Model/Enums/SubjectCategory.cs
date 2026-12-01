using System.Linq;

namespace rab.Model.Enums;

/// <summary>
/// Classification of a (General) note-sheet subject. Single choice or none (null).
/// Only Clearance drives note-sheet behaviour today; RTU and Promotion are
/// stored/displayed only and will get their own rules later.
/// </summary>
public static class SubjectCategory
{
    public const string Clearance = "Clearance - Officer";
    public const string RTU       = "RTU";
    public const string Promotion = "Promotion";

    public static readonly string[] All = { Clearance, RTU, Promotion };

    public static bool IsValid(string value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim());

    /// <summary>Category applies to General subjects only; anything else is null.</summary>
    public static string Normalize(string noteSheetType, string value) =>
        noteSheetType == NoteSheetType.General && IsValid(value) ? value.Trim() : null;
}
