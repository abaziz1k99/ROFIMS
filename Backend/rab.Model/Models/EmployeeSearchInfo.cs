#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EmployeeSearchInfo.
/// Used after employee search to get display names for Rank, Corps, Trade, Mother Org, Member Type.
/// </summary>
[Table("vw_EmployeeSearchInfo")]
public class EmployeeSearchInfo
{
    public int EmployeeID { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }
    public string RABID { get; set; }
    public string ServiceId { get; set; }
    public int? RankId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public int? BranchId { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public int? TradeId { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public int? LastMotherUnitId { get; set; }
    public string MotherOrganization { get; set; }
    public int? MemberTypeId { get; set; }
    public string MemberType { get; set; }
    public string MemberTypeBN { get; set; }
    public int? AppointmentId { get; set; }
    public string Appointment { get; set; }
    public string AppointmentBN { get; set; }
}
