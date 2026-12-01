#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_DisciplineInfoByEmployee.
/// Query by EmployeeID to get all discipline records for an employee.
/// </summary>
[Table("vw_DisciplineInfoByEmployee")]
public class DisciplineInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public DateOnly? OffenseDate { get; set; }
    public int? OffenseTypeId { get; set; }
    public string OffenseType { get; set; }
    public string OffenseTypeBN { get; set; }
    public int? BriefStatementOfOffenceId { get; set; }
    public string BriefStatementOfOffence { get; set; }
    public string BriefStatementOfOffenceBN { get; set; }
    public string OffenseDetails { get; set; }
    public int? PunishmentTypeRABId { get; set; }
    public string PunishmentTypeRAB { get; set; }
    public string PunishmentTypeRABBN { get; set; }
    public DateOnly? PunishmentDate { get; set; }
    public int? PunishmentTypeMotherOrgId { get; set; }
    public string PunishmentTypeMotherOrg { get; set; }
    public string PunishmentTypeMotherOrgBN { get; set; }
    public DateOnly? PunishmentDateMotherOrg { get; set; }
    public string Action { get; set; }
    public string Auth { get; set; }
    public string Remarks { get; set; }
}
