#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_AddressInfoByEmployee.
/// Query by EmployeeID to get all address records for an employee.
/// </summary>
[Table("vw_AddressInfoByEmployee")]
public class AddressInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public string LocationType { get; set; }
    public string LocationCode { get; set; }
    public string PostCode { get; set; }
    public string AddressAreaEN { get; set; }
    public string AddressAreaBN { get; set; }
    public int? DivisionTypeId { get; set; }
    public string Division { get; set; }
    public string DivisionBN { get; set; }
    public int? DistrictTypeId { get; set; }
    public string District { get; set; }
    public string DistrictBN { get; set; }
    public int? ThanTypeId { get; set; }
    public string Thana { get; set; }
    public string ThanaBN { get; set; }
    public int? PostOfficeTypeId { get; set; }
    public string PostOffice { get; set; }
    public string PostOfficeBN { get; set; }
    public string HouseRoad { get; set; }
    public bool Active { get; set; }
}
