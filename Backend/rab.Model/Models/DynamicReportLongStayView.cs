#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportLongStay. Per-employee view that
/// backs BOTH the "Stay over (N) Years" and "Stay After Reliever Joined"
/// dynamic reports. Same employee columns as
/// <see cref="DynamicReportEmployeeBaseView"/> (the view is built on top of
/// vw_DynamicReportEmployeeBase via SELECT b.*) plus the reliever / posted-out
/// columns resolved by vw_ReportLongStayNominalRoll. ONE ROW PER EMPLOYEE.
/// </summary>
[Table("vw_DynamicReportLongStay")]
public class DynamicReportLongStayView
{
    [Key]
    public int EmployeeID { get; set; }

    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public string NameEnglish { get; set; }
    public string NameBangla { get; set; }
    public string NID { get; set; }
    public string NIDOld { get; set; }

    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string PrefixBN { get; set; }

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

    public int? RABUnitId { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public DateOnly? RABServiceFrom { get; set; }
    public DateOnly? RABServiceTo { get; set; }

    public bool? Status { get; set; }
    public string PostingStatus { get; set; }
    public DateOnly? JoiningDate { get; set; }

    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }

    public DateOnly? DOB { get; set; }
    public int? ReligionId { get; set; }
    public string ReligionName { get; set; }
    public string BloodGroup { get; set; }
    public int? MaritalStatusId { get; set; }
    public string MaritalStatusName { get; set; }
    public string MobileNo { get; set; }
    public string Email { get; set; }

    public int? OfficerTypeId { get; set; }
    public string OfficerType { get; set; }
    public string OfficerTypeBN { get; set; }

    public int? RABWingId { get; set; }
    // Deeper org-tree placement levels (from base view b.*) — queryable ids
    // for the cascading org-tree filter (rabOrgNode).
    public int? RABBranchId { get; set; }
    public int? RABSubBranchId { get; set; }
    public int? RABSectionId { get; set; }
    public int? RABSubSectionId { get; set; }
    public string RABWing { get; set; }
    public string RABWingBN { get; set; }

    /// <summary>EquivalentName CommonCode id — its SortOrder is the RAB seniority ladder.</summary>
    public int? RabRankId { get; set; }
    public string RabRank { get; set; }
    public string RabRankBN { get; set; }

    public string PersonalQualificationId { get; set; }
    public string PersonalQualification { get; set; }
    public string PersonalQualificationBN { get; set; }

    public string ProfessionalQualificationId { get; set; }
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }

    // Gallantry Awards / Decorations + full RAB org-tree placement (from base view).
    public string Awards { get; set; }
    public string AwardsBN { get; set; }
    public string RABUnitHierarchy { get; set; }
    public string RABUnitHierarchyBN { get; set; }

    public string SpecialQualifications { get; set; }

    // ── Long-stay / reliever-specific columns ─────────────────────────────
    /// <summary>"বদলিকৃত ইউনিট" — MotherOrg name of the latest
    /// PermanentPostingMORecord.PostingUnitId.</summary>
    public string PostedOutUnit { get; set; }
    public string PostedOutUnitBN { get; set; }

    /// <summary>Latest PermanentPostingMORecord.PostingUnitId. NULL ⇒ the member is
    /// NOT actually posted out (half-entered record), so the posted-out report modes
    /// exclude the row. Filtered on instead of PostedOutUnit so a unit id pointing at
    /// a deleted MotherOrg is not mistaken for "no posting unit".</summary>
    public int? PostedOutUnitId { get; set; }

    /// <summary>Latest PermanentPostingMORecord.IsTransferWithoutReliever — the
    /// বিমোচক ব্যতীত বদলি flag. Such a member is releasable without waiting for anyone.</summary>
    public bool? IsTransferWithoutReliever { get; set; }

    /// <summary>Office-order format stamped on the latest posted-out record
    /// (PermanentPostingMORecord.OrderFormat): 'Formal' | 'Clearance' | NULL.</summary>
    public string OrderFormat { get; set; }

    /// <summary>The reliever's own EmployeeInfo.PostingStatus. NULL when no reliever has
    /// joined. 'ExMember' means the reliever has since left, so they no longer relieve.</summary>
    public string RelieverPostingStatus { get; set; }
    /// <summary>Latest PermanentPostingMORecord.Id — non-null ⇒ member is in the
    /// posted-out list (drives the "Stand Release" / all-posted-out mode).</summary>
    public int? PostedOutRecordId { get; set; }
    /// <summary>Latest PermanentPostingMORecord.PostingOrderDate.</summary>
    public DateOnly? PostingOrderDate { get; set; }
    /// <summary>Latest PermanentPostingMORecord.PossibleReleaseDate (Stand Release filter).</summary>
    public DateOnly? PossibleReleaseDate { get; set; }
    /// <summary>ServiceId of the resolved reliever (EmployeeInfo, else joinee-detail).</summary>
    public string RelieverServiceId { get; set; }
    /// <summary>EmployeeInfo.JoiningDate of the reliever (set only when the
    /// reliever has actually joined RAB).</summary>
    public DateOnly? RelieverJoiningDate { get; set; }
    // Reliever identity — joined EmployeeInfo row preferred, else joinee-detail.
    public string RelieverName { get; set; }
    public string RelieverNameBN { get; set; }
    public string RelieverRank { get; set; }
    public string RelieverRankBN { get; set; }
    public string RelieverCorps { get; set; }
    public string RelieverCorpsBN { get; set; }
    public string RelieverTrade { get; set; }
    public string RelieverTradeBN { get; set; }
    /// <summary>Expected joining date of the reliever (PermanentPostingJoineeDetail).</summary>
    public DateOnly? PossibleJoiningDate { get; set; }
    /// <summary>Latest joinee-detail IsAddedInNewJoineeDataEntry — false ⇒ new-joinee
    /// data entry is still pending (drives the "New Posting Person List" mode).</summary>
    public bool? JoineeEntryAdded { get; set; }
    /// <summary>Reliever's EmployeeID — NOT NULL only when the reliever has a
    /// real EmployeeInfo row (drives the Stay-After-Reliever filter).</summary>
    public int? RelieverEmployeeIdInEmployeeInfo { get; set; }
    /// <summary>ServiceFrom of the current active PreviousRABServiceInfo.</summary>
    public DateOnly? CurrentUnitFrom { get; set; }
}
