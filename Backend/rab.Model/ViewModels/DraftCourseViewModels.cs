using System.Collections.Generic;

namespace ViewModels;

/// <summary>Member row in draft course list.</summary>
public class DraftCourseMemberDto
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
}

/// <summary>Draft Course List DTO for API.</summary>
public class DraftCourseListDto
{
    public int Id { get; set; }
    public string ListNo { get; set; }
    public string ListDate { get; set; }
    public int? CourseNameId { get; set; }
    public string CourseName { get; set; }
    public string DateFrom { get; set; }
    public string DateTo { get; set; }
    public List<DraftCourseMemberDto> Members { get; set; } = new();
    public string CreatedBy { get; set; }
    public string CreatedDate { get; set; }
}

/// <summary>RftsTraining record DTO for RFTS Completed tab.</summary>
public class RftsTrainingDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string FullNameEN { get; set; }
    public string RabId { get; set; }
    public string ServiceId { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
    public string CourseTypeName { get; set; }
    public string CourseNameDisplay { get; set; }
    public string CourseNo { get; set; }
    public string DateFrom { get; set; }
    public string DateTo { get; set; }
    public string Result { get; set; }
    public string Auth { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public string CreatedDate { get; set; }
}

/// <summary>
/// Lightweight RFTS course-group header for /emp-rfts-completed. One row per CourseNo,
/// with the member count only — members are fetched lazily when a course is clicked.
/// </summary>
public class RftsCourseSummaryDto
{
    public string CourseNo { get; set; }
    public string CourseTypeName { get; set; }
    public string CourseNameDisplay { get; set; }
    public string DateFrom { get; set; }
    public string DateTo { get; set; }
    public int MemberCount { get; set; }
}
