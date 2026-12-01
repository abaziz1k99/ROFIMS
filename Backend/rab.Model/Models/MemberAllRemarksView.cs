#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_MemberAllRemarks — one row per employee who has
/// ANY remark, keyed by EmployeeId. Consolidates present-status, posted-out,
/// inter-posting joining, leave, temporary-move-order and additional remarks
/// (each EN + BN, except the language-neutral AdditionalRemarks). Page-scoped-joined
/// into the employee-overview reports to fill the combined "allRemarks" column.
/// </summary>
[Table("vw_MemberAllRemarks")]
public class MemberAllRemarksView
{
    [Key]
    public int EmployeeId { get; set; }

    public string PresentStatusRemark { get; set; }
    public string PresentStatusRemarkBN { get; set; }

    /// <summary>
    /// "Reversion Order Received with/without Reliever" — set when the member is
    /// on the Posted Out Person List (a PermanentPostingMORecord names them as the
    /// posted-out person and they have not yet left RAB).
    /// </summary>
    public string PostedOutRemark { get; set; }
    public string PostedOutRemarkBN { get; set; }

    public string InterPostingJoiningRemark { get; set; }
    public string InterPostingJoiningRemarkBN { get; set; }

    public string LeaveRemark { get; set; }
    public string LeaveRemarkBN { get; set; }

    public string MoveOrderRemark { get; set; }
    public string MoveOrderRemarkBN { get; set; }

    /// <summary>Language-neutral free text (no separate BN column exists).</summary>
    public string AdditionalRemarks { get; set; }

    /// <summary>
    /// "Formal is given (subject, dd-mm-yyyy)" / "Clearance is given (subject, dd-mm-yyyy)" — the member is in an
    /// approved office order (generated without a note sheet) tagged with that Order Format.
    /// </summary>
    public string OfficeOrderRemark { get; set; }
    public string OfficeOrderRemarkBN { get; set; }

    /// <summary>
    /// "RTU (subject, dd-mm-yyyy)" — the member was marked RTU (EmployeeInfo.IsRTU) by an
    /// approved RTU-category office order.
    /// </summary>
    public string RTURemark { get; set; }
    public string RTURemarkBN { get; set; }
}
