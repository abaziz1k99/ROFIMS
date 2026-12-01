#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ForeignVisitInfoByEmployee.
/// Foreign visit (official) history per employee: Ser, Name of Country, Duration (From, To), Reason for Visiting, Related Documents.
/// Query by EmployeeID to get all foreign visit records for an employee.
/// </summary>
[Table("vw_ForeignVisitInfoByEmployee")]
public class ForeignVisitInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public int? CountryId { get; set; }
    public string NameOfCountry { get; set; }
    public string NameOfCountryBN { get; set; }
    public DateTimeOffset? DurationFrom { get; set; }
    public DateTimeOffset? DurationTo { get; set; }
    public int? ReasonForVisitingId { get; set; }
    public string ReasonForVisiting { get; set; }
    public string ReasonForVisitingBN { get; set; }
    public string RelatedDocuments { get; set; }
    public int? VisitId { get; set; }
    public string VisitType { get; set; }
    public string VisitTypeBN { get; set; }
}
