#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_ReportMotherOrg")]
public class ReportMotherOrgView
{
    [Key]
    public int EmployeeID { get; set; }
    public string OrgName { get; set; }
    public string OrgNameBN { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string Rmks { get; set; }
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    /// <summary>Mother organization (common code / org) for filtering.</summary>
    public int? FilterCodeId { get; set; }
    /// <summary>Mother Org Unit (child org, LastMotherUnit) for filtering.</summary>
    public int? MotherUnitId { get; set; }
}
