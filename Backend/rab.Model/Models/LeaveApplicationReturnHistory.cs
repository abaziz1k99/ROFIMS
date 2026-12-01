#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// Audit trail of every "Return to applicant" event on a LeaveApplication. A recommender or the
/// final approver can return a Pending application back to the applicant for corrections; each
/// such action records who returned, when, and the reason. Visible only to the applicant.
/// </summary>
public partial class LeaveApplicationReturnHistory
{
    [Key]
    public int LeaveApplicationReturnHistoryId { get; set; }

    public int LeaveApplicationId { get; set; }

    public int ReturnedByEmployeeId { get; set; }

    public DateTimeOffset ReturnedDate { get; set; }

    [StringLength(1000)]
    public string Reason { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(LeaveApplicationId))]
    public virtual LeaveApplication LeaveApplication { get; set; }
}
