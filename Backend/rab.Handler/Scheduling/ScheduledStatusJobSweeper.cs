using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Handler.MovementInfo;
using Handler.PresentStatusInfo;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using rab.Models;

namespace Handler.Scheduling;

public class ScheduledStatusJobSweeper : IScheduledStatusJobSweeper
{
    private readonly Entity _db;
    private readonly IMovementStatusJob _movementJob;
    private readonly IPresentStatusActivationJob _presentStatusJob;
    private readonly ILogger<ScheduledStatusJobSweeper> _log;

    public ScheduledStatusJobSweeper(
        Entity db,
        IMovementStatusJob movementJob,
        IPresentStatusActivationJob presentStatusJob,
        ILogger<ScheduledStatusJobSweeper> log)
    {
        _db = db;
        _movementJob = movementJob;
        _presentStatusJob = presentStatusJob;
        _log = log;
    }

    /// <summary>
    /// 10-minute lock window so two sweepers can't run at once even on a
    /// multi-server Hangfire deployment.
    /// </summary>
    [DisableConcurrentExecution(timeoutInSeconds: 600)]
    public async Task SweepAsync(IJobCancellationToken cancellationToken)
    {
        cancellationToken?.ThrowIfCancellationRequested();
        var ct = cancellationToken?.ShutdownToken ?? default;

        var now = DateTimeOffset.UtcNow;
        var due = await _db.ScheduledStatusJob
            .Where(j => j.Status == ScheduledStatusJobStatus.Scheduled && j.ScheduledForUtc < now)
            .ToListAsync(ct);

        if (due.Count == 0)
        {
            _log.LogInformation("Sweeper: no overdue ScheduledStatusJob rows.");
            return;
        }

        _log.LogWarning("Sweeper: re-running {Count} overdue ScheduledStatusJob row(s).", due.Count);

        foreach (var row in due)
        {
            try
            {
                switch (row.SourceType)
                {
                    case ScheduledStatusJobSourceType.Movement:
                        await _movementJob.ApplyAsync(row.SourceId, null);
                        break;
                    case ScheduledStatusJobSourceType.PresentStatus:
                        await _presentStatusJob.ApplyAsync(row.SourceId, null);
                        break;
                    default:
                        _log.LogWarning("Sweeper: unknown SourceType {SourceType} for SourceId {SourceId}; skipping.",
                            row.SourceType, row.SourceId);
                        continue;
                }

                row.Status = ScheduledStatusJobStatus.Executed;
                row.LastUpdatedBy = "sweeper";
                row.Lastupdate = DateTimeOffset.UtcNow;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Sweeper: re-run failed for {SourceType}/{SourceId}; leaving as Scheduled for next sweep.",
                    row.SourceType, row.SourceId);
                // Leave Status='Scheduled' so the next sweep retries. Hangfire's
                // own retry policy on the job itself handles transient errors;
                // the sweeper is the safety net of last resort.
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
