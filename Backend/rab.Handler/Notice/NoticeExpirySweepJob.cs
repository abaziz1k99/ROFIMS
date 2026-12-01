using System;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Notice
{
	/// <summary>Daily defensive sweep: deactivates any still-active notice whose
	/// ExpireDate has passed, covering missed/failed per-notice expiry jobs.</summary>
	public interface INoticeExpirySweepJob
	{
		Task SweepAsync(IJobCancellationToken cancellationToken);
	}

	public class NoticeExpirySweepJob : INoticeExpirySweepJob
	{
		private readonly Entity _db;

		public NoticeExpirySweepJob(Entity db) => _db = db;

		[DisableConcurrentExecution(timeoutInSeconds: 600)]
		public async Task SweepAsync(IJobCancellationToken cancellationToken)
		{
			cancellationToken?.ThrowIfCancellationRequested();
			var ct = cancellationToken?.ShutdownToken ?? default;
			var now = DateTimeOffset.UtcNow;

			await _db.Notice
				.Where(n => n.IsActive && n.ExpireDate != null && n.ExpireDate <= now)
				.ExecuteUpdateAsync(s => s
					.SetProperty(n => n.IsActive, false)
					.SetProperty(n => n.LastUpdatedBy, "hangfire-sweep")
					.SetProperty(n => n.Lastupdate, now), ct);
		}
	}
}
