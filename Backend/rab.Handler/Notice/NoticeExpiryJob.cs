using System;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Notice
{
	/// <summary>
	/// Default <see cref="INoticeExpiryJob"/>. Loads the notice and flips
	/// <see cref="rab.Models.Notice.IsActive"/> to false. Idempotent — re-running
	/// on an already-inactive or deleted notice is a no-op.
	/// </summary>
	public class NoticeExpiryJob : INoticeExpiryJob
	{
		private readonly Entity _db;

		public NoticeExpiryJob(Entity db) => _db = db;

		[AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 60, 300, 900, 3600, 14400 })]
		[DisableConcurrentExecution(timeoutInSeconds: 300)]
		public async Task ApplyAsync(int noticeId, IJobCancellationToken cancellationToken)
		{
			cancellationToken?.ThrowIfCancellationRequested();
			var ct = cancellationToken?.ShutdownToken ?? default;

			var notice = await _db.Notice.FirstOrDefaultAsync(n => n.NoticeId == noticeId, ct);
			if (notice == null || !notice.IsActive) return;

			notice.IsActive = false;
			notice.LastUpdatedBy = "hangfire";
			notice.Lastupdate = DateTimeOffset.UtcNow;
			await _db.SaveChangesAsync(ct);
		}
	}
}
