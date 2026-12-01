#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_ExMemberFilter.
/// Extends ExMemberServiceOverview with NID, NameBangla, WifePermanentDistrict, RAB duration (from Top 1 ORDER BY ServiceFrom DESC).
/// </summary>
[Table("vw_ExMemberFilter")]
public class ExMemberFilterView
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string RABID { get; set; }
    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string NameEnglish { get; set; }
    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public int? MotherOrganizationId { get; set; }
    public string MotherOrganization { get; set; }
    public int? ArmyRankId { get; set; }
    public string ArmyRank { get; set; }
    public int? CorpsId { get; set; }
    public string Corps { get; set; }
    public int? TradeId { get; set; }
    public string Trade { get; set; }
    public string TradeRemarks { get; set; }
    public int? GenderId { get; set; }
    public string Gender { get; set; }
    public DateOnly? DateOfCommission { get; set; }
    public DateOnly? DateOfJoiningInServiceTraining { get; set; }
    public int? MotherUnitId { get; set; }
    public string MotherUnit { get; set; }
    public string Location { get; set; }
    public int? RABUnitId { get; set; }
    public string RABUnit { get; set; }
    public bool? Status { get; set; }
    public string PostingStatus { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public int? PermanentDistrictType { get; set; }
    public string PermanentDistrictTypeName { get; set; }
    public string NameBangla { get; set; }
    public string NID { get; set; }
    public int? WifePermanentDistrictType { get; set; }
    public string WifePermanentDistrictTypeName { get; set; }
    public string WifePermanentDistrictTypeNameBN { get; set; }
    public DateOnly? RABServiceFrom { get; set; }
    public DateOnly? RABServiceTo { get; set; }
}
