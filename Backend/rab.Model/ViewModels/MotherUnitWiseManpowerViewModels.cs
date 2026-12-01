using System.Collections.Generic;

namespace ViewModels;

/// <summary>Dropdown option for selecting a mother organisation.</summary>
public class MotherUnitOrgOption
{
    public int    OrgId     { get; set; }
    public string OrgName   { get; set; } = string.Empty;
    public string OrgNameBN { get; set; } = string.Empty;
}

/// <summary>One rank column header for the Mother-Unit-Wise Manpower pivot report.</summary>
public class MotherUnitRankColumn
{
    public int    RankId     { get; set; }
    public string RankName   { get; set; } = string.Empty;
    public string RankNameBN { get; set; } = string.Empty;
}

/// <summary>One mother-unit row with a count per rank.</summary>
public class MotherUnitRow
{
    public int    UnitId     { get; set; }
    public string UnitName   { get; set; } = string.Empty;
    public string UnitNameBN { get; set; } = string.Empty;
    /// <summary>RankId → held count for this unit.</summary>
    public Dictionary<int, int> RankCounts { get; set; } = new();
    public int Total { get; set; }
}

/// <summary>Full response for the Mother-Unit-Wise Manpower report.</summary>
public class MotherUnitWiseManpowerResponse
{
    public int    OrgId     { get; set; }
    public string OrgName   { get; set; } = string.Empty;
    public string OrgNameBN { get; set; } = string.Empty;
    /// <summary>Ordered rank columns for the selected mother org.</summary>
    public List<MotherUnitRankColumn> Ranks { get; set; } = new();
    /// <summary>One row per child unit under the selected mother org.</summary>
    public List<MotherUnitRow> Units { get; set; } = new();
    /// <summary>RankId → column total across all units.</summary>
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
