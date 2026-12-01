#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportEmployee. Extends the
/// dynamic-search view with address fields plus bilingual labels for the
/// coded fields the source view only resolves to EN, so the dynamic report
/// can render the same composite Personnel / Address cells as the
/// hand-rolled address-location report.
///
/// Cardinality: ONE ROW PER (employee × address). An employee with both a
/// Permanent and a Present address appears twice; an employee with no
/// addresses appears once with the address columns null. The composite
/// `RowKey` ("{EmployeeID}-{AddressId}") uniquely identifies a row across
/// pages so the frontend's lazy-load `trackBy` stays stable.
/// </summary>
[Table("vw_DynamicReportEmployee")]
public class DynamicReportEmployeeView
{
    [Key]
    public string RowKey { get; set; }

    // ── Employee / service columns ──────────────────────────────────────
    public int EmployeeID { get; set; }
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
    // org-tree placement — resolved in vw_DynamicReportEmployee.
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

    // ── Address row (LEFT-joined; null when employee has no address) ────
    public int? AddressId { get; set; }
    public bool? AddressActive { get; set; }
    public string LocationType { get; set; }
    public int? FMID { get; set; }
    public string HouseRoad { get; set; }
    public string AddressAreaEN { get; set; }
    public string AddressAreaBN { get; set; }
    public string PostCode { get; set; }

    public int? DivisionId { get; set; }
    public string Division { get; set; }
    public string DivisionBN { get; set; }

    public int? DistrictId { get; set; }
    public string District { get; set; }
    public string DistrictBN { get; set; }

    public int? UpazilaId { get; set; }
    public string Upazila { get; set; }
    public string UpazilaBN { get; set; }

    public int? PostOfficeId { get; set; }
    public string PostOffice { get; set; }
    public string PostOfficeBN { get; set; }

    public string AddressOwner { get; set; }
    public string AddressOwnerBN { get; set; }
    public int? AddressOwnerRelationId { get; set; }
}
