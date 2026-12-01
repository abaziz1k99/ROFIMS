#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportMovement. One row per
/// (movement × member) for every active movement (Status = 1). Same employee
/// columns as <see cref="DynamicReportEmployeeBaseView"/> (the view is built on
/// top of vw_DynamicReportEmployeeBase via SELECT b.*) plus the movement-specific
/// columns (type / order-type / reason / current + destined unit / dates /
/// returned flag). Keyed by RowKey (EmployeeID alone is not unique across
/// movements).
/// </summary>
[Table("vw_DynamicReportMovement")]
public class DynamicReportMovementView
{
    [Key]
    public string RowKey { get; set; }

    public int EmployeeID { get; set; }
    public int MovementId { get; set; }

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

    // ── Movement-specific columns ─────────────────────────────────────────
    /// <summary>MovementType enum int (1 Permanent | 2 Temporary).</summary>
    public int? MovementTypeId { get; set; }
    public string MovementType { get; set; }
    public string MovementTypeBN { get; set; }

    /// <summary>MoveOrderType enum int (1 CC | 2 MO | 3 Art.47 Handover | 4 Art.47 Takeover).</summary>
    public int? MoveOrderTypeId { get; set; }
    public string MoveOrderType { get; set; }
    public string MoveOrderTypeBN { get; set; }

    public int? MovementReasonId { get; set; }
    public string MovementReason { get; set; }
    public string MovementReasonBN { get; set; }

    /// <summary>Current/present unit — unit being left (CurrentUnitId, else serving unit).</summary>
    public string CurrentUnit { get; set; }
    public string CurrentUnitBN { get; set; }

    /// <summary>Destined unit — RAB unit being joined (DestinedRABUnitId), else destined mother unit.</summary>
    public int? DestinedRABUnitId { get; set; }
    public string DestinedUnit { get; set; }
    public string DestinedUnitBN { get; set; }

    public DateOnly? DateOfRelease { get; set; }
    public DateOnly? DateOfReduce { get; set; }
    public DateOnly? TakeoverDate { get; set; }
    public DateOnly? HandoverDate { get; set; }

    /// <summary>True once a temporary movement's return has been recorded.</summary>
    public bool IsReturned { get; set; }
    public DateOnly? ReturnDate { get; set; }

    public string MovementRemarks { get; set; }
}
