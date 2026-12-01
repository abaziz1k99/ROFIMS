using System.Threading;
using System.Threading.Tasks;
using Hangfire;

namespace Handler.Scheduling;

/// <summary>
/// Defensive recurring job: catches any <c>ScheduledStatusJob</c> rows that
/// should already have fired but haven't (API down on the trigger day, a
/// Hangfire job exhausted its retries, the job entry got stuck...). Runs
/// daily and the underlying jobs are idempotent — re-running a row that
/// actually did succeed is a safe no-op.
/// </summary>
public interface IScheduledStatusJobSweeper
{
    Task SweepAsync(IJobCancellationToken cancellationToken);
}
