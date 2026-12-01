using System.Collections.Generic;

namespace ViewModels;

/// <summary>One member-type row (e.g. Offr / DAD / OR's) inside an org block.</summary>
public class MemberTypeWiseRow
{
    public int    MemberTypeId       { get; set; }
    public string MemberTypeName     { get; set; } = string.Empty;
    public string MemberTypeNameBN   { get; set; } = string.Empty;
    public int    Auth               { get; set; }
    public int    Held               { get; set; }
    /// <summary>Deficiency = Max(0, Auth - Held).</summary>
    public int    Def                { get; set; }
    /// <summary>Surplus = Max(0, Held - Auth).</summary>
    public int    Sur                { get; set; }
    /// <summary>Count of in-flight posting-out orders: PermanentPostingMORecord rows whose posted-out employee still has PostingStatus != ExMember.</summary>
    public int    PostedOut          { get; set; }
    public string Remarks            { get; set; } = string.Empty;
}

/// <summary>All member-type rows for one mother organisation.</summary>
public class MemberTypeWiseOrgBlock
{
    public int                       OrgId     { get; set; }
    public string                    OrgName   { get; set; } = string.Empty;
    public string                    OrgNameBN { get; set; } = string.Empty;
    public List<MemberTypeWiseRow>   Rows      { get; set; } = new();
    /// <summary>Column totals for this org only.</summary>
    public MemberTypeWiseRow         Subtotal  { get; set; } = new();
}

/// <summary>Full API response for the Member-Type-Wise (Org & Employee-Type) Manpower report.</summary>
public class MemberTypeWiseManpowerResponse
{
    public List<MemberTypeWiseOrgBlock> Orgs       { get; set; } = new();
    /// <summary>Grand total across all organisations.</summary>
    public MemberTypeWiseRow            GrandTotal { get; set; } = new();

    /// <summary>
    /// Names (English) of the RAB Units the current user is restricted to.
    /// null = unrestricted (no scope line shown). Non-null (possibly empty) = scoped view.
    /// </summary>
    public List<string>? AccessibleRabUnitNames   { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleRabUnitNames"/>.</summary>
    public List<string>? AccessibleRabUnitNamesBN { get; set; }

    /// <summary>
    /// Names (English) of the Member Types the current user is restricted to.
    /// null = unrestricted. Non-null = scoped view; shown alongside the unit scope in the UI title.
    /// </summary>
    public List<string>? AccessibleMemberTypeNames   { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleMemberTypeNames"/>.</summary>
    public List<string>? AccessibleMemberTypeNamesBN { get; set; }
}
