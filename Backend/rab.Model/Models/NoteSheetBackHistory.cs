#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class NoteSheetBackHistory
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int NoteSheetId { get; set; }

    public int BackedByEmployeeId { get; set; }

    /// <summary>Workflow status the note sheet was at before being sent back (e.g. final_approval).</summary>
    [Required]
    [StringLength(50)]
    public string BackedFromStatus { get; set; }

    /// <summary>Workflow status the note sheet moved to after being sent back (e.g. recommender).</summary>
    [Required]
    [StringLength(50)]
    public string BackedToStatus { get; set; }

    public string BackReason { get; set; }

    public DateTimeOffset BackedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }
}
