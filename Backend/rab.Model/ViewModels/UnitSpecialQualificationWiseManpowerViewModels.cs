using System.Collections.Generic;

namespace ViewModels;

/// <summary>One column on the RAB-Unit × Special Qualification report.</summary>
public class UnitSpecialQualificationColumn
{
    public int QualificationColId { get; set; }
    public string QualificationNameEN { get; set; } = string.Empty;
    public string QualificationNameBN { get; set; } = string.Empty;
}

/// <summary>One row of the report (a top-level RAB Unit, or a Wing when drilled down).
/// Cells are keyed by <see cref="UnitSpecialQualificationColumn.QualificationColId"/>.
/// <see cref="Total"/> is the count of distinct serving members with at least one special qualification.</summary>
public class UnitSpecialQualificationRow
{
    public int UnitId { get; set; }
    public string UnitNameEN { get; set; } = string.Empty;
    public string UnitNameBN { get; set; } = string.Empty;
    public Dictionary<int, int> Cells { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Full API response for the RAB-Unit × Special Qualification serving-manpower matrix.</summary>
public class UnitSpecialQualificationWiseManpowerResponse
{
    public List<UnitSpecialQualificationColumn> Qualifications { get; set; } = new();
    public List<UnitSpecialQualificationRow> Units { get; set; } = new();
    public Dictionary<int, int> ColumnTotals { get; set; } = new();
    public int GrandTotal { get; set; }

    public List<string>? AccessibleRabUnitNames { get; set; }
    public List<string>? AccessibleRabUnitNamesBN { get; set; }
}
