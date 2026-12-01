#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicReportEmployeeCourse. One row per
/// (employee × course) — backs the standalone Course report that surfaces
/// EVERY course for a matching employee (search by RAB ID, Service ID,
/// NID, or NID-Old).
///
/// An employee with three CourseInfo rows appears three times, each row
/// carrying the SAME employee enrichment plus the course-specific columns.
/// The composite <see cref="RowKey"/> ("{EmployeeID}-{CourseId}") uniquely
/// identifies a row across pages.
/// </summary>
[Table("vw_DynamicReportEmployeeCourse")]
public class DynamicReportEmployeeCourseView
{
    [Key]
    public string RowKey { get; set; }

    // ── Course-specific ─────────────────────────────────────────────────
    public int CourseId { get; set; }
    public int EmployeeID { get; set; }

    public int? CourseTypeId { get; set; }
    public string CourseType { get; set; }
    public string CourseTypeBN { get; set; }

    public int? CourseNameId { get; set; }
    public string CourseName { get; set; }
    public string CourseNameBN { get; set; }

    public string CourseNo { get; set; }

    public int? TrainingInstituteId { get; set; }
    public string TrainingInstitute { get; set; }
    public string TrainingInstituteBN { get; set; }

    public int? CountryId { get; set; }
    public string Country { get; set; }
    public string CountryBN { get; set; }

    public string CourseAddress { get; set; }
    public DateOnly? CourseDateFrom { get; set; }
    public DateOnly? CourseDateTo { get; set; }
    public string CourseResult { get; set; }
    public string CourseAuth { get; set; }
    public string CourseRemarks { get; set; }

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
