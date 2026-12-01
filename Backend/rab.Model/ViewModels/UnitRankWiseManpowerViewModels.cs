using System.Collections.Generic;

namespace ViewModels;

/// <summary>One column on the Unit × RAB-Rank report (a row from CommonCode.EquivalentName).</summary>
public class UnitRankColumn
{
    public int EquivalentNameId { get; set; }
    public string EquivalentNameEN { get; set; } = string.Empty;
    public string EquivalentNameBN { get; set; } = string.Empty;
    /// <summary>Short abbreviation rendered as a pill under the rank name (e.g. "DG", "AD"). Empty when not set.</summary>
    public string Abbreviation { get; set; } = string.Empty;
}

/// <summary>Auth + Held pair stored inside each unit row, keyed by EquivalentNameId.</summary>
public class UnitRankCell
{
    public int Auth { get; set; }
    public int Held { get; set; }
}

/// <summary>One row of the Unit × RAB-Rank report (a top-level CommonCode.RabUnit).</summary>
public class UnitRankRow
{
    public int UnitId { get; set; }
    public string UnitNameEN { get; set; } = string.Empty;
    public string UnitNameBN { get; set; } = string.Empty;
    public Dictionary<int, UnitRankCell> Cells { get; set; } = new();
    public UnitRankCell Total { get; set; } = new();
}

/// <summary>Full API response for the Unit × RAB-Rank Auth/Held report.</summary>
public class UnitRankWiseManpowerResponse
{
    public List<UnitRankColumn> Ranks { get; set; } = new();
    public List<UnitRankRow> Units { get; set; } = new();
    public Dictionary<int, UnitRankCell> ColumnTotals { get; set; } = new();
    public UnitRankCell GrandTotal { get; set; } = new();

    public List<string>? AccessibleRabUnitNames { get; set; }
    public List<string>? AccessibleRabUnitNamesBN { get; set; }
}
