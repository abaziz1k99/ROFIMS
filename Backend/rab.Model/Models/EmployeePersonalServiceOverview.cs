#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EmployeePersonalServiceOverview.
/// Extends EmployeeServiceOverview with Other Personal Information: Course/Batch, Education, Professional/Personal Qualification,
/// Gallantry Awards, Blood Group, NID, Mobile, Email, Emergency Contact, DOB, Religion, Passport, Marital Status, Height, Weight, Medical Category, Identification Mark.
/// </summary>
[Table("vw_EmployeePersonalServiceOverview")]
public class EmployeePersonalServiceOverview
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
    public bool? Status { get; set; }
    public string PostingStatus { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }
    public string PermanentDistrictTypeNameBN { get; set; }

    // Other Personal Information
    public string NID { get; set; }
    public string NidOld { get; set; }
    public string CourseBatch { get; set; }
    public string Batch { get; set; }
    public string BatchBN { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string BloodGroup { get; set; }
    public string MobileNo { get; set; }
    public string MobileNoOfficial { get; set; }
    public string EmailAddress { get; set; }
    public string EmergencyContactNo { get; set; }
    public string PassportNo { get; set; }
    public string IdentificationMark { get; set; }
    public decimal? Height { get; set; }
    public byte? Weight { get; set; }
    public string GallantryAwardsDecoration { get; set; }
    public string GallantryAwardsDecorationBN { get; set; }
    public string GallantryAwardsDecorationId { get; set; }
    public int? ReligionId { get; set; }
    public string Religion { get; set; }
    public string ReligionBN { get; set; }
    public int? MaritalStatusId { get; set; }
    public string MaritalStatus { get; set; }
    public string MaritalStatusBN { get; set; }
    public int? EducationQualificationId { get; set; }
    public string EducationQualification { get; set; }
    public string EducationQualificationBN { get; set; }
    // ...Id columns carry a comma-separated CommonCode id CSV (multi-select);
    // the unsuffixed columns carry the comma-joined labels.
    public string ProfessionalQualificationId { get; set; }
    public string ProfessionalQualification { get; set; }
    public string ProfessionalQualificationBN { get; set; }
    public string PersonalQualificationId { get; set; }
    public string PersonalQualification { get; set; }
    public string PersonalQualificationBN { get; set; }
    /// <summary>Raw CSV of CommonCode ids from EmployeeInfo.SpecialQualifications.</summary>
    public string SpecialQualificationIds { get; set; }
    /// <summary>Comma-joined English labels resolved from SpecialQualification CommonCode rows.</summary>
    public string SpecialQualifications { get; set; }
    /// <summary>Comma-joined Bangla labels resolved from SpecialQualification CommonCode rows.</summary>
    public string SpecialQualificationsBN { get; set; }
    public int? MedicalCategoryId { get; set; }
    public string MedicalCategory { get; set; }
    public string MedicalCategoryBN { get; set; }
    public bool? HasInvestigationExp { get; set; }
    public string InvestigationExpDetails { get; set; }

    /// <summary>RAB Orientation Training status, from EmployeeInfo.IsRFTSComplted.</summary>
    public RftsStatus? IsRFTSComplted { get; set; }
    /// <summary>Why the member was marked Not Applicable; NULL for every other status.</summary>
    public string RftsRemark { get; set; }

    /// <summary>JSON array of profile image reference(s): e.g. [{"FileId":3,"fileName":"photo.png"}]. Stored in EmployeeInfo.ProfileImages.</summary>
    public string ProfileImages { get; set; }
}
