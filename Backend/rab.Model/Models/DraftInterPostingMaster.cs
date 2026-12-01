#nullable disable
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Master record for Add Draft Inter Posting (date, list number, status).
/// </summary>
[Table("DraftInterPostingMaster")]
public class DraftInterPostingMaster
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string DraftInterPostingNo { get; set; }

    public DateOnly DraftInterPostingDate { get; set; }

    [StringLength(30)]
    public string DraftInterPostingStatus { get; set; }

    /// <summary>Comma-separated CommonCode ids (CodeType = 'EmployeeType' / Member Type) this draft list targets.</summary>
    [StringLength(200)]
    public string EmployeeTypeIds { get; set; }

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
