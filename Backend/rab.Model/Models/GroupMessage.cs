#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("GroupMessage")]
public class GroupMessage
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long MessageId { get; set; }

    public long GroupId { get; set; }

    [Required]
    [StringLength(450)]
    public string SenderUserId { get; set; }

    [StringLength(2000)]
    public string MessageContent { get; set; }

    /// <summary>JSON array of attachments, e.g. [{"FileId":42,"FileName":"plan.pdf","ContentType":"application/pdf","Size":18234}].</summary>
    public string Attachments { get; set; }

    public DateTimeOffset SentTime { get; set; }

    public bool IsSeen { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    public string InsertBy { get; set; }

    [StringLength(100)]
    public string UpdateBy { get; set; }

    public DateTimeOffset DateAdded { get; set; }

    public DateTimeOffset DateUpdate { get; set; }

    [ForeignKey(nameof(GroupId))]
    public virtual ChatGroup Group { get; set; }
}
