#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportEmployeeEducation. One row per
/// (employee × education record) — backs the Individual Personnel →
/// Education report. RowKey = "{EmployeeID}-{EducationId}".
/// </summary>
[Table("vw_DynamicReportEmployeeEducation")]
public class DynamicReportEmployeeEducationView
{
    [Key]
    public string RowKey { get; set; }

    // ── Education-specific ─────────────────────────────────────────────
    public int EducationId { get; set; }
    public int EmployeeID { get; set; }

    public int? ExamNameId { get; set; }
    public string ExamName { get; set; }
    public string ExamNameBN { get; set; }

    public int? InstituteTypeId { get; set; }
    public string InstituteType { get; set; }
    public string InstituteTypeBN { get; set; }

    public int? InstituteNameId { get; set; }
    public string InstituteName { get; set; }
    public string InstituteNameBN { get; set; }

    public int? DepartmentNameId { get; set; }
    public string DepartmentName { get; set; }
    public string DepartmentNameBN { get; set; }

    public int? SubjectNameId { get; set; }
    public string SubjectName { get; set; }
    public string SubjectNameBN { get; set; }

    public int? GradeId { get; set; }
    public string Grade { get; set; }
    public string GradeBN { get; set; }

    public DateOnly? EducationDateFrom { get; set; }
    public DateOnly? EducationDateTo { get; set; }
    public int? PassingYear { get; set; }
    public string GradePoint { get; set; }
    public string EducationRemarks { get; set; }

    // ── Employee enrichment (mirrors DynamicReportEmployeeBaseView) ────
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
}
