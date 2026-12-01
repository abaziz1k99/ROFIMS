#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Audit/backup log for PermanentPostingMORecord.
/// A snapshot is inserted before every update or delete so the previous
/// state is always recoverable. Denormalises all columns from the
/// original record at the time of the action.
/// </summary>
[Table("PermanentPostingMORecordLog")]
public class PermanentPostingMORecordLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    // ── Reference to the original record ──────────────────────────────────
    /// <summary>PermanentPostingMORecord.Id that was updated or deleted.</summary>
    public int OriginalRecordId { get; set; }

    /// <summary>Update | Delete</summary>
    [Required]
    [StringLength(20)]
    public string Action { get; set; }

    // ── Snapshot of all original columns at the time of the action ────────
    [StringLength(50)]
    public string RecordNo { get; set; }

    public int? PostedOutEmployeeId { get; set; }
    public int? PostingUnitId { get; set; }

    [StringLength(100)]
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public DateOnly? PossibleReleaseDate { get; set; }

    public bool? IsReliever { get; set; }
    [StringLength(500)]
    public string RelieverNotGivenReason { get; set; }
    public bool? IsTransferWithoutReliever { get; set; }
    public int? RelieverEmployeeId { get; set; }

    public bool? NoteSheetClearance { get; set; }
    public DateOnly? NSClearanceDate { get; set; }
    public bool? ClearanceGiven { get; set; }
    public DateOnly? ClearanceGivenDate { get; set; }

    [StringLength(20)]
    public string OrderFormat { get; set; }

    public string PostingOrderFilesReferences { get; set; }

    public bool IsFinalPostedOut { get; set; }

    [StringLength(30)]
    public string Status { get; set; }

    // ── Original audit fields (from the snapshotted record) ───────────────
    [StringLength(100)]
    [Unicode(false)]
    public string OriginalCreatedBy { get; set; }
    public DateTimeOffset? OriginalCreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string OriginalLastUpdatedBy { get; set; }
    public DateTimeOffset? OriginalLastupdate { get; set; }

    // ── Who performed this action ─────────────────────────────────────────
    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string ActionBy { get; set; }

    public DateTimeOffset ActionDate { get; set; }
}
