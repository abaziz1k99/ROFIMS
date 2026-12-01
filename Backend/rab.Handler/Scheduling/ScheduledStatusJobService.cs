using System;
using System.Threading;
using System.Threading.Tasks;
using Handler.MovementInfo;
using Handler.PresentStatusInfo;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Scheduling;

/// <summary>
/// Default <see cref="IScheduledStatusJobService"/>. Past/today triggers run
/// synchronously through the same job interfaces Hangfire uses (so behaviour
/// is identical whether deferred or immediate). Future triggers go through
/// <see cref="IBackgroundJobClient.Schedule"/>.
/// </summary>
public class ScheduledStatusJobService : IScheduledStatusJobService
{
    /// <summary>Bangladesh Standard Time is fixed UTC+6 year-round (no DST).</summary>
    private static readonly TimeSpan DhakaOffset = TimeSpan.FromHours(6);

    private readonly Entity _db;
    private readonly IBackgroundJobClient _backgroundJob;
    private readonly IMovementStatusJob _movementJob;
    private readonly IPresentStatusActivationJob _presentStatusJob;

    public ScheduledStatusJobService(
        Entity db,
        IBackgroundJobClient backgroundJob,
        IMovementStatusJob movementJob,
        IPresentStatusActivationJob presentStatusJob)
    {
        _db = db;
        _backgroundJob = backgroundJob;
        _movementJob = movementJob;
        _presentStatusJob = presentStatusJob;
    }

    public async Task ScheduleAsync(string sourceType, int sourceId, DateOnly? triggerDate, string actor, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var triggerUtc = triggerDate.HasValue ? ToDhakaMidnightUtc(triggerDate.Value) : now;

        // Cancel any prior Hangfire job for this source so we never leak two jobs.
        await CancelHangfireJobAsync(sourceType, sourceId, cancellationToken);

        string hangfireJobId;
        string status;

        if (triggerUtc <= now)
        {
            // Past or today — apply synchronously. Same code path as the
            // Hangfire job (idempotent, re-validates eligibility internally).
            await ApplyImmediatelyAsync(sourceType, sourceId);
            hangfireJobId = string.Empty;
            status = ScheduledStatusJobStatus.Executed;
        }
        else
        {
            hangfireJobId = EnqueueScheduled(sourceType, sourceId, triggerUtc);
            status = ScheduledStatusJobStatus.Scheduled;
        }

        await UpsertTrackingAsync(sourceType, sourceId, hangfireJobId, triggerUtc, status, actor, now, cancellationToken);
    }

    public async Task CancelAsync(string sourceType, int sourceId, string actor, CancellationToken cancellationToken)
    {
        var row = await _db.ScheduledStatusJob
            .FirstOrDefaultAsync(j => j.SourceType == sourceType && j.SourceId == sourceId, cancellationToken);
        if (row == null) return;
        if (row.Status != ScheduledStatusJobStatus.Scheduled) return; // already executed/cancelled — leave audit row alone

        if (!string.IsNullOrEmpty(row.HangfireJobId))
        {
            _backgroundJob.Delete(row.HangfireJobId);
        }

        row.Status = ScheduledStatusJobStatus.Cancelled;
        row.LastUpdatedBy = actor;
        row.Lastupdate = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task CancelHangfireJobAsync(string sourceType, int sourceId, CancellationToken cancellationToken)
    {
        var row = await _db.ScheduledStatusJob
            .FirstOrDefaultAsync(j => j.SourceType == sourceType && j.SourceId == sourceId, cancellationToken);
        if (row?.Status == ScheduledStatusJobStatus.Scheduled && !string.IsNullOrEmpty(row.HangfireJobId))
        {
            _backgroundJob.Delete(row.HangfireJobId);
        }
    }

    private async Task ApplyImmediatelyAsync(string sourceType, int sourceId)
    {
        // Passing a null IJobCancellationToken is fine — both job impls handle it.
        switch (sourceType)
        {
            case ScheduledStatusJobSourceType.Movement:
                await _movementJob.ApplyAsync(sourceId, null);
                break;
            case ScheduledStatusJobSourceType.PresentStatus:
                await _presentStatusJob.ApplyAsync(sourceId, null);
                break;
            default:
                throw new ArgumentException($"Unknown source type: {sourceType}", nameof(sourceType));
        }
    }

    private string EnqueueScheduled(string sourceType, int sourceId, DateTimeOffset triggerUtc)
    {
        return sourceType switch
        {
            ScheduledStatusJobSourceType.Movement =>
                _backgroundJob.Schedule<IMovementStatusJob>(j => j.ApplyAsync(sourceId, null), triggerUtc),
            ScheduledStatusJobSourceType.PresentStatus =>
                _backgroundJob.Schedule<IPresentStatusActivationJob>(j => j.ApplyAsync(sourceId, null), triggerUtc),
            _ => throw new ArgumentException($"Unknown source type: {sourceType}", nameof(sourceType))
        };
    }

    private async Task UpsertTrackingAsync(
        string sourceType,
        int sourceId,
        string hangfireJobId,
        DateTimeOffset scheduledForUtc,
        string status,
        string actor,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var row = await _db.ScheduledStatusJob
            .FirstOrDefaultAsync(j => j.SourceType == sourceType && j.SourceId == sourceId, cancellationToken);
        if (row == null)
        {
            _db.ScheduledStatusJob.Add(new ScheduledStatusJob
            {
                SourceType      = sourceType,
                SourceId        = sourceId,
                HangfireJobId   = hangfireJobId ?? string.Empty,
                ScheduledForUtc = scheduledForUtc,
                Status          = status,
                CreatedBy       = actor,
                CreatedDate     = now,
                LastUpdatedBy   = actor,
                Lastupdate      = now
            });
        }
        else
        {
            row.HangfireJobId   = hangfireJobId ?? string.Empty;
            row.ScheduledForUtc = scheduledForUtc;
            row.Status          = status;
            row.LastUpdatedBy   = actor;
            row.Lastupdate      = now;
        }
        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Converts a Bangladesh-local date to its 00:00 UTC equivalent so the job
    /// fires when the local clock turns to that date — not when UTC does.
    /// </summary>
    private static DateTimeOffset ToDhakaMidnightUtc(DateOnly date)
    {
        var dhakaMidnight = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
        return new DateTimeOffset(dhakaMidnight, DhakaOffset).ToUniversalTime();
    }
}
