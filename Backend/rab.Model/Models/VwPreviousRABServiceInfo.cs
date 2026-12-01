#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_PreviousRABServiceInfo (with FK display names).
/// </summary>
[Table("vw_PreviousRABServiceInfo")]
public class VwPreviousRABServiceInfo
{
    public int EmployeeID { get; set; }
    public int PreviousRABServiceID { get; set; }
    public int? RABUnitCodeId { get; set; }
    public int? RABWingCodeId { get; set; }
    public int? RABBranchCodeId { get; set; }
    public int? RABSubBranchCodeId { get; set; }
    public int? RABSectionCodeId { get; set; }
    public int? RABSubSectionCodeId { get; set; }
    public DateOnly? ServiceFrom { get; set; }
    public DateOnly? ServiceTo { get; set; }
    public string ServiceFromPrecision { get; set; }
    public string ServiceToPrecision { get; set; }
    public int? Appointment { get; set; }
    public string PostingAuth { get; set; }
    public string Remarks { get; set; }
    public string DocumentPath { get; set; }
    public string FilesReferences { get; set; }
    public string CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public string LastUpdatedBy { get; set; }
    public DateTimeOffset Lastupdate { get; set; }
    public string EmployeeServiceId { get; set; }
    public string EmployeeRABID { get; set; }
    public string EmployeeFullNameEN { get; set; }
    public string EmployeeFullNameBN { get; set; }
    public string RABUnitName { get; set; }
    public string RABUnitNameBN { get; set; }
    public string RABWingName { get; set; }
    public string RABWingNameBN { get; set; }
    public string RABBranchName { get; set; }
    public string RABBranchNameBN { get; set; }
    public string RABSubBranchName { get; set; }
    public string RABSubBranchNameBN { get; set; }
    public string RABSectionName { get; set; }
    public string RABSectionNameBN { get; set; }
    public string RABSubSectionName { get; set; }
    public string RABSubSectionNameBN { get; set; }
    public string AppointmentName { get; set; }
    public string AppointmentNameBN { get; set; }
    public bool IsCurrentlyActive { get; set; }
}
