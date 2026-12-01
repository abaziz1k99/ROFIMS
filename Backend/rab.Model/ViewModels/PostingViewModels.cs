using System;
using System.Collections.Generic;

namespace ViewModels;

/// <summary>Removal history record enriched with live employee display fields.</summary>
public class PostingMemberRemovalHistoryVm
{
    public int Id { get; set; }
    public int DraftPostingMasterId { get; set; }
    public bool IsInterPosting { get; set; }
    public string DraftPostingNo { get; set; }
    public int EmployeeId { get; set; }
    // Employee display (live lookup at query time)
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    // Original posting assignment
    public int? OriginalTransferRabUnitId { get; set; }
    public string OriginalTransferRabUnitName { get; set; }
    public string OriginalTransferWingName { get; set; }
    public string OriginalTransferBranchName { get; set; }
    public string OriginalTransferSectionName { get; set; }
    public string OriginalRemarks { get; set; }
    // Notesheet context
    public int? NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string NoteSheetStatusAtRemoval { get; set; }
    // Audit
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}

/// <summary>Lightweight removal info per employee (latest removal only).</summary>
/// <summary>
/// Last cancelled inter posting (joining cancelled) per employee — for the
/// "previous transfer order may be cancelled" note in the note-sheet remarks.
/// </summary>
public class CancelledInterPostingInfoVm
{
    public int EmployeeId { get; set; }
    /// <summary>PostingOrderMaster.Id of the cancelled order. The preview shows the
    /// "previous order cancelled" note ONLY on later orders (current order Id > this).</summary>
    public int PostingOrderMasterId { get; set; }
    public string PostingOrderNo { get; set; }
    public string PostingOrderDate { get; set; }   // dd-MM-yyyy
    public string TransferRabUnitName { get; set; }
    public string TransferRabUnitNameBN { get; set; }
    public string FromRabUnitName { get; set; }
    public string FromRabUnitNameBN { get; set; }
}

public class EmployeeRemovalInfoVm
{
    public int EmployeeId { get; set; }
    public string PostingOrderNo { get; set; }
    public string DraftPostingNo { get; set; }
    public DateTimeOffset RemovedDate { get; set; }
    public bool IsInterPosting { get; set; }
    /// <summary>Posting order date (from PostingOrderMaster).</summary>
    public string PostingOrderDate { get; set; }
    /// <summary>Destination unit the employee was supposed to transfer TO.</summary>
    public string TransferToUnitName { get; set; }
    /// <summary>Source unit the employee was serving at (current RAB unit).</summary>
    public string TransferFromUnitName { get; set; }
    /// <summary>Formatted remark with English unit names.</summary>
    public string RemovalRemark { get; set; }
    /// <summary>Formatted remark with Bangla unit names.</summary>
    public string RemovalRemarkBN { get; set; }
}

/// <summary>Member row in draft list or note-sheet.</summary>
public class PostingMemberDto
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
    public string RabUnit { get; set; }
    public string JoiningDate { get; set; }
    public string HomeDistrictName { get; set; }
    public int? TransferUnitId { get; set; }
    public string TransferUnitName { get; set; }
}

/// <summary>Draft Posting List DTO for API.</summary>
public class DraftPostingListDto
{
    public int Id { get; set; }
    public string ListNo { get; set; }
    public string ListDate { get; set; }
    public string PostingType { get; set; }
    public List<PostingMemberDto> Members { get; set; } = new();
}

/// <summary>Draft Posting Note-Sheet DTO for API.</summary>
public class DraftPostingNoteSheetDto
{
    public int Id { get; set; }
    public string NoteSheetNo { get; set; }
    public string NoteSheetDate { get; set; }
    public int? DraftPostingListId { get; set; }
    public string PostingType { get; set; }
    public string Status { get; set; }
    public List<PostingMemberDto> Members { get; set; } = new();
}

/// <summary>Posting flow status: None | PostingInProcess | NoteSheetInProcess</summary>
public class EmployeePostingFlowStatusDto
{
    public int EmployeeId { get; set; }
    public string Status { get; set; } // None, PostingInProcess, NoteSheetInProcess
}

/// <summary>Detailed posting processing status per employee (New + Inter). NULL step = not in flow or complete.</summary>
public class EmployeePostingProcessingStatusDto
{
    public int EmployeeId { get; set; }
    public string NewPostingStep { get; set; }
    public string NewPostingNoteSheetNo { get; set; }
    public string NewPostingNoteSheetStatus { get; set; }
    public bool NewPostingForceOrderGenerated { get; set; }
    public bool NewPostingForceOrderApproved { get; set; }
    public bool NewPostingOrderReceived { get; set; }
    public string InterPostingStep { get; set; }
    public string InterPostingNoteSheetNo { get; set; }
    public string InterPostingNoteSheetStatus { get; set; }
    public bool InterPostingForceOrderGenerated { get; set; }
    public bool InterPostingForceOrderApproved { get; set; }
    public bool InterPostingOrderReceived { get; set; }
}

/// <summary>Response for CreateDraftNewPostingNoteSheet.</summary>
public class CreateDraftNewPostingNoteSheetResponse
{
    public int StatusCode { get; set; }
    public string Description { get; set; }
    public DraftPostingNoteSheetDto Data { get; set; }
}

// ── Inter Posting DTOs ──────────────────────────────────────────

/// <summary>Draft Inter Posting master row for list.</summary>
public class DraftInterPostingMasterDto
{
    public int Id { get; set; }
    public string DraftInterPostingNo { get; set; }
    public string DraftInterPostingDate { get; set; }
    public string DraftInterPostingStatus { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public int DetailCount { get; set; }
    public bool HasNoteSheet { get; set; }
    /// <summary>Comma-separated CommonCode ids (Member Type / EmployeeType).</summary>
    public string EmployeeTypeIds { get; set; }
    /// <summary>Resolved member type names (English), comma-joined.</summary>
    public string EmployeeTypeNames { get; set; }
    /// <summary>Resolved member type names (Bangla), comma-joined.</summary>
    public string EmployeeTypeNamesBN { get; set; }
}

/// <summary>Single detail row for GetDraftInterPostingById.</summary>
public class DraftInterPostingDetailDto
{
    public string InterPostingRemark { get; set; }
    public string InterPostingRemarkType { get; set; }
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    /// <summary>Member Type (EmployeeInfo.MemberType → CommonCode 'EmployeeType' id).</summary>
    public int? MemberTypeId { get; set; }
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string Remarks { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public string Name { get; set; }
    public string MotherUnit { get; set; }
    public string RabUnit { get; set; }
    public string RabJoingdate { get; set; }
}

/// <summary>Draft Inter Posting by id with details (for Edit).</summary>
public class DraftInterPostingMasterWithDetailsDto
{
    public int Id { get; set; }
    public string DraftInterPostingNo { get; set; }
    public string DraftInterPostingDate { get; set; }
    public string DraftInterPostingStatus { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string EmployeeTypeIds { get; set; }
    public string EmployeeTypeNames { get; set; }
    public string EmployeeTypeNamesBN { get; set; }
    public List<DraftInterPostingDetailDto> Details { get; set; } = new();
}

// ── New Posting DTOs ────────────────────────────────────────────

/// <summary>Draft New Posting master row for list (Add Draft New Posting).</summary>
public class DraftPostingMasterDto
{
    public int Id { get; set; }
    public string DraftPostingNo { get; set; }
    public string DraftPostingDate { get; set; }
    public string DraftPostingStatus { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public int DetailCount { get; set; }
    /// <summary>True if a NoteSheetInfo record already references this DraftPostingMaster.</summary>
    public bool HasNoteSheet { get; set; }
    /// <summary>Comma-separated CommonCode ids (Member Type / EmployeeType).</summary>
    public string EmployeeTypeIds { get; set; }
    /// <summary>Resolved member type names (English), comma-joined.</summary>
    public string EmployeeTypeNames { get; set; }
    /// <summary>Resolved member type names (Bangla), comma-joined.</summary>
    public string EmployeeTypeNamesBN { get; set; }
}

/// <summary>Single detail row for GetDraftNewPostingById.</summary>
public class DraftPostingDetailDto
{
    public string SendingRemark { get; set; }
    public string SendingRemarkType { get; set; }
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    /// <summary>Member Type (EmployeeInfo.MemberType → CommonCode 'EmployeeType' id).</summary>
    public int? MemberTypeId { get; set; }
    /// <summary>Transfer RAB Unit Id (FK to CommonCode).</summary>
    public int? TransferRabUnitId { get; set; }
    public string TransferRabUnitName { get; set; }
    public string Remarks { get; set; }
    // Employee display fields (populated from VwEmployeeList)
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public string Name { get; set; }
    public string MotherUnit { get; set; }
    public string RabJoingdate { get; set; }
}

/// <summary>Draft New Posting by id with details (for Edit).</summary>
public class DraftPostingMasterWithDetailsDto
{
    public int Id { get; set; }
    public string DraftPostingNo { get; set; }
    public string DraftPostingDate { get; set; }
    public string DraftPostingStatus { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string EmployeeTypeIds { get; set; }
    public string EmployeeTypeNames { get; set; }
    public string EmployeeTypeNamesBN { get; set; }
    public List<DraftPostingDetailDto> Details { get; set; } = new();
}

// ── Posting Order DTOs ────────────────────────────────────────

/// <summary>Approved NoteSheet item available for Posting Order generation.</summary>
public class ApprovedNoteSheetForPostingOrderDto
{
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public DateOnly NoteSheetDate { get; set; }
    public string Subject { get; set; }
    public string NoteSheetType { get; set; }
    /// <summary>Comma-separated CommonCode member-type ids; used to scope the dropdown by user access.</summary>
    public string EmployeeTypeIds { get; set; }
    /// <summary>1 = Bangla, else English (NoteSheetInfo.TextType).</summary>
    public int? TextType { get; set; }
    /// <summary>Final approval date — the সূত্র date for this notesheet on the order.</summary>
    public DateTimeOffset? FinalApprovalApprovedDate { get; set; }
    /// <summary>Members in the notesheet's draft.</summary>
    public int TotalMembers { get; set; }
    /// <summary>Draft members not yet on any posting order line for this notesheet.</summary>
    public int RemainingMembers { get; set; }
}

/// <summary>One member picked for a posting order, with the notesheet it comes from.</summary>
public class PostingOrderMemberInput
{
    public int NoteSheetId { get; set; }
    public int EmployeeId { get; set; }
}

/// <summary>Posting Order master row for list.</summary>
public class PostingOrderMasterDto
{
    public int Id { get; set; }
    public string PostingOrderNo { get; set; }
    public string PostingOrderDate { get; set; }
    public string PostingType { get; set; }
    /// <summary>Primary (first selected) notesheet.</summary>
    public int NoteSheetId { get; set; }
    /// <summary>Every source notesheet number, comma-separated (primary first).</summary>
    public string NoteSheetNo { get; set; }
    /// <summary>Source notesheet ids (primary first) — more than one for a merged order.</summary>
    public List<int> NoteSheetIds { get; set; } = new();
    /// <summary>Union of the source notesheets' member-type ids — used to scope the list by user access.</summary>
    public string EmployeeTypeIds { get; set; }
    public int? RefPostingOrderMasterId { get; set; }
    public string ReferenceNumber { get; set; }
    public string Subject { get; set; }
    public string TextType { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public int DetailCount { get; set; }
    // Approval fields
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
}

/// <summary>Posting Order detail row (employee).</summary>
public class PostingOrderDetailDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    /// <summary>Source notesheet of this member.</summary>
    public int? NoteSheetId { get; set; }
    public string Remarks { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public string Name { get; set; }
    public string MotherUnit { get; set; }
    public string RabUnit { get; set; }
    public string RabJoingdate { get; set; }
}

// ── Permanent Posting MO Record DTOs ──────────────────────────

/// <summary>PermanentPostingMORecord with ServiceId joined from EmployeeInfo.</summary>
public class PermanentPostingMORecordDto
{
    public int Id { get; set; }
    public string RecordNo { get; set; }
    public int? PostedOutEmployeeId { get; set; }
    public int? PostingUnitId { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public DateOnly? PossibleReleaseDate { get; set; }
    public bool? IsReliever { get; set; }
    public string RelieverNotGivenReason { get; set; }
    public bool? IsTransferWithoutReliever { get; set; }
    public int? RelieverEmployeeId { get; set; }
    public bool? NoteSheetClearance { get; set; }
    public DateOnly? NSClearanceDate { get; set; }
    public bool? ClearanceGiven { get; set; }
    public DateOnly? ClearanceGivenDate { get; set; }
    public string OrderFormat { get; set; }
    public string PostingOrderFilesReferences { get; set; }
    public string Status { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset? Lastupdate { get; set; }
    /// <summary>ServiceId from EmployeeInfo (joined on PostedOutEmployeeId). Null if no employee linked.</summary>
    public string ServiceId { get; set; }

    // Display fields from vw_PermanentPostingMORecordList (EN)
    public string PostedOutName { get; set; }
    public string PostedOutRabId { get; set; }
    public string PostedOutPrefix { get; set; }
    public string PostedOutRank { get; set; }
    public string PostedOutCorps { get; set; }
    public string PostedOutTrade { get; set; }
    public string PostingUnitName { get; set; }
    public int? PostedOutRabUnitId { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }
    public string RelieverServiceId { get; set; }
    public string RelieverPrefix { get; set; }

    // Display fields (BN)
    public string PostedOutNameBN { get; set; }
    public string PostedOutPrefixBN { get; set; }
    public string PostedOutRankBN { get; set; }
    public string PostedOutCorpsBN { get; set; }
    public string PostedOutTradeBN { get; set; }
    public string PostingUnitNameBN { get; set; }
    public string RelieverPrefixBN { get; set; }
}

/// <summary>Combined Posted Out + Reliever report row from vw_PermanentPostingCombinedReport.</summary>
public class PermanentPostingCombinedReportDto
{
    public int Id { get; set; }
    public string PostingOrderNo { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public DateOnly? PossibleReleaseDate { get; set; }
    public bool? IsReliever { get; set; }
    // Posted Out (EN)
    public string PostedOutName { get; set; }
    public string PostedOutServiceId { get; set; }
    public string PostedOutPrefix { get; set; }
    // Posted Out (BN)
    public string PostedOutNameBN { get; set; }
    public string PostedOutPrefixBN { get; set; }
    public int? PostedOutRabUnitId { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }
    // Joinee Detail
    public int? JoineeDetailId { get; set; }
    public bool? IsAddedInNewJoineeDataEntry { get; set; }
    public string RelieverServiceId { get; set; }
    public string RelieverNameBangla { get; set; }
    public string RelieverPrefix { get; set; }
    public string RelieverPrefixBN { get; set; }
    // Mother Org
    public string MotherOrgName { get; set; }
    public string MotherOrgNameBN { get; set; }
    public string MotherOrgUnitName { get; set; }
    public string MotherOrgUnitNameBN { get; set; }
    // Member Type
    public string MemberTypeName { get; set; }
    public string MemberTypeNameBN { get; set; }
    // Rank
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    // Corps
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }
    // Trade
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
}

/// <summary>
/// Row of the "Posted Out Members Served" report — a presently-serving member
/// who has a posted-out record (latest PermanentPostingMORecord) not yet final.
/// </summary>
public class PostedOutServedReportDto
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string Prefix { get; set; }
    public string PrefixBN { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public DateOnly? ServedFromDate { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string PostedUnit { get; set; }
    public string PostedUnitBN { get; set; }
    public string ContactNumber { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public bool? IsFinalPostedOut { get; set; }
    public string Rmks { get; set; }
}

// ── Permanent Posting Joinee Detail List DTOs ────────────────

/// <summary>PermanentPostingJoineeDetail with resolved lookup names from vw_PermanentPostingJoineeDetailList.</summary>
public class PermanentPostingJoineeDetailListDto
{
    public int Id { get; set; }
    public int? PermanentPostingMORecordId { get; set; }
    public bool IsAddedInNewJoineeDataEntry { get; set; }
    public int? EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string PreviousRabId { get; set; }
    public string NameBangla { get; set; }
    public string JoiningOrderNo { get; set; }
    public DateOnly? JoiningOrderDate { get; set; }
    public DateOnly? PossibleJoiningDate { get; set; }
    public string JoiningOrderFilesReferences { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset? Lastupdate { get; set; }
    public string LinkStatus { get; set; }
    public string ParentRecordNo { get; set; }
    // Posted Out Employee
    public int? PostedOutEmployeeId { get; set; }
    public string PostedOutServiceId { get; set; }
    public string PostedOutNameBN { get; set; }
    public string PostedOutNameEN { get; set; }
    public string PostedOutRank { get; set; }
    public string PostedOutRankBN { get; set; }
    public string PostedOutRabUnit { get; set; }
    public string PostedOutRabUnitBN { get; set; }
    // Mother Org
    public string MotherOrgName { get; set; }
    public string MotherOrgNameBN { get; set; }
    // Mother Org Unit
    public string MotherOrgUnitName { get; set; }
    public string MotherOrgUnitNameBN { get; set; }
    // Member Type
    public string MemberTypeName { get; set; }
    public string MemberTypeNameBN { get; set; }
    // Prefix
    public string PrefixName { get; set; }
    public string PrefixNameBN { get; set; }
    // Rank
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    // Corps
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }
    // Trade
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
}

/// <summary>Posting Order by id with details.</summary>
public class PostingOrderMasterWithDetailsDto
{
    public int Id { get; set; }
    public string PostingOrderNo { get; set; }
    public string PostingOrderDate { get; set; }
    public string PostingType { get; set; }
    public int NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public int? RefPostingOrderMasterId { get; set; }
    public string ReferenceNumber { get; set; }
    public string Subject { get; set; }
    public string MainText { get; set; }
    public string SubText { get; set; }
    public string TextType { get; set; }
    public string FilesReferences { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string FooterText { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    // Approval fields
    public int? ApprovalEmployeeId { get; set; }
    public string ApprovalEmployeeName { get; set; }
    public string ApprovalStatus { get; set; }
    public string ApprovalNote { get; set; }
    public string CancelReason { get; set; }
    public DateTimeOffset? ApprovalDate { get; set; }
    /// <summary>Source notesheet ids (primary first) — more than one for a merged order.</summary>
    public List<int> NoteSheetIds { get; set; } = new();
    public List<PostingOrderDetailDto> Details { get; set; } = new();
}
