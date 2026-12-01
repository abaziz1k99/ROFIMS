using System;

namespace ViewModels;

public class ExBdLeaveOfficeOrderDto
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
    // Approval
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

public class ExBdLeaveOfficeOrderWithDetailsDto
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string Subject { get; set; }
    public string AddressTo { get; set; }       // Rich text HTML
    public string ReferenceNo { get; set; }     // JSON string
    public string Body { get; set; }            // Rich text HTML
    public string Onulipi { get; set; }         // JSON string
    public string Attachments { get; set; }     // JSON string — সংযুক্ত list
    public string TextType { get; set; }
    public string FilesReferences { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    // Approval
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    // NoteSheet content (from view)
    public string NsMainText { get; set; }
    public string NsNote { get; set; }
    public string NsParagraphText { get; set; }
    // Application info (from ExBdLeaveApplication via NoteSheet)
    public string AppEmployeeName { get; set; }
    public string AppEmployeeNameBN { get; set; }
    public string AppEmployeeRabId { get; set; }
    public string AppEmployeeServiceId { get; set; }
    public string AppEmployeeRank { get; set; }
    public string AppEmployeeRankBN { get; set; }
    public string AppVisitTypeName { get; set; }
    public string AppVisitTypeNameBN { get; set; }
    public string AppFromDate { get; set; }
    public string AppToDate { get; set; }
    public int? AppTotalDays { get; set; }
    public string AppCountriesDisplay { get; set; }
    public string AppCountriesDisplayBN { get; set; }
    public string AppFamilyMembersDisplay { get; set; }
    public string AppEmployeeRabUnit { get; set; }
    public string AppEmployeeRabUnitBN { get; set; }
    // Approval person details (from view)
    public string ApprovalEmployeeNameBN { get; set; }
    public string ApprovalEmployeeRank { get; set; }
    public string ApprovalEmployeeRankBN { get; set; }
    public string ApprovalEmployeeAppointment { get; set; }
    public string ApprovalEmployeeAppointmentBN { get; set; }
    public string ApprovalEmployeeRabUnit { get; set; }
    public string ApprovalEmployeeRabUnitBN { get; set; }
    public string ApprovalEmployeeEmail { get; set; }
}
