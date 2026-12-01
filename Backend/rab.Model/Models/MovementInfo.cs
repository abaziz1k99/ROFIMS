#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class MovementInfo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MovementId { get; set; }

    // Generated letter number from MovementLetterNumberConfig (per MoveOrderType).
    [StringLength(100)]
    public string LetterNo { get; set; }

    // Opaque, URL-safe random token used by the QR code so external scanners
    // cannot enumerate movements by sequential ID. Auto-generated on insert.
    [StringLength(64)]
    [Unicode(false)]
    public string PublicToken { get; set; }

    public DateOnly? LetterDate { get; set; }

    // Transient membership field — NOT persisted. The authoritative membership
    // lives in the normalized MovementEmployee junction table. Still carried over
    // the wire as a JSON array string (the frontend sends it on save and reads it
    // back on edit/list): synced INTO the junction on write, hydrated FROM the
    // junction on read. The legacy nvarchar(max) column is retained in the DB as a
    // dual-write safety net until the gated Drop_MovementInfo_EmployeeIds.sql runs.
    [NotMapped]
    public string EmployeeIds { get; set; }

    // JSON array of FinalApprover EmployeeIds (optional)
    [Column(TypeName = "nvarchar(max)")]
    public string FinalApproverIds { get; set; }

    // JSON array of MovementLetterRecipient enum ints. Used only when MoveOrderType
    // is Article 47 (Handover or Takeover). Values are the printed-letter sort order;
    // slots 5 (Adhinayak) and 6 (FC Army Pay-1) are injected at print time.
    [Column(TypeName = "nvarchar(max)")]
    public string LetterRecipients { get; set; }

    // Enum: Permanent | Temporary
    public int MovementType { get; set; }

    // Enum: CC | MO | Article 47
    public int MoveOrderType { get; set; }

    public int? MovementReasonId { get; set; }

    public int? CurrentUnitId { get; set; }

    // Source references when the movement is raised from the New-Posting flow
    // (pending-posting-joining redirect). NoteSheetId → the posting notesheet,
    // OfficeOrderId → the PostingOrderMaster. Null for movements created directly.
    public int? NoteSheetId { get; set; }

    public int? OfficeOrderId { get; set; }

    public int? DestinedMotherUnitId { get; set; }

    public int? DestinedRABUnitId { get; set; }

    // For Permanent movements to a Mother Unit only: which present-status the
    // posted-out members get when the deferred status job fires. One of
    // PresentStatusType.RegularPostingOut or PresentStatusType.RTUOnDisciplineIssue.
    // Null/empty falls back to RegularPostingOut for legacy rows.
    [StringLength(100)]
    public string PostOutStatusType { get; set; }

    public DateOnly? DateOfRelease { get; set; }

    public DateOnly? DateOfReduce { get; set; }

    public DateOnly? TakeoverDate { get; set; }

    public DateOnly? HandoverDate { get; set; }

    public int? TakeoverPersonEmpId { get; set; }

    // CC-only fields (Move Order = CC).
    // ReleaseTime: free-form time string (e.g. "09:30") printed beside ঘটিকা.
    [StringLength(20)]
    public string ReleaseTime { get; set; }

    // Vehicle: enum int — 1 = Government (সরকারী যানবাহন), 2 = Non-Government (বেসরকারী যানবাহন).
    public int? Vehicle { get; set; }

    public bool IsJoiningLeave { get; set; }

    public DateOnly? JoiningLeaveFrom { get; set; }

    public DateOnly? JoiningLeaveTo { get; set; }

    // MO-only fields (Move Order = MO). Free text so the printer can fine-tune wording.
    [StringLength(255)]
    public string LastRationCertificate { get; set; }

    [StringLength(255)]
    public string PayAndAllowance { get; set; }

    [StringLength(255)]
    public string RailwayWarrant { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string Auth { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string DetailsInformation { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string Remarks { get; set; }

    // JSON array of attached file references: [{ "fileId": int, "fileName": string }, ...]
    [Column(TypeName = "nvarchar(max)")]
    public string FilesReferences { get; set; }

    public bool Status { get; set; }

    // For Temporary movements to a Mother Unit: flipped to true once the
    // person's return is recorded via the Temporary Movement Return screen.
    public bool IsReturned { get; set; }

    // Return details captured when a Temporary movement's return is recorded.
    public DateOnly? ReturnDate { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string ReturnDetails { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string ReturnRemark { get; set; }

    // JSON array of attached file references: [{ "fileId": int, "fileName": string }, ...]
    [Column(TypeName = "nvarchar(max)")]
    public string ReturnFiles { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset? Lastupdate { get; set; }
}
