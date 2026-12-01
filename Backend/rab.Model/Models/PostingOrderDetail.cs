#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("PostingOrderDetail")]
public class PostingOrderDetail
{
    [Key]
    public int Id { get; set; }

    public int PostingOrderMasterId { get; set; }
    [ForeignKey(nameof(PostingOrderMasterId))]
    public virtual PostingOrderMaster PostingOrderMaster { get; set; }

    public int EmployeeId { get; set; }

    /// <summary>
    /// The member's SOURCE notesheet. One order can hold members of several notesheets
    /// (merge) and one notesheet can feed several orders (split), so this — not
    /// PostingOrderMaster.NoteSheetId (the order's primary notesheet) — resolves the
    /// member's draft row, transfer unit and PostingReceive. NULL only on rows written
    /// before the column existed: fall back to the master's NoteSheetId.
    /// Unique per (NoteSheetId, EmployeeId) on active rows — UX_PostingOrderDetail_NoteSheet_Employee.
    /// DDL: rab.Api/Migrations/Deploy_PostingOrderSplitMerge.sql
    /// </summary>
    public int? NoteSheetId { get; set; }
    [ForeignKey(nameof(NoteSheetId))]
    public virtual NoteSheetInfo NoteSheetInfo { get; set; }

    [StringLength(500)]
    public string Remarks { get; set; }

    /// <summary>Per-member joining state: "Pending" | "Received" | "Cancel" (nullable).</summary>
    [StringLength(30)]
    public string JoinStatus { get; set; }

    /// <summary>Reason captured when JoinStatus is set to "Cancel" (from Pending Posting Joining).</summary>
    [StringLength(500)]
    public string CancelReason { get; set; }

    [StringLength(100)]
    public string CancelledBy { get; set; }

    public DateTimeOffset? CancelledDate { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    public string AddedBy { get; set; }

    public DateTimeOffset? InsertDate { get; set; }

    public DateTimeOffset? UpdatedDate { get; set; }
}
