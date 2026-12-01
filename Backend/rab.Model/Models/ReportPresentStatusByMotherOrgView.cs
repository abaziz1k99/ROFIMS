#nullable disable
namespace rab.Models;

/// <summary>
/// Result set from sp_ReportPresentStatusByMotherOrg stored procedure.
/// CROSS JOIN guarantees every (Month × MotherOrg) combo exists;
/// EmpCount = 0 when no employees match.
/// </summary>
public class ReportPresentStatusByMotherOrgSpResult
{
    public DateTime MonthStart { get; set; }
    public int MonthNumber { get; set; }
    public int DatedYear { get; set; }
    public int MotherOrgId { get; set; }
    public string MotherOrgNameEN { get; set; }
    public string MotherOrgNameBN { get; set; }
    public int MotherOrgSortOrder { get; set; }
    public int EmpCount { get; set; }
}
