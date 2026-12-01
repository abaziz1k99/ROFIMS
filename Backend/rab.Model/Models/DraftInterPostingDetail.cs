#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Detail row per employee in a draft inter posting (DraftInterPostingMaster).
/// </summary>
[Table("DraftInterPostingDetail")]
public class DraftInterPostingDetail
{
    [Key]
    public int Id { get; set; }

    public int DraftInterPostingMasterId { get; set; }
    [ForeignKey(nameof(DraftInterPostingMasterId))]
    public virtual DraftInterPostingMaster DraftInterPostingMaster { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(500)]
    public string InterPostingRemark { get; set; }

    [StringLength(30)]
    public string InterPostingRemarkType { get; set; }

    public DateTimeOffset? InterPostingRemarkCapturedAt { get; set; }

    /// <summary>Transfer RAB Unit (FK to CommonCode.CodeId).</summary>
    public int? TransferRabUnitId { get; set; }
    [ForeignKey(nameof(TransferRabUnitId))]
    public virtual CommonCode TransferRabUnit { get; set; }

    [StringLength(500)]
    public string Remarks { get; set; }

    [StringLength(30)]
    public string IsSendingNotesheetStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset? CreatedDate { get; set; }
}
