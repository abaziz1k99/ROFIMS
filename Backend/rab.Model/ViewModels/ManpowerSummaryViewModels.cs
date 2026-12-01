using System.Collections.Generic;

namespace ViewModels;

/// <summary>One row of the Manpower Summary Report per mother organisation.</summary>
public class ManpowerSummaryRow
{
    public int OrgId { get; set; }
    public string OrgName { get; set; } = string.Empty;
    public string OrgNameBN { get; set; } = string.Empty;
    /// <summary>Authorised strength: SUM of VacancyDistribution.Quantity for this org.</summary>
    public int Auth { get; set; }
    /// <summary>Held strength: COUNT of serving employees (PostingStatus = Servings) for this org.</summary>
    public int Held { get; set; }
    /// <summary>Deficiency = Max(0, Auth - Held). Computed server-side.</summary>
    public int Def { get; set; }
    /// <summary>Surplus = Max(0, Held - Auth). Computed server-side.</summary>
    public int Sur { get; set; }
    /// <summary>Count of employees received (posting in) to this org during the selected period.</summary>
    public int PostingIn { get; set; }
    /// <summary>Count of employees posted out from this org during the selected period.</summary>
    public int PostingOut { get; set; }
    public string? Remark { get; set; }
}

/// <summary>Totals row summing all numeric columns.</summary>
public class ManpowerSummaryTotals
{
    public int Auth { get; set; }
    public int Held { get; set; }
    public int Def { get; set; }
    public int Sur { get; set; }
    public int PostingIn { get; set; }
    public int PostingOut { get; set; }
}

/// <summary>Full API response for the Manpower Summary Report.</summary>
public class ManpowerSummaryResponse
{
    public List<ManpowerSummaryRow> Rows { get; set; } = new();
    public ManpowerSummaryTotals Totals { get; set; } = new();

    /// <summary>
    /// Names (English) of the RAB Units the current user is restricted to.
    /// null = unrestricted (full access). Non-null (possibly empty) = scoped view.
    /// Used by the UI to display the restricted scope below the report title.
    /// </summary>
    public List<string>? AccessibleRabUnitNames { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleRabUnitNames"/>.</summary>
    public List<string>? AccessibleRabUnitNamesBN { get; set; }

    /// <summary>
    /// Names (English) of the Member Types the current user is restricted to.
    /// null = unrestricted (caller has no member-type rows configured, sees all).
    /// Non-null = scoped view; values shown alongside the unit scope in the UI title.
    /// </summary>
    public List<string>? AccessibleMemberTypeNames { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleMemberTypeNames"/>.</summary>
    public List<string>? AccessibleMemberTypeNamesBN { get; set; }
}
