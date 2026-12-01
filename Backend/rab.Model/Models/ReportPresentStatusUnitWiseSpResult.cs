#nullable disable
namespace rab.Models;

/// <summary>
/// Result set from sp_ReportPresentStatusUnitWise stored procedure.
/// CROSS JOIN guarantees every (Unit × Month) combo exists;
/// EmpCount = 0 when no employees match.
/// </summary>
public class ReportPresentStatusUnitWiseSpResult
{
    public DateTime MonthStart { get; set; }
    public int MonthNumber { get; set; }
    public int DatedYear { get; set; }
    public int UnitId { get; set; }
    public string UnitNameEN { get; set; }
    public string UnitNameBN { get; set; }
    public int UnitSortOrder { get; set; }
    public string UnitType { get; set; }
    public int EmpCount { get; set; }
}
