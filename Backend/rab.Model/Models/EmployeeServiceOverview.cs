#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EmployeeServiceOverview.
/// Basic service information for serving members (PostingStatus=Servings, Status=true, RABID not null, DateOfCommission not null).
/// </summary>
[Table("vw_EmployeeServiceOverview")]
public class EmployeeServiceOverview
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string PrefixBN { get; set; }
    public string NameEnglish { get; set; }
    public string NameBN { get; set; }
    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public string AppointmentBN { get; set; }
    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public string MemberTypeBN { get; set; }
    public int? MotherOrganizationId { get; set; }
    public string MotherOrganization { get; set; }
    public string MotherOrganizationBN { get; set; }
    public int? ArmyRankId { get; set; }
    public string ArmyRank { get; set; }
    public string ArmyRankBN { get; set; }
    public int? CorpsId { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public int? TradeId { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string TradeRemarks { get; set; }
    public int? GenderId { get; set; }
    public string Gender { get; set; }
    public string GenderBN { get; set; }
    public DateOnly? DateOfCommission { get; set; }
    public DateOnly? DateOfJoiningInServiceTraining { get; set; }
    public int? MotherUnitId { get; set; }
    public string MotherUnit { get; set; }
    public string MotherUnitBN { get; set; }
    public string Location { get; set; }
    public string LocationBN { get; set; }
    public int? RABUnitId { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public int? RABWingCodeId { get; set; }
    public int? RABBranchCodeId { get; set; }
    public int? RABSubBranchCodeId { get; set; }
    public int? RABSectionCodeId { get; set; }
    public int? RABSubSectionCodeId { get; set; }
    /// <summary>Deepest org level on active posting (RAB CommonCode hierarchy).</summary>
    public int? OrganogramPlacementCodeId { get; set; }
    public bool? Status { get; set; }
    public string PostingStatus { get; set; }
    public string IsSendingNotesheetStatus { get; set; }
    public string InterPostingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string InterPostingRemarkType { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }
    public string PermanentDistrictTypeNameBN { get; set; }

    /// <summary>Combined remark set (present status + inter-posting joining + leave +
    /// temp move + additional) from vw_MemberAllRemarks, each on its own line. Filled
    /// per page in the repository — not a column on vw_EmployeeServiceOverview.</summary>
    [NotMapped]
    public string AllRemarks { get; set; }
    [NotMapped]
    public string AllRemarksBN { get; set; }
}
