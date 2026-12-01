#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace rab.Models;

public partial class NoteSheetTemplate
{
    [Key]
    public int NoteSheetTemplateId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; }

    public string MainTextEn { get; set; }

    public string MainTextBn { get; set; }

    [StringLength(1000)]
    public string Remarks { get; set; }

    public bool Status { get; set; }

    public bool IsRelatedToEmployee { get; set; }

    public string SelectedEmployeeJson { get; set; }

    public string ApproverChainJson { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}
