#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// Recommender step on a LeaveApplication. Multiple recommenders may sit between the applicant
/// and the FinalApproverId, walked in SequenceNo order. Status: 1=Pending, 2=Approved, 3=Declined.
/// </summary>
public partial class LeaveApplicationRecommender
{
    [Key]
    public int LeaveApplicationRecommenderId { get; set; }

    public int LeaveApplicationId { get; set; }

    public int EmployeeId { get; set; }

    /// <summary>Order in the chain (1-based). Workflow advances from lowest to highest.</summary>
    public int SequenceNo { get; set; }

    /// <summary>1=Pending, 2=Approved, 3=Declined.</summary>
    public int Status { get; set; }

    [StringLength(450)]
    public string RemarkText { get; set; }

    public DateTimeOffset? ActionedDate { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(LeaveApplicationId))]
    public virtual LeaveApplication LeaveApplication { get; set; }
}
