using System;

namespace ViewModels;

/// <summary>
/// Filter criteria for presently serving members list.
/// Home District = Permanent Address District (own). Wife Home District = Wife Permanent Address District.
/// </summary>
public class ServingMemberFilterRequest
{
    public string RabId { get; set; }
    public string ServiceId { get; set; }
    public string NidId { get; set; }
    public string NameBangla { get; set; }
    public string NameEnglish { get; set; }
    /// <summary>Mother Organization (MotherOrg.OrgId). Also scopes the Rank/Corps/Trade dropdowns on the client.</summary>
    public int? MotherOrganizationId { get; set; }
    public int? RabUnitId { get; set; }
    public int? RankId { get; set; }
    public int? CorpsId { get; set; }
    public int? TradeId { get; set; }
    public DateOnly? JoiningDateFrom { get; set; }
    public DateOnly? JoiningDateTo { get; set; }
    /// <summary>Permanent Address District (own / "Won Home District").</summary>
    public int? PermanentDistrictType { get; set; }
    /// <summary>Wife Permanent Address District ("Wife Home District").</summary>
    public int? WifePermanentDistrictType { get; set; }
    public int? AppointmentId { get; set; }

    /// <summary>Filter serving members whose organogram placement lies in this CommonCode node’s subtree (including the node).</summary>
    public int? OrganogramNodeCodeId { get; set; }

    /// <summary>Single-box quick search: matches Service ID OR RAB ID (contains).</summary>
    public string QuickSearch { get; set; }
}
