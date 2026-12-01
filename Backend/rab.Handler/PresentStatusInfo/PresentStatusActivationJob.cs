using System;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Handler.PresentStatusInfo;

/// <summary>
/// Default <see cref="IPresentStatusActivationJob"/> implementation. Activates
/// a PresentStatusInfo row that was saved with IsActive=false for future
/// application. The job is gated on <c>RegularPostingOut</c> — other status
/// types are saved with IsActive=true at form-submit time so they never reach
/// the scheduler (this matches the scope chosen in the deferral plan).
/// </summary>
public class PresentStatusActivationJob : IPresentStatusActivationJob
{
    private readonly Entity _db;

    public PresentStatusActivationJob(Entity db) => _db = db;

    /// <summary>
    /// Five retries with exponential backoff: 1m, 5m, 15m, 1h, 4h. Permanent
    /// failures land in the Failed queue; the PR 3 daily sweeper picks those
    /// up via our own ScheduledStatusJob tracking table.
    /// </summary>
    [AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 60, 300, 900, 3600, 14400 })]
    /// <summary>
    /// Prevents a retry from overlapping a manual replay for the same row.
    /// </summary>
    [DisableConcurrentExecution(timeoutInSeconds: 300)]
    public async Task ApplyAsync(int presentStatusId, IJobCancellationToken cancellationToken)
    {
        cancellationToken?.ThrowIfCancellationRequested();
        var ct = cancellationToken?.ShutdownToken ?? default;

        var row = await _db.PresentStatusInfo
            .FirstOrDefaultAsync(p => p.PresentStatusID == presentStatusId, ct);

        // Source row deleted between schedule and fire — nothing to apply.
        if (row == null) return;

        // Already active (manual activation or replay) — idempotent no-op.
        if (row.IsActive) return;

        // Type-gated: deferral only applies to RegularPostingOut. If the user
        // edited the type while pending, abort rather than activate something
        // unintended.
        if (row.PresentStatusType != PresentStatusType.RegularPostingOut) return;

        var now = DateTimeOffset.UtcNow;
        var actor = row.LastUpdatedBy ?? row.CreatedBy ?? "system";

        // Deactivate every other active status row for this employee so only
        // one is active at a time. Mirrors the existing in-handler convention.
        var priorActive = await _db.PresentStatusInfo
            .Where(p => p.EmployeeID == row.EmployeeID
                        && p.IsActive
                        && p.PresentStatusID != row.PresentStatusID)
            .ToListAsync(ct);
        foreach (var p in priorActive)
        {
            p.IsActive = false;
            p.LastUpdatedBy = actor;
            p.Lastupdate = now;
        }

        row.IsActive = true;
        row.LastUpdatedBy = actor;
        row.Lastupdate = now;

        // Mirror PersonalInfo.PresentStatus, matching the pattern in
        // InsertPresentStatusInfoHandler so personal-info reflects the change.
        var personal = await _db.PersonalInfo
            .FirstOrDefaultAsync(pi => pi.EmployeeID == row.EmployeeID, ct);
        if (personal != null)
        {
            personal.PresentStatus = row.PresentStatusType;
            personal.LastUpdatedBy = actor;
            personal.Lastupdate = now;
        }

        // "Profile Shift (Present to Ex Member)" — move the employee out of the
        // serving strength now that the deferred row is active.
        if (row.ProfileShift)
        {
            var employee = await _db.EmployeeInfo
                .FirstOrDefaultAsync(e => e.EmployeeID == row.EmployeeID, ct);
            if (employee != null && employee.PostingStatus != PostingStatus.ExMember)
            {
                employee.PostingStatus = PostingStatus.ExMember;
                employee.LastUpdatedBy = actor;
                employee.Lastupdate = now;
            }
        }

        // Mark the tracking row Executed for the monitoring view (see notes
        // in MovementStatusJob — Cancelled rows stay Cancelled).
        var tracking = await _db.ScheduledStatusJob.FirstOrDefaultAsync(
            j => j.SourceType == ScheduledStatusJobSourceType.PresentStatus && j.SourceId == presentStatusId, ct);
        if (tracking != null && tracking.Status == ScheduledStatusJobStatus.Scheduled)
        {
            tracking.Status = ScheduledStatusJobStatus.Executed;
            tracking.LastUpdatedBy = "hangfire";
            tracking.Lastupdate = DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
    }
}
