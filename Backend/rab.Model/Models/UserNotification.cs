#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("UserNotification")]
public class UserNotification
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(450)]
    public string RecipientUserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Type { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [Required]
    [StringLength(500)]
    public string Message { get; set; }

    [StringLength(500)]
    public string Link { get; set; }

    [StringLength(2000)]
    public string DataJson { get; set; }

    public bool IsRead { get; set; }

    /// <summary>Soft-delete flag. When true the notification is hidden from the user.</summary>
    public bool IsDeleted { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public int? SourceId { get; set; }
}
