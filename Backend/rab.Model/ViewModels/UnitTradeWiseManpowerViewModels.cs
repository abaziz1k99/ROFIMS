using System.Collections.Generic;

namespace ViewModels;

/// <summary>One column on the RAB-Unit × Trade report. Trades with the same name are
/// merged into a single column (e.g. "Driver" defined under several mother orgs).</summary>
public class UnitTradeColumn
{
    /// <summary>Stable column id = the smallest CommonCode.CodeId in the merged name-group.</summary>
    public int TradeColId { get; set; }
    public string TradeNameEN { get; set; } = string.Empty;
    public string TradeNameBN { get; set; } = string.Empty;
}

/// <summary>One row of the report (a top-level RAB Unit, or a Wing when drilled down).
/// Cells are keyed by <see cref="UnitTradeColumn.TradeColId"/> and hold the serving count.</summary>
public class UnitTradeRow
{
    public int UnitId { get; set; }
    public string UnitNameEN { get; set; } = string.Empty;
    public string UnitNameBN { get; set; } = string.Empty;
    public Dictionary<int, int> Cells { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Full API response for the RAB-Unit × Trade serving-manpower matrix.</summary>
public class UnitTradeWiseManpowerResponse
{
    public List<UnitTradeColumn> Trades { get; set; } = new();
    public List<UnitTradeRow> Units { get; set; } = new();
    public Dictionary<int, int> ColumnTotals { get; set; } = new();
    public int GrandTotal { get; set; }

    public List<string>? AccessibleRabUnitNames { get; set; }
    public List<string>? AccessibleRabUnitNamesBN { get; set; }
}
