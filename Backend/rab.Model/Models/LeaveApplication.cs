#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Leave application (system generated leave). Workflow: Draft → PendingApproval → Approved | Declined.
/// User can apply for self or for others. Supports multiple leave-type rows, recommender chain,
/// and file attachments (see LeaveApplicationDetail / LeaveApplicationRecommender / LeaveApplicationAttachment).
/// </summary>
public partial class LeaveApplication
{
    [Key]
    public int LeaveApplicationId { get; set; }

    /// <summary>Employee for whom leave is applied (applicant).</summary>
    public int ApplicantEmployeeId { get; set; }

    /// <summary>Employee who submitted the application (can be same as applicant for "for myself").</summary>
    public int AppliedByEmployeeId { get; set; }

    /// <summary>'automatic' (workflow with approver chain) or 'manual' (direct approve/decline by submitter).</summary>
    [Required]
    [StringLength(20)]
    public string ProcessType { get; set; }

    /// <summary>Summary leave type — populated from the first detail row for backward compatibility with list/filter views.</summary>
    public int? LeaveTypeId { get; set; }

    /// <summary>Summary earliest from-date across detail rows (for backward compatibility / filtering).</summary>
    public DateOnly? FromDate { get; set; }

    /// <summary>Summary latest to-date across detail rows (for backward compatibility / filtering).</summary>
    public DateOnly? ToDate { get; set; }

    /// <summary>Reliever's employee ID (optional).</summary>
    public int? RelieverEmployeeId { get; set; }

    [StringLength(500)]
    public string AddressDuringLeave { get; set; }

    [StringLength(450)]
    public string Remarks { get; set; }

    public int? FinalApproverId { get; set; }

    /// <summary>1=Draft, 2=PendingApproval, 3=Approved, 4=Declined.</summary>
    public int LeaveApplicationStatusId { get; set; }

    public int? ApprovedByEmployeeId { get; set; }

    public DateOnly? ApprovedDate { get; set; }

    public int? DeclinedByEmployeeId { get; set; }

    public DateOnly? DeclinedDate { get; set; }

    [StringLength(450)]
    public string Remark { get; set; }

    /// <summary>Auto-generated on insert from LeaveCardNumberConfig. Printed on the leave card as ছুটির সনদপত্র নং-.</summary>
    [StringLength(100)]
    public string LeaveCertificateNo { get; set; }

    /// <summary>
    /// Frozen-at-submit JSON snapshot of the volatile profile ids (rank, RABUnit, corps, appointment,
    /// decoration, profQual) for applicant + appliedBy + reliever. Applicant and appliedBy entries are
    /// never refreshed after insert. Reliever entry is rebuilt only when reassigned during Draft.
    /// Shape: { applicant: {rankId,...}, appliedBy: {...}, reliever: {...} | null }
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string ActorsSnapshotJson { get; set; }

    /// <summary>
    /// Frozen JSON snapshot array — one entry per LeaveApplicationRecommender row, keyed by
    /// LeaveApplicationRecommenderId. Each entry's volatile ids are re-stamped when that recommender
    /// approves/declines, so the snapshot reflects what they were at the moment of action.
    /// Shape: [ { leaveApplicationRecommenderId, sequenceNo, rankId,...}, ... ]
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string RecommendersSnapshotJson { get; set; }

    /// <summary>
    /// Frozen JSON snapshot of the final approver's volatile ids. Re-stamped when the approver acts
    /// (so the leave card signature footer reflects the rank/appointment they held when signing).
    /// Shape: { rankId, rabUnitId, corpsId, appointmentId, decorationId, profQualId }
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string FinalApproverSnapshotJson { get; set; }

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

    public virtual ICollection<LeaveApplicationDetail> LeaveDetails { get; set; } = new List<LeaveApplicationDetail>();

    public virtual ICollection<LeaveApplicationRecommender> Recommenders { get; set; } = new List<LeaveApplicationRecommender>();

    public virtual ICollection<LeaveApplicationAttachment> Attachments { get; set; } = new List<LeaveApplicationAttachment>();

    public virtual ICollection<LeaveApplicationReturnHistory> ReturnHistory { get; set; } = new List<LeaveApplicationReturnHistory>();
}
