#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Detail row per employee in a draft posting (DraftPostingMaster).
/// </summary>
[Table("DraftPostingDetail")]
public class DraftPostingDetail
{
    [Key]
    public int Id { get; set; }

    public int DraftPostingMasterId { get; set; }
    [ForeignKey(nameof(DraftPostingMasterId))]
    public virtual DraftPostingMaster DraftPostingMaster { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(500)]
    public string SendingRemark { get; set; }

    [StringLength(30)]
    public string SendingRemarkType { get; set; }

    public DateTimeOffset? SendingRemarkCapturedAt { get; set; }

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
