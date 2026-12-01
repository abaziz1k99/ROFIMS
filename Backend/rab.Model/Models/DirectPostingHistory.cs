#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// History of Direct Join (Supernumerary → Serving) and Direct Transfer actions
/// performed from the Service Posting Entry screen.
/// </summary>
public partial class DirectPostingHistory
{
    [Key]
    public int DirectPostingHistoryId { get; set; }

    public int EmployeeID { get; set; }

    [StringLength(50)]
    public string RABID { get; set; }

    /// <summary>'DirectJoin' or 'DirectTransfer'.</summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ActionType { get; set; }

    /// <summary>New posting battalion / unit (CommonCode RabUnit).</summary>
    public int? RABUnitCodeId { get; set; }

    /// <summary>New posting start date.</summary>
    public DateOnly? ServiceFrom { get; set; }

    public int? Appointment { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string PerformedBy { get; set; }

    public DateTimeOffset PerformedDate { get; set; }
}
