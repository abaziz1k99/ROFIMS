#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DynamicSearchOffice.
/// Consolidates NoteSheets, Posting Orders, Leave Applications,
/// Draft Postings, and Draft Inter-Postings for dynamic search.
/// </summary>
[Table("vw_DynamicSearchOffice")]
public class DynamicSearchOfficeView
{
    public string RecordType { get; set; }
    public int RecordId { get; set; }
    public string ReferenceNo { get; set; }
    public DateOnly? RecordDate { get; set; }
    public string RecordSubType { get; set; }
    public string Subject { get; set; }
    public string Status { get; set; }
    public int? EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public string EmployeeName { get; set; }
    public int? UnitId { get; set; }
    public string UnitName { get; set; }
    public int? CreatedByEmployeeId { get; set; }
    public string CreatedByName { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}
