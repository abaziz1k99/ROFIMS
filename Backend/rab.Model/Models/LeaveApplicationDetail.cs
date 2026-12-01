#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// Per-row leave entry attached to a LeaveApplication. One application can hold multiple
/// leave-type rows (e.g. Casual + Permission + Annual) with their own date ranges.
/// </summary>
public partial class LeaveApplicationDetail
{
    [Key]
    public int LeaveApplicationDetailId { get; set; }

    public int LeaveApplicationId { get; set; }

    public int LeaveTypeId { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    /// <summary>Inclusive day count for this row (ToDate - FromDate + 1).</summary>
    public int Days { get; set; }

    /// <summary>Display order within the application (1-based).</summary>
    public int SequenceNo { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(LeaveApplicationId))]
    public virtual LeaveApplication LeaveApplication { get; set; }
}
