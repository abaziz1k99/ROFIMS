#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Member of an office order generated without a note sheet. Same shape as
/// NoteSheetReferenceEmployee — InformationJson holds { columns, values } for the members table.
/// Orders generated from a note sheet keep using NoteSheetReferenceEmployee instead.
/// </summary>
[Table("GeneralNotesheetOfficeOrderMember")]
public class GeneralNotesheetOfficeOrderMember
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int OfficeOrderId { get; set; }

    public int EmployeeId { get; set; }

    /// <summary>Permanent Posting (MO Change) record id — the posted-out record's primary key.</summary>
    public int? PostedOutId { get; set; }

    public string InformationJson { get; set; }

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
