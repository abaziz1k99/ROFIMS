#nullable disable
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only view: presently-serving members with a posted-out record (latest
/// PermanentPostingMORecord). Backs the "Posted Out Members Served" report.
/// </summary>
[Table("vw_PostedOutServedReport")]
public class VwPostedOutServedReport
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public int? PrefixId { get; set; }
    public string Prefix { get; set; }
    public string PrefixBN { get; set; }
    public string Rank { get; set; }
    public string RankBN { get; set; }
    public string Corps { get; set; }
    public string CorpsBN { get; set; }
    public string Trade { get; set; }
    public string TradeBN { get; set; }
    public string Name { get; set; }
    public string NameBN { get; set; }
    public DateOnly? ServedFromDate { get; set; }
    public int? PresentUnitId { get; set; }
    public string PresentUnit { get; set; }
    public string PresentUnitBN { get; set; }
    public string PostedUnit { get; set; }
    public string PostedUnitBN { get; set; }
    public string ContactNumber { get; set; }
    public DateOnly? PostingOrderDate { get; set; }
    public bool? IsFinalPostedOut { get; set; }
    public string Rmks { get; set; }
    public string PostingStatus { get; set; }
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? MotherOrgSortOrder { get; set; }
    public int? RankSortOrder { get; set; }
    public int? CorpsSortOrder { get; set; }
    public int? TradeSortOrder { get; set; }
}
