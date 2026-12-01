using System;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.MovementInfo;

/// <summary>
/// Default <see cref="IMovementStatusJob"/> implementation. Resolves the
/// movement by id, re-validates that it's still Permanent + Mother-Unit, then
/// delegates to <see cref="MovementMembershipSideEffects"/> — the same helper
/// the synchronous path uses, so behaviour is identical whether effects fire
/// at save time or on Date-of-Reduce.
/// </summary>
public class MovementStatusJob : IMovementStatusJob
{
    private const int MovementTypePermanent = 1;

    private readonly Entity _db;

    public MovementStatusJob(Entity db) => _db = db;

    /// <summary>
    /// Five retries with exponential backoff: 1m, 5m, 15m, 1h, 4h. Transient
    /// DB hiccups recover; permanent failures land in Hangfire's Failed queue
    /// (the PR 3 daily sweeper picks those up too via our own tracking table).
    /// </summary>
    [AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 60, 300, 900, 3600, 14400 })]
    /// <summary>
    /// Prevents a retry from overlapping a manual replay for the same movement.
    /// 5-minute lock window matches the helper's expected runtime.
    /// </summary>
    [DisableConcurrentExecution(timeoutInSeconds: 300)]
    public async Task ApplyAsync(int movementId, IJobCancellationToken cancellationToken)
    {
        cancellationToken?.ThrowIfCancellationRequested();

        var movement = await _db.MovementInfo
            .FirstOrDefaultAsync(m => m.MovementId == movementId, cancellationToken?.ShutdownToken ?? default);

        // Movement deleted between schedule and fire — nothing to apply.
        if (movement == null) return;

        // Re-check eligibility. The movement may have been edited to Temporary
        // or to a RAB-unit destination after the job was scheduled; in either
        // case the deferred status changes no longer apply.
        if (movement.MovementType != MovementTypePermanent) return;
        if (!movement.DestinedMotherUnitId.HasValue) return;

        var actor = movement.LastUpdatedBy ?? movement.CreatedBy ?? "system";
        var ct = cancellationToken?.ShutdownToken ?? default;
        await MovementMembershipSideEffects.ApplyExMemberOnPermanentMotherUnitAsync(
            _db, movement, actor, ct);

        // Mark the tracking row Executed for the monitoring view. Only flip
        // rows still in Scheduled state — a Cancelled row (user cancelled
        // between schedule and fire) stays Cancelled.
        var tracking = await _db.ScheduledStatusJob.FirstOrDefaultAsync(
            j => j.SourceType == ScheduledStatusJobSourceType.Movement && j.SourceId == movementId, ct);
        if (tracking != null && tracking.Status == ScheduledStatusJobStatus.Scheduled)
        {
            tracking.Status = ScheduledStatusJobStatus.Executed;
            tracking.LastUpdatedBy = "hangfire";
            tracking.Lastupdate = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
