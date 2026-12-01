namespace rab.Models;

/// <summary>
/// Values for <see cref="ScheduledStatusJob.SourceType"/>. Kept in sync with
/// the CK_ScheduledStatusJob_SourceType check constraint in the DB migration.
/// </summary>
public static class ScheduledStatusJobSourceType
{
    /// <summary>Source row is in <c>MovementInfo</c> (keyed by MovementId).</summary>
    public const string Movement = "Movement";

    /// <summary>Source row is in <c>PresentStatusInfo</c> (keyed by PresentStatusID).</summary>
    public const string PresentStatus = "PresentStatus";
}

/// <summary>
/// Values for <see cref="ScheduledStatusJob.Status"/>. Kept in sync with the
/// CK_ScheduledStatusJob_Status check constraint in the DB migration.
/// </summary>
public static class ScheduledStatusJobStatus
{
    public const string Scheduled = "Scheduled";
    public const string Executed  = "Executed";
    public const string Cancelled = "Cancelled";
    public const string Failed    = "Failed";
}
