using System.Collections.Generic;

namespace ViewModels;

/// <summary>One trade row with a count per rank.</summary>
public class TradeRow
{
    public int    TradeId     { get; set; }
    public string TradeName   { get; set; } = string.Empty;
    public string TradeNameBN { get; set; } = string.Empty;
    /// <summary>RankId → held count for this trade.</summary>
    public Dictionary<int, int> RankCounts { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Corps option for optional filter dropdown.</summary>
public class CorpsOption
{
    public int    CorpsId     { get; set; }
    public string CorpsName   { get; set; } = string.Empty;
    public string CorpsNameBN { get; set; } = string.Empty;
}

/// <summary>Full response for the Trade Wise Manpower report.</summary>
public class TradeWiseManpowerResponse
{
    public int    OrgId     { get; set; }
    public string OrgName   { get; set; } = string.Empty;
    public string OrgNameBN { get; set; } = string.Empty;
    /// <summary>Ordered rank columns for the selected mother org.</summary>
    public List<MotherUnitRankColumn> Ranks { get; set; } = new();
    /// <summary>One row per trade under the selected mother org.</summary>
    public List<TradeRow> Trades { get; set; } = new();
    /// <summary>RankId → column total across all trades.</summary>
    public Dictionary<int, int> Totals { get; set; } = new();
    public int GrandTotal { get; set; }

    /// <summary>
    /// Names (English) of the RAB Units the current user is restricted to.
    /// null = unrestricted (no scope line shown). Non-null = scoped view.
    /// </summary>
    public List<string>? AccessibleRabUnitNames { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleRabUnitNames"/>.</summary>
    public List<string>? AccessibleRabUnitNamesBN { get; set; }

    /// <summary>
    /// Names (English) of the Member Types the current user is restricted to.
    /// null = unrestricted. Non-null = scoped view; shown alongside the unit scope in the UI title.
    /// </summary>
    public List<string>? AccessibleMemberTypeNames { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleMemberTypeNames"/>.</summary>
    public List<string>? AccessibleMemberTypeNamesBN { get; set; }
}
