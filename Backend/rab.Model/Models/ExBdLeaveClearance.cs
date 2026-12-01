#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("ExBdLeaveClearance")]
public class ExBdLeaveClearance
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string LetterNo { get; set; }

    public DateOnly LetterDate { get; set; }

    public int NoteSheetId { get; set; }
    [ForeignKey(nameof(NoteSheetId))]
    public virtual NoteSheetInfo NoteSheetInfo { get; set; }

    [StringLength(500)]
    public string Subject { get; set; }

    public string AddressTo { get; set; }       // Rich text HTML

    public string ReferenceNo { get; set; }     // JSON array

    public string Body { get; set; }            // Rich text HTML

    public string Onulipi { get; set; }         // JSON array (same as PostingOrder FooterText)

    public string Attachments { get; set; }     // JSON array of { text } — Attachment list, shown above Onulipi

    [StringLength(10)]
    public string TextType { get; set; }        // en | bn

    public string FilesReferences { get; set; } // JSON

    [Required]
    [StringLength(20)]
    public string Status { get; set; }          // Draft | Published | Cancelled

    public string Remarks { get; set; }

    // ── Approval ────────────────────────────────────────────
    public int? ApprovalEmployeeId { get; set; }

    [StringLength(20)]
    public string ApprovalStatus { get; set; }  // pending | approve | cancel

    public string ApprovalNote { get; set; }

    public string CancelReason { get; set; }

    public DateTimeOffset? ApprovalDate { get; set; }

    /// <summary>
    /// Frozen name/rank/appointment (JSON SignatorySnapshot) of the approval person,
    /// captured when the clearance is approved, so the signature block never drifts if
    /// the approver is later promoted/reassigned. NULL while pending → the detail view
    /// falls back to the live employee record.
    /// </summary>
    public string ApprovalSignatorySnapshot { get; set; }

    // ── Audit ───────────────────────────────────────────────
    public bool IsDeleted { get; set; }

    [Required]
    [StringLength(100)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset? Lastupdate { get; set; }
}
