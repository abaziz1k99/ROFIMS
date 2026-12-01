#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Single global configuration row driving the auto-incrementing certificate number
/// printed on the leave card (ছুটির সনদপত্র নং-). Admin sets MinId once; every leave
/// application that gets fully approved consumes the next value (CurrentId + 1).
/// Mirrors RabIdSerial: plain integer counter, no formatting/prefix/year-reset.
/// </summary>
public partial class LeaveCardNumberConfig
{
    [Key]
    public int ConfigId { get; set; }

    /// <summary>Starting value for the certificate sequence (admin-supplied).</summary>
    public int MinId { get; set; }

    /// <summary>Latest value handed out. Null until the first leave is approved.</summary>
    public int? CurrentId { get; set; }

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
