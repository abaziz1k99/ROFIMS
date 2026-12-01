#nullable disable
using System;

namespace rab.Models;

public class ExBdLeaveNoteSheetBodyData
{
    public int ExBdLeaveApplicationId { get; set; }
    public int ApplicantEmployeeId { get; set; }
    public string EmpNameEN { get; set; }
    public string EmpNameBN { get; set; }
    public string RABID { get; set; }
    public string ServiceId { get; set; }
    public string PrefixEN { get; set; }
    public string PrefixBN { get; set; }
    public string PlacementEN { get; set; }
    public string PlacementBN { get; set; }
    public string CorpsEN { get; set; }
    public string CorpsBN { get; set; }
    public string SpecialQualificationsEN { get; set; }
    public string SpecialQualificationsBN { get; set; }
    public string VisitTypeNameEN { get; set; }
    public string VisitTypeNameBN { get; set; }
    public string CountriesDisplayEN { get; set; }
    public string CountriesDisplayBN { get; set; }
    public string FamilyMembersDisplayEN { get; set; }
    public string FamilyMembersDisplayBN { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int TotalDays { get; set; }
}
