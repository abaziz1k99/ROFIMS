#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportLeave. One row per APPROVED
/// LeaveApplication. Same employee columns as
/// <see cref="DynamicReportEmployeeBaseView"/> (the view is built on top of
/// vw_DynamicReportEmployeeBase via SELECT b.*) plus the leave-specific columns
/// (type, from/to dates, day count, reliever, certificate no.). Keyed by
/// LeaveApplicationId.
/// </summary>
[Table("vw_DynamicReportLeave")]
public class DynamicReportLeaveView
{
    [Key]
    public int LeaveApplicationId { get; set; }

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

    // ── Leave-specific columns ────────────────────────────────────────────
    public int? LeaveTypeId { get; set; }
    public string LeaveType { get; set; }
    public string LeaveTypeBN { get; set; }
    /// <summary>Start of leave (LeaveApplication summary FromDate).</summary>
    public DateOnly? LeaveFrom { get; set; }
    /// <summary>End of leave (LeaveApplication summary ToDate).</summary>
    public DateOnly? LeaveTo { get; set; }
    /// <summary>Inclusive leave length in days (null when either bound is missing).</summary>
    public int? LeaveDays { get; set; }
    public string LeaveCertificateNo { get; set; }
    public string AddressDuringLeave { get; set; }
    public string RelieverName { get; set; }
    public string RelieverNameBN { get; set; }
    public string RelieverServiceId { get; set; }
    public string LeaveRemarks { get; set; }
}
