#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EducationInfoByEmployee.
/// Educational history per employee: Duration (From/To), School/College/University, Name of Exam/Degree,
/// Subjects/Departments, Result, Grade Point, Passing Year, Remarks.
/// Query by EmployeeID to get all education records for an employee.
/// </summary>
[Table("vw_EducationInfoByEmployee")]
public class EducationInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public DateOnly? DurationFrom { get; set; }
    public DateOnly? DurationTo { get; set; }
    public int? InstituteNameId { get; set; }
    public string SchoolCollegeUniversity { get; set; }
    public string SchoolCollegeUniversityBN { get; set; }
    public int? InstituteTypeId { get; set; }
    public string InstituteType { get; set; }
    public string InstituteTypeBN { get; set; }
    public int? ExamDegreeId { get; set; }
    public string NameOfExamDegree { get; set; }
    public string NameOfExamDegreeBN { get; set; }
    public int? DepartmentId { get; set; }
    public string SubjectsDepartments { get; set; }
    public string SubjectsDepartmentsBN { get; set; }
    public int? SubjectId { get; set; }
    public string Subject { get; set; }
    public string SubjectBN { get; set; }
    public int? ResultId { get; set; }
    public string Result { get; set; }
    public string ResultBN { get; set; }
    public string GradePoint { get; set; }
    public int? PassingYear { get; set; }
    public string Remarks { get; set; }
}
