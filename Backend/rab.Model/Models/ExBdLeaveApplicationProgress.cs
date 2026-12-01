#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ExBdLeaveApplicationProgress.
/// Provides full progress tracking for ExBD leave applications:
/// Application → NoteSheet → Office Order with computed ProgressStatus.
/// </summary>
[Table("vw_ExBdLeaveApplicationProgress")]
public class ExBdLeaveApplicationProgress
{
    public int ExBdLeaveApplicationId { get; set; }
    public DateOnly ApplicationDate { get; set; }
    public int ApplicantEmployeeId { get; set; }
    public int? VisitTypeId { get; set; }
    public string VisitTypeName { get; set; }
    public string VisitTypeNameBN { get; set; }
    public string DestinationCountriesJson { get; set; }
    public string CountriesDisplay { get; set; }
    public string CountriesDisplayBN { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
    public string FamilyMembersJson { get; set; }
    public string FamilyMembersDisplay { get; set; }
    public string FamilyMembersDisplayBN { get; set; }
    public string ApplicationStatus { get; set; }
    public string AvailStatus { get; set; }
    // NoteSheet
    public int? NoteSheetId { get; set; }
    public string NoteSheetNo { get; set; }
    public string NoteSheetCurrentStatus { get; set; }
    public string NsInitiatorStatus { get; set; }
    public string NsFinalApprovalStatus { get; set; }
    // Office Order
    public int? OfficeOrderId { get; set; }
    public string OfficeOrderLetterNo { get; set; }
    public string OfficeOrderStatus { get; set; }
    public string OfficeOrderApprovalStatus { get; set; }
    // Computed
    public string ProgressStatus { get; set; }
    public bool IsDeleted { get; set; }
}
