#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_PostingReceiveWithEmployees")]
public class VwPostingReceiveWithEmployees
{
    public int PostingReceiveId { get; set; }
    public int DraftPostingMasterId { get; set; }
    public int DraftPostingDetailId { get; set; }
    public int? NoteSheetId { get; set; }
    public int EmployeeId { get; set; }
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public string ReceiveStatus { get; set; }
    public string ReceivedBy { get; set; }
    public DateTimeOffset? ReceivedDate { get; set; }
    public string ReceiveRemarks { get; set; }
    public string DraftPostingNo { get; set; }
    public DateOnly DraftPostingDate { get; set; }
    public string NoteSheetNo { get; set; }
    public DateOnly? NoteSheetDate { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    public int? PostingOrderMasterId { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public string ServiceId { get; set; }
    public string PrefixName { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }
    public string RabID { get; set; }
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
    public string MotherUnitName { get; set; }
    public string MotherUnitNameBN { get; set; }
    public DateOnly? JoiningDateInRAB { get; set; }
    public int? RankSortOrder { get; set; }
}
