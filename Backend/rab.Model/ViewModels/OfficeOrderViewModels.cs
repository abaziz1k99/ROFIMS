using System;
using System.Collections.Generic;

namespace ViewModels;

public class GeneralNotesheetOfficeOrderDto
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int? NoteSheetId { get; set; }   // NULL → office order without a note sheet
    public string NoteSheetNo { get; set; }
    /// <summary>Member-type ids (the linked note sheet's, or the order's own when it has none) — used to scope the list by user access.</summary>
    public string EmployeeTypeIds { get; set; }
    public string OrderFormat { get; set; }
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
}

public class GeneralNotesheetOfficeOrderWithDetailsDto
{
    public int Id { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int? NoteSheetId { get; set; }   // NULL → office order without a note sheet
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
    // NoteSheet content (from view)
    public string NsMainText { get; set; }
    public string NsNote { get; set; }
    public string NsParagraphText { get; set; }
    // Approval person details (from view)
    public string ApprovalEmployeeNameBN { get; set; }
    public string ApprovalEmployeeRank { get; set; }
    public string ApprovalEmployeeRankBN { get; set; }
    public string ApprovalEmployeeAppointment { get; set; }
    public string ApprovalEmployeeAppointmentBN { get; set; }
    public string ApprovalEmployeeRabUnit { get; set; }
    public string ApprovalEmployeeRabUnitBN { get; set; }
}

/// <summary>One member row sent with an office order generated without a note sheet.</summary>
public class OfficeOrderMemberInput
{
    public int EmployeeId { get; set; }
    public int? PostedOutId { get; set; }
    public string InformationJson { get; set; }   // { columns, values } — same as NoteSheetReferenceEmployee
}

/// <summary>Member row of an office order without a note sheet (NoteSheetReferenceEmployee shape).</summary>
public class OfficeOrderMemberDto
{
    public int Id { get; set; }
    public int OfficeOrderId { get; set; }
    public int EmployeeId { get; set; }
    public int? PostedOutId { get; set; }
    public string InformationJson { get; set; }
}

/// <summary>
/// One row per (office order, member) for the member-wise office order list. Members come from the
/// linked note sheet's NoteSheetReferenceEmployee rows, or the order's own member rows when it has none.
/// </summary>
public class OfficeOrderMemberRowDto
{
    // Office order
    public int OfficeOrderId { get; set; }
    public string LetterNo { get; set; }
    public string LetterDate { get; set; }
    public int? NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string OrderFormat { get; set; }
    public string Subject { get; set; }
    /// <summary>NoteSheetSubject.SubjectCategory of the order's subject; null → General.</summary>
    public string SubjectCategory { get; set; }
    public string Status { get; set; }
    public string ApprovalStatus { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    // Member
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabID { get; set; }
    public string RankName { get; set; }
    public string FullNameEN { get; set; }
    public string MemberType { get; set; }
    public string MotherOrganization { get; set; }
    public string MotherUnitName { get; set; }
}

/// <summary>Filters for the member-wise office order list (all optional; applied server-side).</summary>
public class OfficeOrderMemberRowFilter
{
    /// <summary>NoteSheetNo value matching orders generated without a note sheet.</summary>
    public const string WithoutNoteSheet = "__none__";
    /// <summary>OrderFormat / SubjectCategory value matching an empty value (shown as "General").</summary>
    public const string General = "__general__";

    public string LetterNo { get; set; }
    public string NoteSheetNo { get; set; }
    public string MotherOrganization { get; set; }
    public string OrderFormat { get; set; }
    public string SubjectCategory { get; set; }
    public string ApprovalStatus { get; set; }
    /// <summary>Free-text search across order and member columns.</summary>
    public string Search { get; set; }
}

/// <summary>One page of the member-wise office order list, plus dropdown options when requested.</summary>
public class OfficeOrderMemberRowsPage
{
    public List<OfficeOrderMemberRowDto> Items { get; set; } = new();
    public int Total { get; set; }
    public List<string> LetterNos { get; set; }
    public List<string> NoteSheetNos { get; set; }
    public List<string> MotherOrganizations { get; set; }
}

/// <summary>
/// The note-sheet style inputs an office order carries itself when it is generated without a
/// note sheet. Ignored for orders generated from a note sheet (they read these off the note sheet).
/// </summary>
public class OfficeOrderOwnFields
{
    public int? NoteSheetSubjectId { get; set; }
    public string EmployeeTypeIds { get; set; }
    public bool? ShowMembersTable { get; set; }
    public string OrderFormat { get; set; }
    public int? UnitId { get; set; }
    public int? WingBattalionId { get; set; }
    public int? BranchId { get; set; }
    public int? SubBranchId { get; set; }
    public int? SectionId { get; set; }
    public int? SubSectionId { get; set; }
    /// <summary>NULL = leave members untouched (update); empty list = remove all.</summary>
    public List<OfficeOrderMemberInput> Members { get; set; }
}

/// <summary>A member's office-order remark (from vw_MemberAllRemarks); both null when there is none.</summary>
public class MemberOfficeOrderRemarkDto
{
    public string Remark { get; set; }
    public string RemarkBN { get; set; }

    /// <summary>"RTU (subject, date)" when the member was marked RTU by an office order; else null.</summary>
    public string RtuRemark { get; set; }
    public string RtuRemarkBN { get; set; }
}
