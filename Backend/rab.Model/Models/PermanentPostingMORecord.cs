#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Permanent Posting (Mother Organization) change — main record.
/// Holds the posted-out person details and transaction header.
/// New Joinee details are stored in PermanentPostingJoineeDetail.
/// </summary>
[Table("PermanentPostingMORecord")]
public class PermanentPostingMORecord
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string RecordNo { get; set; }

    // ── Posted Out Person (nullable — New Joinee can be saved independently) ──
    public int? PostedOutEmployeeId { get; set; }

    public int? PostingUnitId { get; set; }

    [StringLength(100)]
    public string PostingOrderNo { get; set; }

    public DateOnly? PostingOrderDate { get; set; }

    public DateOnly? PossibleReleaseDate { get; set; }

    public bool? IsReliever { get; set; }

    [StringLength(500)]
    public string RelieverNotGivenReason { get; set; }

    /// <summary>
    /// The one standard "no reliever" reason — বিমোচক ব্যতীত বদলি (transfer without a
    /// reliever) — as a flag. RelieverNotGivenReason still holds the wording; reports
    /// filter on this instead of string-matching the text.
    /// </summary>
    public bool? IsTransferWithoutReliever { get; set; }

    public int? RelieverEmployeeId { get; set; }

    // Officer only
    public bool? NoteSheetClearance { get; set; }
    public DateOnly? NSClearanceDate { get; set; }
    public bool? ClearanceGiven { get; set; }
    public DateOnly? ClearanceGivenDate { get; set; }

    /// <summary>Office-order format stamped on approval: 'Formal' | 'Clearance' | NULL.</summary>
    [StringLength(20)]
    public string OrderFormat { get; set; }

    public string PostingOrderFilesReferences { get; set; }

    public bool IsFinalPostedOut { get; set; } = false;

    // ── Status & Audit ─────────────────────────────────────────────
    [StringLength(30)]
    public string Status { get; set; } = "Draft";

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
