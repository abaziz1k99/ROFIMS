#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportFamilyMember. Family-member-
/// cardinality counterpart to <see cref="DynamicReportEmployeeView"/> — one
/// row per FamilyInfo row, joined to the full employee record.
///
/// An employee with three family members appears three times, each row
/// carrying the SAME employee/service/personal fields plus the family-
/// specific columns (FMID, FamilyMemberName, Relation, Occupation,
/// OccupationDetails). The composite <see cref="RowKey"/>
/// ("{EmployeeID}-{FMID}") uniquely identifies a row across pages.
/// </summary>
[Table("vw_DynamicReportFamilyMember")]
public class DynamicReportFamilyMemberView
{
    [Key]
    public string RowKey { get; set; }

    // ── Family-specific ─────────────────────────────────────────────────
    public int FMID { get; set; }
    public int EmployeeID { get; set; }
    public string FamilyMemberName { get; set; }
    public string FamilyMemberNameBN { get; set; }

    public int? RelationId { get; set; }
    public string Relation { get; set; }
    public string RelationBN { get; set; }

    public int? OccupationId { get; set; }
    public string Occupation { get; set; }
    public string OccupationBN { get; set; }

    public string OccupationDetails { get; set; }

    public string FamilyMemberNID { get; set; }
    public string FamilyMemberMobile { get; set; }
    public string FamilyMemberEmail { get; set; }
    public DateOnly? FamilyMemberDOB { get; set; }

    // ── Employee enrichment (mirrors DynamicReportEmployeeView) ────────
    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public string NameEnglish { get; set; }
    public string NameBangla { get; set; }
    public string NID { get; set; }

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
    // Deeper org-tree placement levels (queryable ids for the rabOrgNode filter).
    public int? RABWingId { get; set; }
    public int? RABBranchId { get; set; }
    public int? RABSubBranchId { get; set; }
    public int? RABSectionId { get; set; }
    public int? RABSubSectionId { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public string RabRank { get; set; }
    public string RabRankBN { get; set; }

    // Professional Qualification + Gallantry Awards (CSV→labels) and full RAB
    // org-tree placement — resolved in vw_DynamicReportFamilyMember.
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }
    public string Awards { get; set; }
    public string AwardsBN { get; set; }
    public string RABUnitHierarchy { get; set; }
    public string RABUnitHierarchyBN { get; set; }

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
}
