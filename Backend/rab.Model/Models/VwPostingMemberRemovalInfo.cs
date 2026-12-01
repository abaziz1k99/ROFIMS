#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// View model for vw_PostingMemberRemovalInfo — latest approved-posting-order
/// removal per employee with resolved from/to unit names and posting order date.
/// </summary>
[Table("vw_PostingMemberRemovalInfo")]
public class VwPostingMemberRemovalInfo
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int DraftPostingMasterId { get; set; }
    public bool IsInterPosting { get; set; }
    public string DraftPostingNo { get; set; }
    public int? PostingOrderMasterId { get; set; }
    public string PostingOrderNo { get; set; }
    public string PostingOrderApprovalStatusAtRemoval { get; set; }
    public int? OriginalTransferRabUnitId { get; set; }
    public DateTimeOffset RemovedDate { get; set; }
    public string TransferToUnitName { get; set; }
    public string TransferToUnitNameBN { get; set; }
    public string TransferFromUnitName { get; set; }
    public string TransferFromUnitNameBN { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    /// <summary>Formatted remark with English unit names.</summary>
    public string RemovalRemark { get; set; }
    /// <summary>Formatted remark with Bangla unit names.</summary>
    public string RemovalRemarkBN { get; set; }
}
