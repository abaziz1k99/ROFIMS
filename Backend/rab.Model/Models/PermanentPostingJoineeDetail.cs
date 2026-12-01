#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// New Joinee person details for a Permanent Posting MO change.
/// PermanentPostingMORecordId is nullable — joinee can be saved independently (no posted-out record required).
/// </summary>
[Table("PermanentPostingJoineeDetail")]
public class PermanentPostingJoineeDetail
{
    [Key]
    public int Id { get; set; }

    public int? PermanentPostingMORecordId { get; set; }

    public bool IsAddedInNewJoineeDataEntry { get; set; } = false;

    // New Joinee (no FK constraints on lookup columns as agreed)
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

    // ── Audit ──────────────────────────────────────────────────────
    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset? Lastupdate { get; set; }
}
