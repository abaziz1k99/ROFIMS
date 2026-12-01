#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>Approval stages for a <see cref="DraftCourseList"/>.</summary>
public static class DraftCourseStatus
{
    public const string Draft = "Draft";
    public const string PendingFinalApproval = "PendingFinalApproval";
}

/// <summary>
/// Draft Course List. Employees to be sent to a specific course.
/// </summary>
[Table("DraftCourseList")]
public class DraftCourseList
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string ListNo { get; set; }

    public DateOnly ListDate { get; set; }

    public int? CourseNameId { get; set; }

    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }

    /// <summary>
    /// Approval stage of the list: "Draft" (initial) or "PendingFinalApproval"
    /// (passed first approval, awaiting final approval that completes it to RFTS).
    /// On completion the list row is deleted, so there is no "Completed" value.
    /// </summary>
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = DraftCourseStatus.Draft;

    [Required]
    [StringLength(100)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }
}
