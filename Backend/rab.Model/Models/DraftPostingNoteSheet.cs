#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Draft New/Inter Posting Note-Sheet. Created from Draft Posting List; members removed from list.
/// </summary>
[Table("DraftPostingNoteSheet")]
public class DraftPostingNoteSheet
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string NoteSheetNo { get; set; }

    public DateOnly NoteSheetDate { get; set; }

    public int? DraftPostingListId { get; set; }
    [ForeignKey(nameof(DraftPostingListId))]
    public virtual DraftPostingList DraftPostingList { get; set; }

    [Required]
    [StringLength(10)]
    public string PostingType { get; set; } // New | Inter

    public string ReferenceNumber { get; set; }

    [StringLength(500)]
    public string Subject { get; set; }

    public string MainText { get; set; }

    [StringLength(10)]
    public string TextType { get; set; } // en | bn

    [StringLength(100)]
    public string PreparedBy { get; set; }

    public int? InitiatorId { get; set; }
    public string RecommenderIdsJson { get; set; }
    public int? FinalApproverId { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } // Draft | PendingFinalized | PendingApproval | Approved | Declined

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }
}
