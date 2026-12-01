#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_EmployeeList.
/// </summary>
[Table("vw_EmployeeList")]
public class EmployeeList
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string FullNameEN { get; set; }
    public string FullNameBN { get; set; }
    public int? OfficerType { get; set; }
    public int? MemberTypeId { get; set; }
    public int? OrgId { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public string PostingStatus { get; set; }
    public string IsSendingNotesheetStatus { get; set; }
    public string RABID { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public int? RelieverId { get; set; }
    public DateOnly? JoiningDateInRAB { get; set; }
    public string PrefixName { get; set; }
    public string PrefixNameBN { get; set; }
    public string RankName { get; set; }
    public string RankNameBN { get; set; }
    public string CorpsName { get; set; }
    public string CorpsNameBN { get; set; }
    public string TradeName { get; set; }
    public string TradeNameBN { get; set; }
    public string MotherUnitName { get; set; }
    public int? MotherOrgSortOrder { get; set; }
    public int? RankSortOrder { get; set; }
    public int? CorpsSortOrder { get; set; }
    public int? TradeSortOrder { get; set; }
    public string RelieverServiceId { get; set; }
    public string RelieverPrefixName { get; set; }
    public string RelieverPrefixNameBN { get; set; }
    public string RABUnit { get; set; }
    public string RABUnitBN { get; set; }
    public string SendingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string SendingRemarkType { get; set; }
    public string InterPostingRemark { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string InterPostingRemarkType { get; set; }
    public DateTimeOffset? CreatedDate { get; set; }
}
