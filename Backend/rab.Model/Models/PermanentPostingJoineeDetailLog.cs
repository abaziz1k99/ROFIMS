#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Audit/backup log for PermanentPostingJoineeDetail.
/// A snapshot is inserted before every update or delete so the previous
/// state is always recoverable.
/// </summary>
[Table("PermanentPostingJoineeDetailLog")]
public class PermanentPostingJoineeDetailLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    // ── Reference to the original record ──────────────────────────────────
    /// <summary>PermanentPostingJoineeDetail.Id that was updated or deleted.</summary>
    public int OriginalDetailId { get; set; }

    /// <summary>Update | Delete</summary>
    [Required]
    [StringLength(20)]
    public string Action { get; set; }

    // ── Snapshot of all original columns at the time of the action ────────
    public int? PermanentPostingMORecordId { get; set; }
    public bool IsAddedInNewJoineeDataEntry { get; set; }
    public int? EmployeeId { get; set; }
    public int? PrefixId { get; set; }
    public int? MotherOrgId { get; set; }
    public int? MotherOrgUnitId { get; set; }
    public int? MemberType { get; set; }
    public int? Rank { get; set; }
    public int? Corps { get; set; }
    public int? Trade { get; set; }

    [StringLength(20)]
    public string ServiceId { get; set; }

    [StringLength(20)]
    public string PreviousRabId { get; set; }

    [StringLength(255)]
    public string NameBangla { get; set; }

    [StringLength(100)]
    public string JoiningOrderNo { get; set; }
    public DateOnly? JoiningOrderDate { get; set; }
    public DateOnly? PossibleJoiningDate { get; set; }

    public string JoiningOrderFilesReferences { get; set; }

    // ── Original audit fields (from the snapshotted record) ───────────────
    [StringLength(100)]
    [Unicode(false)]
    public string OriginalCreatedBy { get; set; }
    public DateTimeOffset? OriginalCreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string OriginalLastUpdatedBy { get; set; }
    public DateTimeOffset? OriginalLastupdate { get; set; }

    // ── Who performed this action ─────────────────────────────────────────
    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string ActionBy { get; set; }

    public DateTimeOffset ActionDate { get; set; }
}
