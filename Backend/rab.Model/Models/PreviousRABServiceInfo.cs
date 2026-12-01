#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

[PrimaryKey("EmployeeID", "PreviousRABServiceID")]
public partial class PreviousRABServiceInfo
{
    [Key]
    public int EmployeeID { get; set; }

    public int? SourcePostingReceiveId { get; set; }

    [Key]
    public int PreviousRABServiceID { get; set; }

    public int? RABUnitCodeId { get; set; }

    public int? RABWingCodeId { get; set; }

    public int? RABBranchCodeId { get; set; }

    public int? RABSubBranchCodeId { get; set; }

    public int? RABSectionCodeId { get; set; }

    public int? RABSubSectionCodeId { get; set; }

    public DateOnly? ServiceFrom { get; set; }

    public DateOnly? ServiceTo { get; set; }

    /// <summary>'D' = full date, 'M' = month+year only, 'Y' = year only. NULL for legacy rows — treat as 'D'.</summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ServiceFromPrecision { get; set; }

    /// <summary>'D' = full date, 'M' = month+year only, 'Y' = year only. NULL for legacy rows — treat as 'D'.</summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ServiceToPrecision { get; set; }

    /// <summary>True = currently active posting; only one per employee should be true.</summary>
    public bool IsCurrentlyActive { get; set; }

    public int? Appointment { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string PostingAuth { get; set; }

    [StringLength(2000)]
    public string Remarks { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string DocumentPath { get; set; }

    /// <summary>JSON array of { FileId, fileName } from FileInformation (supporting documents).</summary>
    public string FilesReferences { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }
}
