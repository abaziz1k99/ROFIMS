#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_FamilyInfoByEmployee.
/// Family information per employee: Ser, Name, Relation, DateOfBirth, Occupation, OccupationDetails, District, MobileNo.
/// Query by EmployeeID to get all family members for an employee.
/// </summary>
[Table("vw_FamilyInfoByEmployee")]
public class FamilyInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public long Ser { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public int? RelationId { get; set; }
    public string Relation { get; set; }
    public string RelationBN { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public int? OccupationId { get; set; }
    public string Occupation { get; set; }
    public string OccupationBN { get; set; }
    public string OccupationDetails { get; set; }
    public int? DistrictId { get; set; }
    public string DistrictName { get; set; }
    public string MobileNo { get; set; }
}
