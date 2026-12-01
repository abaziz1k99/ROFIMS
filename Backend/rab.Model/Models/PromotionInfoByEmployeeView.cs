#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_PromotionInfoByEmployee.
/// Promotion information per employee: Ser, Previous Rank, Promoted Rank, Promoted Date, Auth, Remarks, etc.
/// Query by EmployeeID to get all promotion records for an employee.
/// </summary>
[Table("vw_PromotionInfoByEmployee")]
public class PromotionInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public int? PreviousRankId { get; set; }
    public string PreviousRank { get; set; }
    public string PreviousRankBN { get; set; }
    public int? PromotedRankId { get; set; }
    public string PromotedRank { get; set; }
    public string PromotedRankBN { get; set; }
    public DateOnly? PromotedDate { get; set; }
    public string Auth { get; set; }
    public string Remarks { get; set; }
    public string ProbationaryPeriod { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public bool IsActive { get; set; }
}
