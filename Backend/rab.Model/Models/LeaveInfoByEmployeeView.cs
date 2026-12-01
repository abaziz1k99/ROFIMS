#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_LeaveInfoByEmployee.
/// Leave information per employee: Ser, Type of Leave, Duration (From, To).
/// Query by EmployeeID to get all leave records for an employee.
/// </summary>
[Table("vw_LeaveInfoByEmployee")]
public class LeaveInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public int TypeOfLeaveId { get; set; }
    public string TypeOfLeave { get; set; }
    public string TypeOfLeaveBN { get; set; }
    public DateTimeOffset DurationFrom { get; set; }
    public DateTimeOffset DurationTo { get; set; }
}
