#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;

namespace rab.Models;

public partial class NoteSheetInfo
{
    // ── Identity ──────────────────────────────────────────────────────────
    [Key]
    public int NoteSheetId { get; set; }

    // ── Core Info ─────────────────────────────────────────────────────────
    /// <summary>General | ExBDLeave | NewPosting | InterPosting</summary>
    [StringLength(50)]
    public string NoteSheetType { get; set; }

    [Required]
    [StringLength(200)]
    public string NoteSheetNo { get; set; }

    public DateOnly NoteSheetDate { get; set; }

    public int? NoteSheetTemplateId { get; set; }

    public string ReferenceNumber { get; set; }

    [StringLength(450)]
    public string Subject { get; set; }

    public string MainText { get; set; }

    public string Note { get; set; }

    /// <summary>JSON array of paragraph texts.</summary>
    public string ParagraphText { get; set; }

    public int? TextType { get; set; }

    /// <summary>JSON array of { FileId, fileName } from FileInformation.</summary>
    public string FilesReferences { get; set; }

    public bool IsSecret { get; set; }

    /// <summary>
    /// Show the members table in the note sheet (preview, PDF, Word). Members are always saved in
    /// NoteSheetReferenceEmployee regardless, so the note sheet stays linked to each employee.
    /// Defaults to true so clients that don't send it keep the table. Deliberately NOT configured with
    /// EF HasDefaultValue(true): EF would then skip inserting an explicit false. DB default (1) is in
    /// rab.Api/Migrations/Add_NoteSheetInfo_ShowMembersTable.sql.
    /// </summary>
    public bool ShowMembersTable { get; set; } = true;

    /// <summary>system_generate | manual</summary>
    [StringLength(50)]
    public string NoteSheetOperationType { get; set; }

    // ── Employee / Unit References ────────────────────────────────────────
    public int? EmployeeId { get; set; }

    public int? PreparedByEmployeeId { get; set; }

    public int? UnitId { get; set; }

    public int? WingBattalionId { get; set; }

    public int? BranchId { get; set; }

    public int? SubBranchId { get; set; }

    public int? SectionId { get; set; }

    public int? SubSectionId { get; set; }

    public int? CurrentUnitId { get; set; }

    public int? TransferUnitId { get; set; }

    /// <summary>FK → CommonCode (CodeType = 'SubjectType'). Used when NoteSheetType == ExBDLeave.</summary>
    public int? ExBdLeaveSubjectId { get; set; }

    /// <summary>FK → NoteSheetSubject. Set when NoteSheetType == General (subject picked from the General subject master); preview resolves BN/EN via this relation.</summary>
    public int? NoteSheetSubjectId { get; set; }

    // ── Promotion (General subject with SubjectCategory == Promotion) ───────
    // Applied to every member when the note sheet's office order is approved:
    // PromotionInfo row inserted + EmployeeInfo.Rank updated. NULL for other subjects.
    // DDL: rab.Api/Migrations/Deploy_NoteSheet_Promotion.sql

    /// <summary>FK → CommonCode (CodeType = 'MotherOrgRank').</summary>
    public int? PromotionPreviousRankId { get; set; }

    /// <summary>FK → CommonCode (CodeType = 'MotherOrgRank').</summary>
    public int? PromotionPromotedRankId { get; set; }

    public DateOnly? PromotionDate { get; set; }

    /// <summary>FK → ExBdLeaveApplication. Set when NoteSheetType == ExBDLeave.</summary>
    public int? ExBdLeaveApplicationId { get; set; }

    // ── Leave / Purpose Details (moved to ExBdLeaveApplication) ────────────

    // ── Posting Reference ─────────────────────────────────────────────────
    /// <summary>
    /// Stores DraftPostingMaster.Id (NewPosting) or DraftInterPostingMaster.Id (InterPosting).
    /// No FK constraint — the column serves dual purpose.
    /// </summary>
    public int? DraftPostingMasterId { get; set; }

    /// <summary>
    /// Comma-separated CommonCode ids (CodeType = 'EmployeeType' / Member Type), copied from the
    /// linked Draft posting master when a New/Inter posting note-sheet is created. Nullable.
    /// </summary>
    [StringLength(200)]
    public string EmployeeTypeIds { get; set; }

    /// <summary>
    /// True for New/Inter posting notesheets frozen at the split/merge deploy (they already had
    /// an order under the old one-order-per-notesheet rule): they never reappear in the posting
    /// order generate dropdowns, even with members left over. Default false.
    /// DDL: rab.Api/Migrations/Deploy_PostingOrderSplitMerge.sql
    /// </summary>
    public bool IsPostingOrderClosed { get; set; }

    // ── Initiator ─────────────────────────────────────────────────────────
    public int InitiatorId { get; set; }

    /// <summary>pending | approve | cancel</summary>
    [Required]
    [StringLength(20)]
    public string InitiatorStatus { get; set; } = ApprovalStatus.Pending;

    public string InitiatorApproveRemark { get; set; }

    public string InitiatorCancelRemark { get; set; }

    public DateTimeOffset? InitiatorApprovedDate { get; set; }

    // ── Recommenders ──────────────────────────────────────────────────────
    /// <summary>
    /// JSON array:
    /// [{ recomender_no, recomender_id, recomender_status,
    ///    recomender_approve_remark, recomender_cancel_remark,
    ///    recomender_approved_date }]
    /// </summary>
    public string RecommendersJson { get; set; }

    // ── Final Approval ────────────────────────────────────────────────────
    public int? FinalApprovalId { get; set; }

    /// <summary>pending | approve | cancel</summary>
    [StringLength(20)]
    public string FinalApprovalStatus { get; set; } = ApprovalStatus.Pending;

    public string FinalApprovalRemark { get; set; }

    public string FinalApprovalCancelRemark { get; set; }

    public DateTimeOffset? FinalApprovalApprovedDate { get; set; }

    // ── Signatory Snapshots ───────────────────────────────────────────────
    // Resolved name/rank/appointment (EN+BN) frozen at the moment each person
    // signs, so an approved note-sheet's signature blocks never change when the
    // employee is later promoted/reassigned. Each holds a JSON SignatorySnapshot;
    // recommender snapshots live inside RecommendersJson (signatory_snapshot).
    // NULL until that step is signed → consumers fall back to the live record.
    // nvarchar(max) — kept off-row (see migration) so list scans stay lean.
    public string InitiatorSignatorySnapshot { get; set; }

    public string FinalApprovalSignatorySnapshot { get; set; }

    public string PreparedBySignatorySnapshot { get; set; }

    /// <summary>Per-member bilingual previous workplaces, frozen at final inter-posting approval.</summary>
    public string InterPostingWorkplaceSnapshotJson { get; set; }

    // ── Workflow State ────────────────────────────────────────────────────
    /// <summary>draft | initiator | recommender | final_approval | cancel</summary>
    [Required]
    [StringLength(20)]
    public string CurrentStatus { get; set; } = "draft";

    /// <summary>True when the note sheet is currently sitting at a step it was backed to; reset to false on next approve/submit.</summary>
    public bool IsCurrentlyBacked { get; set; }

    /// <summary>The reason given for the most recent back action. Kept for fast display in list view without joining history table.</summary>
    public string LastBackRemark { get; set; }

    // ── Audit ─────────────────────────────────────────────────────────────
    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string DeletedBy { get; set; }

    /// <summary>
    /// Not persisted. Carries the selected NoteSheetNumberConfig.ConfigId from the frontend
    /// so the handler picks the correct numbering config.
    /// </summary>
    [NotMapped]
    public int? NoteSheetNumberConfigId { get; set; }

    /// <summary>
    /// Not persisted. True when a PostingOrderMaster record exists for this notesheet.
    /// Populated by GetNoteSheetInfoByStatusHandler.
    /// </summary>
    [NotMapped]
    public bool HasPostingOrder { get; set; }

    /// <summary>
    /// Not persisted. Resolved member-type names (EN / BN) for EmployeeTypeIds — populated by
    /// GetNoteSheetInfoByStatusHandler so the list can show a Member Type column without an extra call.
    /// </summary>
    [NotMapped]
    public string EmployeeTypeNames { get; set; }

    [NotMapped]
    public string EmployeeTypeNamesBN { get; set; }

    /// <summary>
    /// Not persisted. Optional static word typed on the generate screen; inserted into the
    /// auto-generated <see cref="NoteSheetNo"/> immediately before the serial number
    /// (e.g. prefix/word/serial or prefix/year/month/word/serial). Empty = omitted.
    /// </summary>
    [NotMapped]
    public string NoteSheetNoStaticWord { get; set; }

}
