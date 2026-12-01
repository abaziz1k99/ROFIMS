#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("ChatGroup")]
public class ChatGroup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long GroupId { get; set; }

    [Required]
    [StringLength(200)]
    public string GroupName { get; set; }

    [Required]
    [StringLength(450)]
    public string CreatedByUserId { get; set; }

    /// <summary>Optional FileID (FileInformation table) pointing to the group's avatar image. Settable by admins only.</summary>
    public long? GroupImageFileId { get; set; }

    [StringLength(100)]
    public string InsertBy { get; set; }

    [StringLength(100)]
    public string UpdateBy { get; set; }

    public DateTimeOffset DateAdded { get; set; }

    public DateTimeOffset DateUpdate { get; set; }
}
