#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("ChatGroupMember")]
public class ChatGroupMember
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long MemberId { get; set; }

    public long GroupId { get; set; }

    [Required]
    [StringLength(450)]
    public string UserId { get; set; }

    /// <summary>e.g. "Admin", "Member"</summary>
    [StringLength(50)]
    public string Role { get; set; }

    public DateTimeOffset JoinedAt { get; set; }

    [StringLength(100)]
    public string InsertBy { get; set; }

    [StringLength(100)]
    public string UpdateBy { get; set; }

    public DateTimeOffset DateAdded { get; set; }

    public DateTimeOffset DateUpdate { get; set; }

    [ForeignKey(nameof(GroupId))]
    public virtual ChatGroup Group { get; set; }
}
