#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

[Table("PostingOrderMaster")]
public class PostingOrderMaster
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string PostingOrderNo { get; set; }

    public DateOnly PostingOrderDate { get; set; }

    [Required]
    [StringLength(50)]
    public string PostingType { get; set; } // New | Inter

    public int NoteSheetId { get; set; }
    [ForeignKey(nameof(NoteSheetId))]
    public virtual NoteSheetInfo NoteSheetInfo { get; set; }

    public int? RefPostingOrderMasterId { get; set; }
    [ForeignKey(nameof(RefPostingOrderMasterId))]
    public virtual PostingOrderMaster RefPostingOrderMaster { get; set; }

    // NVARCHAR(MAX): stores a JSON array of references (সূত্র). No length cap so
    // multiple entries fit — see ALTER_PostingOrderMaster_ReferenceNumberToMax.sql.
    public string ReferenceNumber { get; set; }

    [StringLength(500)]
    public string Subject { get; set; }

    public string MainText { get; set; }

    public string SubText { get; set; }

    [StringLength(10)]
    public string TextType { get; set; } // en | bn

    public string FilesReferences { get; set; } // JSON

    [Required]
    [StringLength(20)]
    public string Status { get; set; } // Draft | Published | Cancelled

    public string Remarks { get; set; }

    public string FooterText { get; set; } // JSON array of footer paragraphs

    // ── Approval ────────────────────────────────────────────
    public int? ApprovalEmployeeId { get; set; }

    [StringLength(20)]
    public string ApprovalStatus { get; set; }   // pending | approve | cancel

    public string ApprovalNote { get; set; }

    public string CancelReason { get; set; }

    public DateTimeOffset? ApprovalDate { get; set; }

    public bool IsDeleted { get; set; }

    [Required]
    [StringLength(100)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset? Lastupdate { get; set; }
}
