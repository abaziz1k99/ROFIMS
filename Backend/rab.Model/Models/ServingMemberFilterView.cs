#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ServingMemberFilter.
/// Extends EmployeeServiceOverview with NID, NameBangla, WifePermanentDistrict for filtering.
/// </summary>
[Table("vw_ServingMemberFilter")]
public class ServingMemberFilterView
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string NameEnglish { get; set; }
    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public int? MotherOrganizationId { get; set; }
    public string MotherOrganization { get; set; }
    public int? ArmyRankId { get; set; }
    public string ArmyRank { get; set; }
    public int? CorpsId { get; set; }
    public string Corps { get; set; }
    public int? TradeId { get; set; }
    public string Trade { get; set; }
    public string TradeRemarks { get; set; }
    public int? GenderId { get; set; }
    public string Gender { get; set; }
    public DateOnly? DateOfCommission { get; set; }
    public DateOnly? DateOfJoiningInServiceTraining { get; set; }
    public int? MotherUnitId { get; set; }
    public string MotherUnit { get; set; }
    public string Location { get; set; }
    public int? RABUnitId { get; set; }
    public string RABUnit { get; set; }
    public int? RABWingCodeId { get; set; }
    public int? RABBranchCodeId { get; set; }
    public int? RABSubBranchCodeId { get; set; }
    public int? RABSectionCodeId { get; set; }
    public int? RABSubSectionCodeId { get; set; }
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
    public string NameBangla { get; set; }
    public string NID { get; set; }
    public string NIDOld { get; set; }
    public int? WifePermanentDistrictType { get; set; }
    public string WifePermanentDistrictTypeName { get; set; }
    public string WifePermanentDistrictTypeNameBN { get; set; }
    /// <summary>From PreviousRABServiceInfo (IsCurrentlyActive=1, Top 1): current RAB posting start date.</summary>
    public DateOnly? RABServiceFrom { get; set; }
    /// <summary>From PreviousRABServiceInfo (IsCurrentlyActive=1, Top 1): current RAB posting end date.</summary>
    public DateOnly? RABServiceTo { get; set; }
    /// <summary>SortOrder of the member's Mother Org (used for list ordering).</summary>
    public int? MotherOrgSortOrder { get; set; }
    /// <summary>SortOrder of the member's Rank (used for list ordering).</summary>
    public int? RankSortOrder { get; set; }
    /// <summary>SortOrder of the member's Corps (used for list ordering).</summary>
    public int? CorpsSortOrder { get; set; }
    /// <summary>SortOrder of the member's Trade (used for list ordering).</summary>
    public int? TradeSortOrder { get; set; }
}
