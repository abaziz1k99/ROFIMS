#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_CourseInfoByEmployee.
/// Query by EmployeeID to get all course records for an employee.
/// </summary>
[Table("vw_CourseInfoByEmployee")]
public class CourseInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public int? CourseTypeId { get; set; }
    public string CourseType { get; set; }
    public string CourseTypeBN { get; set; }
    public int? CourseNameId { get; set; }
    public string CourseName { get; set; }
    public string CourseNameBN { get; set; }
    public int? TrainingInstituteId { get; set; }
    public string TrainingInstituteName { get; set; }
    public string TrainingInstituteNameBN { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public string Result { get; set; }
    public string Auth { get; set; }
    public string Remarks { get; set; }
}
