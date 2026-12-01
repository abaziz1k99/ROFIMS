#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_GeneralNotesheetOfficeOrderDetails.
/// Joins GeneralNotesheetOfficeOrder with NoteSheetInfo (paragraph data)
/// and vw_EmployeePersonalServiceOverview (approval person details).
/// </summary>
[Table("vw_GeneralNotesheetOfficeOrderDetails")]
public class GeneralNotesheetOfficeOrderDetailsView
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public DateOnly LetterDate { get; set; }
    public int? NoteSheetId { get; set; }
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
    // Own note-sheet style inputs (office order without a note sheet)
    public int? NoteSheetSubjectId { get; set; }
    public string EmployeeTypeIds { get; set; }
    public bool ShowMembersTable { get; set; }
    public string OrderFormat { get; set; }
    public int? UnitId { get; set; }
    public int? WingBattalionId { get; set; }
    public int? BranchId { get; set; }
    public int? SubBranchId { get; set; }
    public int? SectionId { get; set; }
    public int? SubSectionId { get; set; }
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
    // Approval person details
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalEmployeeNameBN { get; set; }
    public string ApprovalEmployeeRank { get; set; }
    public string ApprovalEmployeeRankBN { get; set; }
    public string ApprovalEmployeeAppointment { get; set; }
    public string ApprovalEmployeeAppointmentBN { get; set; }
    public string ApprovalEmployeeRabUnit { get; set; }
    public string ApprovalEmployeeRabUnitBN { get; set; }
}
