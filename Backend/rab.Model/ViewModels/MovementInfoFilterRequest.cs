using System;

namespace ViewModels;

/// <summary>
/// Filter criteria for the movement list (server-side filtering + pagination).
/// </summary>
public class MovementInfoFilterRequest
{
    /// <summary>Free-text search applied to LetterNo (contains, case-insensitive).</summary>
    public string SearchText { get; set; }

    /// <summary>MoveOrderType enum value (CC=1, MO=2, Article47Handover=3, Article47Takeover=4).</summary>
    public int? MoveOrderType { get; set; }

    /// <summary>Inclusive lower bound on LetterDate (falls back to CreatedDate when LetterDate is null).</summary>
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive upper bound on LetterDate (falls back to CreatedDate when LetterDate is null).</summary>
    public DateOnly? DateTo { get; set; }
}
