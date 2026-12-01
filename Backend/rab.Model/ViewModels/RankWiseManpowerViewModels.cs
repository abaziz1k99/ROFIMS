using System.Collections.Generic;

namespace ViewModels;

/// <summary>One rank row inside an org block for the Rank-Wise Manpower report.</summary>
public class RankWiseRankRow
{
    public int    RankId     { get; set; }
    public string RankName   { get; set; } = string.Empty;
    public string RankNameBN { get; set; } = string.Empty;
    public int    Auth       { get; set; }
    public int    Held       { get; set; }
    /// <summary>Deficiency = Max(0, Auth - Held).</summary>
    public int    Def        { get; set; }
    /// <summary>Surplus = Max(0, Held - Auth).</summary>
    public int    Sur        { get; set; }
    /// <summary>Def % = (Def / Auth) × 100, rounded to 1 decimal. 0 when Auth = 0.</summary>
    public double DefPct     { get; set; }
    /// <summary>Count of in-flight posting-out orders: PermanentPostingMORecord rows whose posted-out employee still has PostingStatus != ExMember.</summary>
    public int    PostedOut  { get; set; }
}

/// <summary>All ranks for one mother organisation.</summary>
public class RankWiseOrgBlock
{
    public int           OrgId     { get; set; }
    public string        OrgName   { get; set; } = string.Empty;
    public string        OrgNameBN { get; set; } = string.Empty;
    public List<RankWiseRankRow> Rows     { get; set; } = new();
    /// <summary>Column totals for this org only.</summary>
    public RankWiseRankRow       Subtotal { get; set; } = new();
}

/// <summary>Full API response for the Rank-Wise Manpower report.</summary>
public class RankWiseManpowerResponse
{
    public List<RankWiseOrgBlock> Orgs       { get; set; } = new();
    /// <summary>Grand total across all organisations.</summary>
    public RankWiseRankRow        GrandTotal { get; set; } = new();

    /// <summary>
    /// Names (English) of the RAB Units the current user is restricted to.
    /// null = unrestricted (no scope line shown). Non-null (possibly empty) = scoped view.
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
