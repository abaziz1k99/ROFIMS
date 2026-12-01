#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_ExBdLeaveClearanceDetails")]
public class ExBdLeaveClearanceDetailsView
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public DateOnly LetterDate { get; set; }
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string Subject { get; set; }
    public string AddressTo { get; set; }
    public string ReferenceNo { get; set; }
    public string Body { get; set; }
    public string Onulipi { get; set; }
    public string Attachments { get; set; }
    public string TextType { get; set; }
    public string FilesReferences { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset? Lastupdate { get; set; }
    public bool IsDeleted { get; set; }
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalEmployeeRank { get; set; }
    public string ApprovalEmployeeAppointment { get; set; }
    public string ApprovalEmployeeRabUnit { get; set; }
}
