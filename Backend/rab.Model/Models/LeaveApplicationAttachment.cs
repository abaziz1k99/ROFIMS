#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// Join row linking a LeaveApplication to an uploaded FileInformation row.
/// </summary>
public partial class LeaveApplicationAttachment
{
    [Key]
    public int LeaveApplicationAttachmentId { get; set; }

    public int LeaveApplicationId { get; set; }

    public int FileId { get; set; }

    [JsonIgnore]
    [ForeignKey(nameof(LeaveApplicationId))]
    public virtual LeaveApplication LeaveApplication { get; set; }

    [ForeignKey(nameof(FileId))]
    public virtual FileInformation File { get; set; }
}
