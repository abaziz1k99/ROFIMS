#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_MOServHistoryByEmployee.
/// Service history in mother organization per employee.
/// </summary>
[Table("vw_MOServHistoryByEmployee")]
public class MOServHistoryByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public int? OrgId { get; set; }
    public string OrganizationName { get; set; }
    public string OrganizationNameBN { get; set; }
    public int? OrgUnitId { get; set; }
    public string OrgUnitName { get; set; }
    public string OrgUnitNameBN { get; set; }
    public string LocationName { get; set; }
    public string LocationNameBN { get; set; }
    public int? DistrictId { get; set; }
    public DateOnly? ServiceFrom { get; set; }
    public DateOnly? ServiceTo { get; set; }
    public string ServiceFromPrecision { get; set; }
    public string ServiceToPrecision { get; set; }
    public string Auth { get; set; }
    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public string AppointmentBN { get; set; }
    public string Remarks { get; set; }
}
