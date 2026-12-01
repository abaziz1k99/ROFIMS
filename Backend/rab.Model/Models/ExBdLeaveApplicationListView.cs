#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ExBdLeaveApplicationList.
/// Joins ExBdLeaveApplication with EmployeeInfo + CommonCode to provide
/// applicant RABID, name, rank, unit, and visit type name for list display.
/// </summary>
[Table("vw_ExBdLeaveApplicationList")]
public class ExBdLeaveApplicationListView
{
    public int ExBdLeaveApplicationId { get; set; }
    public DateOnly ApplicationDate { get; set; }
    public int ApplicantEmployeeId { get; set; }
    public string ApplicantServiceId { get; set; }
    public string RABID { get; set; }
    public string ApplicantPrefix { get; set; }
    public string ApplicantName { get; set; }
    public string ApplicantRank { get; set; }
    public string ApplicantPlacement { get; set; }
    public int? VisitTypeId { get; set; }
    public string VisitTypeName { get; set; }
    public string DestinationCountriesJson { get; set; }
    public string DestinationCountriesDisplay { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
    public string FamilyMembersJson { get; set; }
    public string FamilyMembersDisplay { get; set; }
    public string FilesReferencesJson { get; set; }
    public string ApplicationStatus { get; set; }
    public int? NoteSheetId { get; set; }
    public string Remarks { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}
