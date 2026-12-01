#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Saved print/Word style: either the default for a note-sheet type (NoteSheetId null, one
/// row per NoteSheetType) or the style of one note sheet (one row per NoteSheetId), which
/// overrides its type default. The preview screen, the JsReport PDF and the Word export all
/// read the same row, so every user prints the document identically.
/// </summary>
public partial class NoteSheetStyleConfig
{
    [Key]
    public int ConfigId { get; set; }

    [Required]
    [StringLength(50)]
    public string NoteSheetType { get; set; }

    /// <summary>Null = the type default. A value = the style saved for that one note sheet.</summary>
    public int? NoteSheetId { get; set; }

    /// <summary>Points added to every base font size (e.g. -0.5 shrinks 10pt body text to 9.5pt).</summary>
    [Column(TypeName = "decimal(4, 2)")]
    public decimal FontDelta { get; set; }

    [Required]
    [StringLength(20)]
    public string DefaultPageSize { get; set; }

    /// <summary>Fixed part of the blank space below each approver block except the last.</summary>
    public int ApproverGapPx { get; set; }

    /// <summary>Font-relative part of that same gap, so it grows with the font size.</summary>
    [Column(TypeName = "decimal(5, 2)")]
    public decimal ApproverGapEm { get; set; }

    [Column(TypeName = "decimal(4, 2)")]
    public decimal SigDateGapEm { get; set; }

    public int InitiatorTopMarginPx { get; set; }

    public int ApproverMinHeightPx { get; set; }

    public bool Status { get; set; } = true;

    // Audit fields are not [Required]: the client never sends them —
    // SaveUpdateNoteSheetStyleConfigHandler sets them from the caller's identity.
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}
