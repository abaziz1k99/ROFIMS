#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Master list of note-sheet subjects, maintained per note-sheet type
/// (General / NewPosting / InterPosting). The identity <see cref="Id"/> doubles
/// as the per-type serial — rows are ordered by Id within a type.
/// Ex-BD Leave keeps its own source (CommonCode CodeType = 'SubjectType').
/// </summary>
[Table("NoteSheetSubject")]
public class NoteSheetSubject
{
    [Key]
    public int Id { get; set; }

    /// <summary>One of NoteSheetType.General / NewPosting / InterPosting.</summary>
    [Required]
    [StringLength(30)]
    public string NoteSheetType { get; set; }

    [Required]
    [StringLength(500)]
    public string SubjectEN { get; set; }

    [Required]
    [StringLength(500)]
    public string SubjectBN { get; set; }

    /// <summary>Active (true) / Inactive (false).</summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// Clearance / RTU / Promotion. Only meaningful for the General note-sheet
    /// type; always null for the other types. Null = none.
    /// </summary>
    [StringLength(30)]
    public string SubjectCategory { get; set; }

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
