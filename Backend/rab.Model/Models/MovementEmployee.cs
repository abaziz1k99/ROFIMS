#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Normalized junction (bridge) table for the members attached to a movement —
/// one row per (movement × employee). Replaces the non-sargable JSON
/// <see cref="MovementInfo.EmployeeIds"/> array for query/explode paths
/// (report views, "movements for employee", membership side-effects).
///
/// Composite PK (MovementId, EmployeeId); FK to MovementInfo cascades on
/// delete, so removing a movement clears its membership automatically.
/// Return-state (IsReturned / ReturnDate) remains movement-level on
/// MovementInfo — it is intentionally NOT duplicated here.
/// </summary>
[Table("MovementEmployee")]
public partial class MovementEmployee
{
    public int MovementId { get; set; }

    public int EmployeeId { get; set; }
}
