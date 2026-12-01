#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class NoteSheetApproverConfig
{
    [Key]
    public int ConfigId { get; set; }

    [Required]
    [StringLength(50)]
    public string NoteSheetType { get; set; }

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

    public virtual ICollection<NoteSheetApproverConfigDetail> Details { get; set; } = new List<NoteSheetApproverConfigDetail>();
}
