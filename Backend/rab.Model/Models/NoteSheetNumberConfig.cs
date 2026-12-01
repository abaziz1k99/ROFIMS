#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class NoteSheetNumberConfig
{
    [Key]
    public int ConfigId { get; set; }

    [Required]
    [StringLength(50)]
    public string NoteSheetType { get; set; }

    [Required]
    [StringLength(500)]
    public string MemberTypeIds { get; set; }

    [Required]
    [StringLength(50)]
    public string Prefix { get; set; }

    [StringLength(100)]
    public string PrefixBN { get; set; }

    public int StartNumber { get; set; }

    public int CurrentNumber { get; set; }

    public int CurrentYear { get; set; }

    public int CurrentMonth { get; set; }

    /// <summary>When true, generated NoteSheetNo includes the year: Prefix-YYYY-Number. Otherwise: Prefix-Number.</summary>
    public bool IncludeDateInNumber { get; set; }

    public bool Status { get; set; } = true;

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset Lastupdate { get; set; }
}
