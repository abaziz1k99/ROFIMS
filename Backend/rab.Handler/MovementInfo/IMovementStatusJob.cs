using System.Threading.Tasks;
using Hangfire;

namespace Handler.MovementInfo;

/// <summary>
/// Hangfire-invoked job that applies the deferred status side-effects of a
/// Permanent + Mother-Unit movement (ExMember posting status, PreviousRABServiceInfo
/// close-out, MOServHistory open, RegularPostingOut PresentStatusInfo).
///
/// The job receives only the <paramref name="movementId"/> — Hangfire serialises
/// arguments to SQL storage, so passing the full <c>MovementInfo</c> would be
/// brittle (the entity may be edited between schedule time and fire time).
/// The body re-loads the movement and re-validates eligibility every run.
/// </summary>
public interface IMovementStatusJob
{
    Task ApplyAsync(int movementId, IJobCancellationToken cancellationToken);
}
