#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_NoteSheetExBdLeavePreview.
/// Combines NoteSheetInfo + ExBdLeaveApplication + Employee data for ExBD Leave notesheet preview.
/// </summary>
[Table("vw_NoteSheetExBdLeavePreview")]
public class NoteSheetExBdLeavePreview
{
    // ── NoteSheetInfo ──────────────────────────────────────────────
    [Key]
    public int NoteSheetId { get; set; }
    public string NoteSheetType { get; set; }
    public string NoteSheetNo { get; set; }
    public DateOnly NoteSheetDate { get; set; }
    public string ReferenceNumber { get; set; }
    public string Subject { get; set; }
    public string MainText { get; set; }
    public string Note { get; set; }
    public string ParagraphText { get; set; }
    public int? TextType { get; set; }
    public string FilesReferences { get; set; }
    public bool IsSecret { get; set; }
    public string NoteSheetOperationType { get; set; }
    public int? EmployeeId { get; set; }
    public int? PreparedByEmployeeId { get; set; }
    public int? UnitId { get; set; }
    public int? WingBattalionId { get; set; }
    public int? BranchId { get; set; }
    public int? SubBranchId { get; set; }
    public int? SectionId { get; set; }
    public int? SubSectionId { get; set; }
    public int? ExBdLeaveSubjectId { get; set; }
    public int? ExBdLeaveApplicationId { get; set; }
    public int InitiatorId { get; set; }
    public string InitiatorStatus { get; set; }
    public string InitiatorApproveRemark { get; set; }
    public string InitiatorCancelRemark { get; set; }
    public DateTimeOffset? InitiatorApprovedDate { get; set; }
    public string RecommendersJson { get; set; }
    public int? FinalApprovalId { get; set; }
    public string FinalApprovalStatus { get; set; }
    public string FinalApprovalRemark { get; set; }
    public string FinalApprovalCancelRemark { get; set; }
    public DateTimeOffset? FinalApprovalApprovedDate { get; set; }
    public string CurrentStatus { get; set; }
    public bool IsCurrentlyBacked { get; set; }
    public string LastBackRemark { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public bool IsDeleted { get; set; }

    // ── ExBdLeaveApplication ──────────────────────────────────────
    public DateOnly? AppApplicationDate { get; set; }
    public int? AppApplicantEmployeeId { get; set; }
    public int? AppVisitTypeId { get; set; }
    public string AppVisitTypeName { get; set; }
    public string AppVisitTypeNameBN { get; set; }
    public string AppDestinationCountriesJson { get; set; }
    public DateOnly? AppFromDate { get; set; }
    public DateOnly? AppToDate { get; set; }
    public int? AppTotalDays { get; set; }
    public string AppFamilyMembersJson { get; set; }
    public string AppFilesReferencesJson { get; set; }
    public string AppApplicationStatus { get; set; }

    // Resolved display strings
    public string AppCountriesDisplay { get; set; }
    public string AppCountriesDisplayBN { get; set; }
    public string AppFamilyMembersDisplay { get; set; }
    public string AppFamilyMembersDisplayBN { get; set; }

    // ── Employee Info ─────────────────────────────────────────────
    public string EmpServiceId { get; set; }
    public string EmpRABID { get; set; }
    public string EmpNameEN { get; set; }
    public string EmpNameBN { get; set; }
    public string EmpPrefix { get; set; }
    public string EmpPrefixBN { get; set; }
    public string EmpRank { get; set; }
    public string EmpRankBN { get; set; }
    public string EmpRABUnit { get; set; }
    public string EmpRABUnitBN { get; set; }
    public string EmpWingName { get; set; }
    public string EmpWingNameBN { get; set; }
}
