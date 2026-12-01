using System;
using System.Threading;
using System.Threading.Tasks;

namespace Handler.Scheduling;

/// <summary>
/// Bridges command handlers with Hangfire-deferred status changes.
/// <para>
/// Each call <em>cancels any prior scheduled job</em> for the same
/// (<paramref name="sourceType"/>, <paramref name="sourceId"/>) pair, then either
/// applies the side-effect immediately (trigger in the past / today) or schedules
/// it for the future trigger date. Tracking is persisted in <c>ScheduledStatusJob</c>
/// so an operator can see exactly when and how a deferred action fired.
/// </para>
/// </summary>
public interface IScheduledStatusJobService
{
    /// <summary>
    /// Schedule (or replace) the deferred status action for a source row.
    /// </summary>
    /// <param name="sourceType">
    /// Discriminator from <c>rab.Models.ScheduledStatusJobSourceType</c>
    /// (e.g. <c>"Movement"</c>, <c>"PresentStatus"</c>).
    /// </param>
    /// <param name="sourceId">PK of the source row.</param>
    /// <param name="triggerDate">
    /// Business date the action should fire on (Asia/Dhaka). <c>null</c> means
    /// "fire now" (immediate apply).
    /// </param>
    /// <param name="actor">Audit value for created/updated by.</param>
    Task ScheduleAsync(string sourceType, int sourceId, DateOnly? triggerDate, string actor, CancellationToken cancellationToken);

    /// <summary>
    /// Cancel any pending Hangfire job for this source and mark the tracking row Cancelled.
    /// Safe to call on a non-existent or already-executed source — no-ops.
    /// </summary>
    Task CancelAsync(string sourceType, int sourceId, string actor, CancellationToken cancellationToken);
}
