#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Master list of RFTS course / reference numbers. One row = one course
/// identified by its Course No (a.k.a. Reference No) and the date it carries.
///
/// This is the lookup the RFTS screens pick from, replacing the free-text
/// Course No that /emp-send-to-course asks the user to type. Unlike
/// <see cref="DraftCourseList"/> it holds no members and no date range —
/// a single date only.
/// </summary>
[Table("RftsCourseRef")]
public class RftsCourseRef
{
    [Key]
    public int Id { get; set; }

    /// <summary>Course No / Reference No — unique across all non-deleted rows.</summary>
    [Required]
    [StringLength(100)]
    public string CourseRefNo { get; set; }

    /// <summary>The single date the course / reference carries (no from-to range).</summary>
    public DateOnly CourseDate { get; set; }

    [StringLength(500)]
    public string Remarks { get; set; }

    /// <summary>Active (true) / Inactive (false) — inactive rows stay out of consumer dropdowns.</summary>
    public bool Status { get; set; } = true;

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
