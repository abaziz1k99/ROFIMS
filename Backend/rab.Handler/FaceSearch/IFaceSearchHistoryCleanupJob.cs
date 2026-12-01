using System.Threading.Tasks;
using Hangfire;

namespace Handler.FaceSearch
{
    /// <summary>
    /// Daily Hangfire job: deletes FaceSearchHistory rows (and their stored query
    /// images) older than the configured retention window, to keep storage bounded.
    /// </summary>
    public interface IFaceSearchHistoryCleanupJob
    {
        Task PurgeAsync(IJobCancellationToken cancellationToken);
    }
}
