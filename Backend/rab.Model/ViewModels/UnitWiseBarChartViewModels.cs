using System.Collections.Generic;

namespace ViewModels;

public class MemberTypeOption
{
    public int    MemberTypeId     { get; set; }
    public string MemberTypeName   { get; set; } = string.Empty;
    public string MemberTypeNameBN { get; set; } = string.Empty;
}

public class RankOption
{
    public int    RankId       { get; set; }
    public string RankName     { get; set; } = string.Empty;
    public string RankNameBN   { get; set; } = string.Empty;
    /// <summary>Owning mother org id, so the UI can cascade-filter ranks by selected org.</summary>
    public int    OrgId        { get; set; }
    /// <summary>Owning mother org name so the dropdown can disambiguate same-named ranks across orgs.</summary>
    public string OrgName      { get; set; } = string.Empty;
    public string OrgNameBN    { get; set; } = string.Empty;
    /// <summary>Member-type CommonCode id (rank.ParentCodeId). Lets the UI cascade-filter ranks by selected member type.</summary>
    public int?   MemberTypeId { get; set; }
}

public class TradeOption
{
    public int    TradeId     { get; set; }
    public string TradeName   { get; set; } = string.Empty;
    public string TradeNameBN { get; set; } = string.Empty;
}

public class UnitBarItem
{
    public int    UnitId     { get; set; }
    public string UnitName   { get; set; } = string.Empty;
    public string UnitNameBN { get; set; } = string.Empty;
    public int    Count      { get; set; }
}

public class UnitWiseBarChartResponse
{
    public List<MotherUnitOrgOption> Orgs        { get; set; } = new();
    public List<MemberTypeOption>    MemberTypes { get; set; } = new();
    public List<RankOption>          Ranks       { get; set; } = new();
    public List<TradeOption>         Trades      { get; set; } = new();
    public List<UnitBarItem>         Units       { get; set; } = new();
    public int Total { get; set; }

    /// <summary>
    /// Names (English) of the RAB Units the current user is restricted to.
    /// null = unrestricted (no scope line shown). Non-null = scoped view.
    /// </summary>
    public List<string>? AccessibleRabUnitNames { get; set; }

    /// <summary>Bangla names paired with <see cref="AccessibleRabUnitNames"/>.</summary>
    public List<string>? AccessibleRabUnitNamesBN { get; set; }
}
