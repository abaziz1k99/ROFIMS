#nullable disable
using System;

namespace ViewModels;

/// <summary>
/// One row per note-sheet involvement for an employee, across all four note-sheet
/// types, with the downstream document (Posting Order / Office Order) status.
/// Maps the result set of dbo.usp_GetEmployeeNoteSheetProcessingList.
/// </summary>
public class EmployeeNoteSheetProcessingDto
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }

    public string DocumentCategory { get; set; }          // Posting | OfficeOrder
    public string NoteSheetType { get; set; }             // NewPosting | InterPosting | General | ExBDLeave
    public int? NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public DateOnly? NoteSheetDate { get; set; }
    public string Subject { get; set; }
    public string NoteSheetCurrentStatus { get; set; }
    public string NoteSheetFinalApprovalStatus { get; set; }
    public DateTimeOffset? NoteSheetApprovedDate { get; set; }

    // Downstream document (Posting Order or Office Order)
    public string DownstreamDocType { get; set; }
    public int? DownstreamDocId { get; set; }
    public string DownstreamDocNo { get; set; }
    public DateOnly? DownstreamDocDate { get; set; }
    public string DownstreamDocStatus { get; set; }
    public string DownstreamApprovalStatus { get; set; }
    public bool DownstreamGenerated { get; set; }
    public bool DownstreamApproved { get; set; }

    // Posting member specifics
    public string MemberJoinStatus { get; set; }
    public string ReceiveStatus { get; set; }
    public bool IsRemovedFromMember { get; set; }

    public string ProcessingStatus { get; set; }
}
