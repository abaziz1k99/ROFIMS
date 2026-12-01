#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// One targeted Identity user for a <see cref="Notice"/> whose
/// <c>AudienceType = "Specific"</c>. Notices with <c>AudienceType = "All"</c>
/// have no recipient rows — "all" is resolved at read time.
/// </summary>
[Table("NoticeRecipient")]
public partial class NoticeRecipient
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public int NoticeId { get; set; }

    /// <summary>FK to AspNetUsers.Id.</summary>
    [Required]
    [StringLength(450)]
    public string UserId { get; set; }

    [ForeignKey(nameof(NoticeId))]
    public virtual Notice Notice { get; set; }
}
