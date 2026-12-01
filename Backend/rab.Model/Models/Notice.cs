#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Admin-authored notice broadcast to Identity users. Distinct from
/// <see cref="UserNotification"/> (per-event system notifications): a Notice is
/// authored content with its own audience and lifecycle.
/// <para>
/// Audience is either ALL Identity users (<c>AudienceType = "All"</c>, no
/// <see cref="NoticeRecipient"/> rows) or a specific set (<c>"Specific"</c>, one
/// recipient row per targeted user). When <see cref="ExpireDate"/> is set a
/// Hangfire job (id stored in <see cref="HangfireJobId"/>) flips
/// <see cref="IsActive"/> to false at that time; when null the notice stays
/// active until manually deactivated.
/// </para>
/// </summary>
[Table("Notice")]
public partial class Notice
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int NoticeId { get; set; }

    [Required]
    [StringLength(300)]
    public string Topic { get; set; }

    [Required]
    public string Details { get; set; }

    /// <summary>Optional auto-expiry instant. Null = no auto-expiry (manual only).</summary>
    public DateTimeOffset? ExpireDate { get; set; }

    /// <summary>"All" or "Specific" — see <see cref="NoticeAudienceType"/>.</summary>
    [Required]
    [StringLength(20)]
    [Unicode(false)]
    public string AudienceType { get; set; }

    /// <summary>Free-text tags serialized as a JSON array of strings.</summary>
    public string Tags { get; set; }

    /// <summary>Attached files as a JSON array of { FileId, fileName } (FileInformation references).</summary>
    public string FilesReferences { get; set; }

    /// <summary>Manual "done / handled" flag, independent of active state.</summary>
    public bool IsComplete { get; set; }

    /// <summary>Soft-active flag. Expiry job or a manual toggle sets this false.</summary>
    public bool IsActive { get; set; }

    /// <summary>Id of the scheduled Hangfire expiry job, for cancel/reschedule.</summary>
    [StringLength(100)]
    [Unicode(false)]
    public string HangfireJobId { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    /// <summary>Identity UserId (GUID) of the publisher. Drives "see your own notice"
    /// visibility, skip-self on publish notifications, and publisher-name display.</summary>
    [StringLength(450)]
    public string CreatedByUserId { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}

/// <summary>Values for <see cref="Notice.AudienceType"/>.</summary>
public static class NoticeAudienceType
{
    public const string All = "All";
    public const string Specific = "Specific";
}
