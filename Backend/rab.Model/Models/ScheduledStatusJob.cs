#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Generic Hangfire-job tracking row, keyed by (<see cref="SourceType"/>, <see cref="SourceId"/>).
/// One row per deferred action (e.g. a Permanent + Mother-Unit MovementInfo, or a
/// future-dated PresentStatusInfo Regular-Posting-Out entry). When the source is
/// edited the prior Hangfire job is cancelled and this row is overwritten in place
/// with the new HangfireJobId / ScheduledForUtc. Hangfire's own job tables are
/// opaque; this is the pointer the app uses to find/cancel/replace jobs.
/// </summary>
[PrimaryKey(nameof(SourceType), nameof(SourceId))]
public partial class ScheduledStatusJob
{
    /// <summary>Discriminator — see <see cref="ScheduledStatusJobSourceType"/>.</summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string SourceType { get; set; }

    /// <summary>PK of the source row (MovementId, PresentStatusID, ...).</summary>
    [Key]
    public int SourceId { get; set; }

    /// <summary>Hangfire job id (returned by Enqueue/Schedule). Used to cancel/replace.</summary>
    [Required]
    [StringLength(50)]
    [Unicode(false)]
    public string HangfireJobId { get; set; }

    /// <summary>UTC instant the job is set to fire. Computed from a business date in Asia/Dhaka.</summary>
    public DateTimeOffset ScheduledForUtc { get; set; }

    /// <summary>Scheduled | Executed | Cancelled | Failed. See <see cref="ScheduledStatusJobStatus"/>.</summary>
    [Required]
    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}
