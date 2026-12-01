#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Audit log of every member removal from a draft posting list (New or Inter).
/// Employee display fields are denormalized so history is preserved even
/// if the employee record changes later.
/// NoteSheetStatusAtRemoval is computed from NoteSheetInfo.CurrentStatus at the
/// time of removal, giving an exact workflow stage.
/// </summary>
public partial class PostingMemberRemovalHistory
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    // ── Posting context ───────────────────────────────────────────────────
    /// <summary>DraftPostingMaster.Id (New Posting) or DraftInterPostingMaster.Id (Inter Posting).</summary>
    public int DraftPostingMasterId { get; set; }

    public bool IsInterPosting { get; set; }

    /// <summary>DraftPostingMaster.DraftPostingNo or DraftInterPostingMaster.DraftInterPostingNo at time of removal.</summary>
    [StringLength(50)]
    public string DraftPostingNo { get; set; }

    // ── Employee reference ────────────────────────────────────────────────
    public int EmployeeId { get; set; }

    // ── Original posting assignment ───────────────────────────────────────
    public int? OriginalTransferRabUnitId { get; set; }

    [StringLength(200)]
    public string OriginalTransferRabUnitName { get; set; }

    [StringLength(200)]
    public string OriginalTransferWingName { get; set; }

    [StringLength(200)]
    public string OriginalTransferBranchName { get; set; }

    [StringLength(200)]
    public string OriginalTransferSectionName { get; set; }

    public string OriginalRemarks { get; set; }

    // ── Notesheet context ─────────────────────────────────────────────────
    /// <summary>NoteSheetInfo.NoteSheetId at time of removal (nullable if removed outside notesheet context).</summary>
    public int? NoteSheetId { get; set; }

    [StringLength(100)]
    public string NoteSheetNo { get; set; }

    /// <summary>
    /// Precise workflow stage at time of removal, computed from NoteSheetInfo.CurrentStatus + FinalApprovalStatus:
    /// Draft | Pending - Initiator | Pending - Recommender | Pending - Final Approval | Approved | Declined
    /// </summary>
    [StringLength(60)]
    public string NoteSheetStatusAtRemoval { get; set; }

    // ── Posting order context (populated when removed from a published posting order) ─
    /// <summary>PostingOrderMaster.Id — set when removal happens from a posting order.</summary>
    public int? PostingOrderMasterId { get; set; }

    /// <summary>PostingOrderMaster.PostingOrderNo at time of removal.</summary>
    [StringLength(100)]
    public string PostingOrderNo { get; set; }

    /// <summary>PostingOrderMaster.ApprovalStatus at time of removal (e.g. "approve", "pending").</summary>
    [StringLength(20)]
    public string PostingOrderApprovalStatusAtRemoval { get; set; }

    // ── Standard audit columns (same as DraftPostingMaster and other tables) ─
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
