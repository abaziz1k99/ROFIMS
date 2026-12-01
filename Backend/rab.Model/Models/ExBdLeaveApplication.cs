#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;

namespace rab.Models;

/// <summary>
/// Ex-BD (External Bangladesh) Leave application.
/// Workflow: Received → Processing → Approved → Cleared.
/// Links to NoteSheetInfo (NoteSheetType = "ExBDLeave") for approval workflow.
/// </summary>
public partial class ExBdLeaveApplication
{
    [Key]
    public int ExBdLeaveApplicationId { get; set; }

    public DateOnly ApplicationDate { get; set; }

    /// <summary>Employee applying for Ex-BD leave.</summary>
    public int ApplicantEmployeeId { get; set; }

    /// <summary>FK → CommonCode (CodeType = 'VisitType'). Purpose of visit.</summary>
    public int? VisitTypeId { get; set; }

    /// <summary>JSON array of destination countries: [{CountryId, CountryName}]</summary>
    public string DestinationCountriesJson { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    /// <summary>Auto-calculated: (ToDate - FromDate) + 1</summary>
    public int TotalDays { get; set; }

    /// <summary>JSON array of family members: [{EmployeeId, FMID, NameEN, Relation}]</summary>
    public string FamilyMembersJson { get; set; }

    /// <summary>JSON array of uploaded files: [{FileId, FileName}]</summary>
    public string FilesReferencesJson { get; set; }

    /// <summary>Received | Processing | Approved | Cleared</summary>
    [Required]
    [StringLength(50)]
    [Unicode(false)]
    public string ApplicationStatus { get; set; } = ExBdLeaveStatus.Received;

    /// <summary>FK → NoteSheetInfo. Set when notesheet is created for this application.</summary>
    public int? NoteSheetId { get; set; }

    public string Remarks { get; set; }

    // ── Leave Avail ─────────────────────────────────────────────────────
    /// <summary>Availed | NotAvailed | null (pending)</summary>
    [StringLength(20)]
    [Unicode(false)]
    public string AvailStatus { get; set; }

    /// <summary>Actual start date when leave was availed.</summary>
    public DateOnly? AvailStartDate { get; set; }

    /// <summary>Actual end date when leave was availed.</summary>
    public DateOnly? AvailEndDate { get; set; }

    // ── Audit ─────────────────────────────────────────────────────────────
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; }

    public DateTimeOffset Lastupdate { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string DeletedBy { get; set; }
}
