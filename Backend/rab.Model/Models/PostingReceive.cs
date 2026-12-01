#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using rab.Model.Enums;

namespace rab.Models;

[Table("PostingReceive")]
public class PostingReceive
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Stores DraftPostingMaster.Id (NewPosting) or DraftInterPostingMaster.Id (InterPosting).
    /// No FK constraint — the column serves dual purpose.
    /// </summary>
    public int DraftPostingMasterId { get; set; }

    /// <summary>
    /// Stores DraftPostingDetail.Id (NewPosting) or DraftInterPostingDetail.Id (InterPosting).
    /// No FK constraint — the column serves dual purpose.
    /// </summary>
    public int DraftPostingDetailId { get; set; }

    public int? NoteSheetId { get; set; }

    public int EmployeeId { get; set; }

    /// <summary>Approved source remark from either a new or inter-posting draft.</summary>
    [StringLength(500)]
    public string SendingRemark { get; set; }

    [StringLength(30)]
    public string SendingRemarkType { get; set; }

    public DateTimeOffset? SendingRemarkCapturedAt { get; set; }

    public int? TransferRabUnitId { get; set; }

    public DateOnly? JoiningDate { get; set; }

    /// <summary>Per-employee service history row created or reused by this joining.</summary>
    public int? JoinedPreviousRABServiceId { get; set; }

    [Required]
    [StringLength(30)]
    [Unicode(false)]
    public string ReceiveStatus { get; set; } = PostingReceiveStatus.Pending;

    [StringLength(100)]
    [Unicode(false)]
    public string ReceivedBy { get; set; }

    public DateTimeOffset? ReceivedDate { get; set; }

    [StringLength(500)]
    public string Remarks { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset? Lastupdate { get; set; }
}
