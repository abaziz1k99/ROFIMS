#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicSearchEmployee.
/// Extends ServingMemberFilterView with PersonalInfo fields for dynamic search.
/// </summary>
[Table("vw_DynamicSearchEmployee")]
public class DynamicSearchEmployeeView
{
    [Key]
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
    public DateOnly? JoiningDate { get; set; }
    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }
    public string NameBangla { get; set; }
    public string NID { get; set; }
    public int? WifePermanentDistrictType { get; set; }
    public string WifePermanentDistrictTypeName { get; set; }
    public string WifePermanentDistrictTypeNameBN { get; set; }
    public DateOnly? RABServiceFrom { get; set; }
    public DateOnly? RABServiceTo { get; set; }

    // Additional PersonalInfo fields
    public DateOnly? DOB { get; set; }
    public int? ReligionId { get; set; }
    public string ReligionName { get; set; }
    public string BloodGroup { get; set; }
    public int? MaritalStatusId { get; set; }
    public string MaritalStatusName { get; set; }
    public string MobileNo { get; set; }
    public string MobileNoOfficial { get; set; }
    public string Email { get; set; }

    // Identity / personal documents
    public string NIDOld { get; set; }
    public string PassportNo { get; set; }
    public string IdentificationMark { get; set; }
    public string EmergencyContact { get; set; }
    public string PersonalBatch { get; set; }
    public bool? HasInvestigationExp { get; set; }
    public string InvestigationExpDetails { get; set; }

    // Qualification / awards / status (CommonCode foreign keys + flags)
    // Professional/Personal Qualification are now comma-separated CommonCode id CSVs
    // (multi-select). See PersonalInfo.ProfessionalQualification.
    public string ProfessionalQualification { get; set; }
    public string PersonalQualification { get; set; }
    public string Awards { get; set; }
    public int? LastEducationalQualification { get; set; }
    public int? MedicalCategory { get; set; }
    public int? Tribal { get; set; }
    public int? FreedomFighter { get; set; }
    public decimal? Height { get; set; }
    public byte? Weight { get; set; }
    public bool? LeavingStatus { get; set; }
    public string DrivingLicenseNo { get; set; }
    public string ServiceIdCardNo { get; set; }
    public string PresentStatus { get; set; }

    // EmployeeInfo extras
    public int? OfficerTypeId { get; set; }
    public string SpecialQualifications { get; set; }

    /// <summary>
    /// JSON array of profile image reference(s): e.g. [{"FileId":3,"fileName":"photo.png"}].
    /// From EmployeeInfo.ProfileImages. Used by Dynamic Search to render a row thumbnail.
    /// </summary>
    public string ProfileImages { get; set; }

    /// <summary>
    /// Canonical phonetic key of NameEnglish (mirrors EmployeeInfo.PhoneticKey).
    /// Used by Dynamic Search to match Bengali-romanization variants.
    /// </summary>
    public string NameEnglishPhonetic { get; set; }
}
