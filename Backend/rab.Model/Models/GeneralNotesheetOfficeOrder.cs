#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("GeneralNotesheetOfficeOrder")]
public class GeneralNotesheetOfficeOrder
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string LetterNo { get; set; }

    public DateOnly LetterDate { get; set; }

    /// <summary>NULL for an office order generated without a note sheet.</summary>
    public int? NoteSheetId { get; set; }
    [ForeignKey(nameof(NoteSheetId))]
    public virtual NoteSheetInfo NoteSheetInfo { get; set; }

    // ── Own note-sheet style inputs (office order without a note sheet) ──
    // Orders generated from a note sheet leave these NULL and read them off the note sheet.
    public int? NoteSheetSubjectId { get; set; }

    [StringLength(200)]
    public string EmployeeTypeIds { get; set; }  // comma-separated CommonCode ids (Member Type)

    /// <summary>Show the members table in the order. DB default (1); not EF-defaulted, so false is inserted.</summary>
    public bool ShowMembersTable { get; set; } = true;

    [StringLength(20)]
    public string OrderFormat { get; set; }      // Formal | Clearance | NULL — tracking only

    public int? UnitId { get; set; }
    public int? WingBattalionId { get; set; }
    public int? BranchId { get; set; }
    public int? SubBranchId { get; set; }
    public int? SectionId { get; set; }
    public int? SubSectionId { get; set; }

    /// <summary>Members — only for an order without a note sheet (others use NoteSheetReferenceEmployee).</summary>
    public virtual ICollection<GeneralNotesheetOfficeOrderMember> Members { get; set; } = new List<GeneralNotesheetOfficeOrderMember>();

    [StringLength(500)]
    public string Subject { get; set; }

    public string AddressTo { get; set; }       // Rich text HTML

    public string ReferenceNo { get; set; }     // JSON array

    /// <summary>
    /// The order's numbered paragraphs, as a JSON array of { text } rich-text blocks
    /// (same shape as NoteSheetInfo.MainText). Seeded from the note sheet on the generate
    /// screen, then edited there. Orders saved before the paragraph list existed hold a
    /// single plain HTML string, which the preview still renders as one block.
    /// </summary>
    public string Body { get; set; }

    public string Onulipi { get; set; }         // JSON array (same as PostingOrder FooterText)

    public string Attachments { get; set; }     // JSON array of { text } — সংযুক্ত list, shown above Onulipi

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
    /// captured when the order is approved, so the signature block never drifts if the
    /// approver is later promoted/reassigned. NULL while pending → the detail view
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
