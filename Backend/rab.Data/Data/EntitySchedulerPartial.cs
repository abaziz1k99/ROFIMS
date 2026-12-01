using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Partial Entity — generic scheduled-job tracking table.
/// One row per deferred action (Movement status side-effect, PresentStatusInfo
/// activation, ...) keyed by (SourceType, SourceId).
/// </summary>
public partial class Entity
{
    public virtual DbSet<ScheduledStatusJob> ScheduledStatusJob { get; set; }
}
