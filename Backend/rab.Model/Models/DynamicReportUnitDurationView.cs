#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportUnitDuration. Per-stint view
/// (one row per PreviousRABServiceInfo posting) backing the dynamic "Unit
/// Durations" report. Same employee columns as
/// <see cref="DynamicReportEmployeeBaseView"/> (the view is built on top of
/// vw_DynamicReportEmployeeBase via SELECT b.*) plus the stint's RAB Unit +
/// service window. Keyed by PreviousRABServiceID (unique per stint).
/// </summary>
[Table("vw_DynamicReportUnitDuration")]
public class DynamicReportUnitDurationView
{
    [Key]
    public int PreviousRABServiceID { get; set; }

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
    /// <summary>EquivalentName CommonCode id — its SortOrder is the RAB seniority ladder.</summary>
    public int? RabRankId { get; set; }
    public string RabRank { get; set; }
    public string RabRankBN { get; set; }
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

    // ── Stint-specific columns ────────────────────────────────────────────
    /// <summary>RAB Unit (CommonCode) of THIS stint — drives the required-unit filter.</summary>
    public int? StintUnitId { get; set; }
    public string StintUnit { get; set; }
    public string StintUnitBN { get; set; }
    /// <summary>This stint's start date (the "From" shown in the report).</summary>
    public DateOnly? StintServiceFrom { get; set; }
    /// <summary>This stint's end date (null = still open).</summary>
    public DateOnly? StintServiceTo { get; set; }
    public bool? StintIsActive { get; set; }

    // ── Reliever / posted-out columns (resolved by vw_ReportLongStayNominalRoll) ──
    public string RelieverServiceId { get; set; }
    public DateOnly? RelieverJoiningDate { get; set; }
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
}
