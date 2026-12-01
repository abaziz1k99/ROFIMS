#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: PostingReceive rows with ReceiveStatus = 'Pending'
/// joined with posting order, notesheet and basic employee info.
/// Feeds the "Pending List for Joining — New Posting" page.
/// </summary>
[Table("vw_PendingPostingJoining")]
public class VwPendingPostingJoining
{
    public int PostingReceiveId { get; set; }
    public int EmployeeId { get; set; }

    public int PostingOrderMasterId { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly PostingOrderDate { get; set; }
    public string PostingType { get; set; }
    public string ApprovalStatus { get; set; }

    public int? NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }

    public int? TransferRabUnitId { get; set; }
    public string TransferToHierarchy { get; set; }
    public string TransferRabUnitName { get; set; }
    public string FromRabUnitName { get; set; }

    // Not view columns anymore — the heavy vw_DynamicReportEmployeeBase join was
    // removed from vw_PendingPostingJoining for performance. Populated in-memory
    // by GetPendingInterPostingReportHandler (report only); null elsewhere.
    /// <summary>Present placement full hierarchy (Battalion › Wing › Branch › …) — current working location.</summary>
    [NotMapped]
    public string FromHierarchy { get; set; }
    [NotMapped]
    public string FromHierarchyBN { get; set; }

    public string ServiceId { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }
    public string RabID { get; set; }
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public int? RankId { get; set; }
    public int? CorpsId { get; set; }
    public int? TradeId { get; set; }
    public int? MotherOrganizationId { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public string MemberTypeBN { get; set; }
    public string RabRank { get; set; }
    public string RabRankBN { get; set; }
    public int? FromRabUnitId { get; set; }
    public string MotherOrganization { get; set; }
    public string MotherUnitName { get; set; }

    // Movement order generated for this member from this posting order (null until
    // one exists). Drives the transfer-unit replica page's actions/selection.
    public int? MovementId { get; set; }
    public int? MoveOrderType { get; set; }

    // True while the member has an active "Absent" present-status. Receiving the
    // member deactivates it and inserts an active OnDuty status.
    public bool HasActiveAbsent { get; set; }

    // Per-member joining state + cancel audit ("Pending" | "Received" | "Cancel"; nullable).
    public string JoinStatus { get; set; }
    public string CancelReason { get; set; }
    public string CancelledBy { get; set; }
    public DateTimeOffset? CancelledDate { get; set; }

    // Not a view column — populated in-memory by the Pending Inter-Posting
    // REPORT handler from AdditionalRemarksInfo (the employee's Additional
    // Remarks, bullet-joined). Left null by the operational pending-list endpoint.
    [NotMapped]
    public string AdditionalRemarks { get; set; }
}
