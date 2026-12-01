using System;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using rab.Models;

namespace Handler.FaceSearch
{
    public class FaceSearchHistoryCleanupJob : IFaceSearchHistoryCleanupJob
    {
        private readonly Entity _db;
        private readonly IConfiguration _config;
        private readonly ILogger<FaceSearchHistoryCleanupJob> _log;

        public FaceSearchHistoryCleanupJob(
            Entity db,
            IConfiguration config,
            ILogger<FaceSearchHistoryCleanupJob> log)
        {
            _db = db;
            _config = config;
            _log = log;
        }

        /// <summary>
        /// Deletes history rows older than FaceSearchHistory:RetentionDays
        /// (default 30). Uses a set-based bulk delete (no entity tracking).
        /// </summary>
        [DisableConcurrentExecution(timeoutInSeconds: 600)]
        public async Task PurgeAsync(IJobCancellationToken cancellationToken)
        {
            cancellationToken?.ThrowIfCancellationRequested();
            var ct = cancellationToken?.ShutdownToken ?? default;

            var retentionDays = _config.GetValue("FaceSearchHistory:RetentionDays", 30);
            if (retentionDays <= 0) retentionDays = 30;

            var cutoff = DateTimeOffset.UtcNow.AddDays(-retentionDays);

            var deleted = await _db.FaceSearchHistory
                .Where(x => x.SearchedAt < cutoff)
                .ExecuteDeleteAsync(ct);

            if (deleted > 0)
                _log.LogInformation("FaceSearchHistory cleanup: deleted {Count} row(s) older than {Days} day(s).", deleted, retentionDays);
            else
                _log.LogInformation("FaceSearchHistory cleanup: nothing older than {Days} day(s).", retentionDays);
        }
    }
}
