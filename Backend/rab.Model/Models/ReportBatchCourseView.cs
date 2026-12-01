#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

[Table("vw_ReportBatchCourse")]
public class ReportBatchCourseView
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
    public string CourseBatch { get; set; }
    public string CourseBatchBN { get; set; }
    public string Rmks { get; set; }
    public int? OrgId { get; set; }
    public int? RankId { get; set; }
    public int? TradeId { get; set; }
    public int? CourseNameId { get; set; }
}
