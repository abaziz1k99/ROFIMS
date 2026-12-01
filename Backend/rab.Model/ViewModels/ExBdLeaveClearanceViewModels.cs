using System;

namespace ViewModels;

public class ExBdLeaveClearanceDto
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    /// <summary>Linked note-sheet's member-type ids — used to scope the list by user access.</summary>
    public string EmployeeTypeIds { get; set; }
    public string Subject { get; set; }
    public string TextType { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    public string ApplicantName { get; set; }
    public string ApplicantPrefix { get; set; }
    public string ApplicantServiceId { get; set; }
}

public class ExBdLeaveClearanceWithDetailsDto
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string Subject { get; set; }
    public string AddressTo { get; set; }
    public string ReferenceNo { get; set; }
    public string Body { get; set; }
    public string Onulipi { get; set; }
    public string Attachments { get; set; }     // JSON string — Attachment list
    public string TextType { get; set; }
    public string FilesReferences { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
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
