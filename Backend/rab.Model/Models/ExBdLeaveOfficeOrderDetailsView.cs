#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ExBdLeaveOfficeOrderDetails.
/// Joins ExBdLeaveOfficeOrder with NoteSheetInfo (paragraph data)
/// and approval person details.
/// </summary>
[Table("vw_ExBdLeaveOfficeOrderDetails")]
public class ExBdLeaveOfficeOrderDetailsView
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
    // Approval
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    // NoteSheet content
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
    public DateOnly? AppFromDate { get; set; }
    public DateOnly? AppToDate { get; set; }
    public int? AppTotalDays { get; set; }
    public string AppCountriesDisplay { get; set; }
    public string AppCountriesDisplayBN { get; set; }
    public string AppFamilyMembersDisplay { get; set; }
    public string AppEmployeeRabUnit { get; set; }
    public string AppEmployeeRabUnitBN { get; set; }
    // Approval person details
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalEmployeeNameBN { get; set; }
    public string ApprovalEmployeeRank { get; set; }
    public string ApprovalEmployeeRankBN { get; set; }
    public string ApprovalEmployeeAppointment { get; set; }
    public string ApprovalEmployeeAppointmentBN { get; set; }
    public string ApprovalEmployeeRabUnit { get; set; }
    public string ApprovalEmployeeRabUnitBN { get; set; }
    public string ApprovalEmployeeEmail { get; set; }
}
