using System.Collections.Generic;

namespace ViewModels;

public class ServingMemberFilterOptionsItem
{
    public int CodeId { get; set; }
    public string CodeValueEN { get; set; }
    /// <summary>Owning Mother Organization (CommonCode.OrgId). Set for Ranks/Corps/Trades so the
    /// client can cascade those dropdowns from the selected Mother Organization. Null otherwise.</summary>
    public int? OrgId { get; set; }

    /// <summary>Parent CommonCode (CommonCode.ParentCodeId). Set for Trades (parent = Corps CodeId) so the
    /// client can cascade the Trade dropdown from the selected Corps. Null otherwise.</summary>
    public int? ParentCodeId { get; set; }
}

public class ServingMemberFilterOptions
{
    public List<ServingMemberFilterOptionsItem> RabUnits { get; set; } = new();
    public List<ServingMemberFilterOptionsItem> Ranks { get; set; } = new();
    public List<ServingMemberFilterOptionsItem> Corps { get; set; } = new();
    public List<ServingMemberFilterOptionsItem> Trades { get; set; } = new();
    public List<ServingMemberFilterOptionsItem> Districts { get; set; } = new();
    public List<ServingMemberFilterOptionsItem> Appointments { get; set; } = new();
}
