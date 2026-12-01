using System.Threading.Tasks;
using Hangfire;

namespace Handler.PresentStatusInfo;

/// <summary>
/// Hangfire-invoked job that activates a future-dated PresentStatusInfo row
/// (saved with IsActive=false). On fire it deactivates any other active
/// status row for the same employee, sets this row's IsActive=true, and
/// mirrors the type into PersonalInfo.PresentStatus.
///
/// Receives only the <paramref name="presentStatusId"/> — Hangfire serialises
/// arguments to SQL storage, so passing the full entity would be brittle.
/// </summary>
public interface IPresentStatusActivationJob
{
    Task ApplyAsync(int presentStatusId, IJobCancellationToken cancellationToken);
}
