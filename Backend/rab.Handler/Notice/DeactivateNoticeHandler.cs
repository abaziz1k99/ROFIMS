using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Notice;
using Hangfire;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Notice
{
	public class DeactivateNoticeHandler : IRequestHandler<DeactivateNotice, ResultViewModel>
	{
		private readonly Entity _db;
		private readonly IBackgroundJobClient _backgroundJob;

		public DeactivateNoticeHandler(Entity db, IBackgroundJobClient backgroundJob)
		{
			_db = db;
			_backgroundJob = backgroundJob;
		}

		public async Task<ResultViewModel> Handle(DeactivateNotice request, CancellationToken cancellationToken)
		{
			var notice = await _db.Notice.FirstOrDefaultAsync(n => n.NoticeId == request.NoticeId, cancellationToken);
			if (notice == null)
				return new ResultViewModel { StatusCode = 404, Description = "Notice not found." };

			notice.IsActive = false;
			notice.LastUpdatedBy = request.Actor ?? "system";
			notice.Lastupdate = DateTimeOffset.UtcNow;

			// No longer need the pending expiry job.
			if (!string.IsNullOrEmpty(notice.HangfireJobId))
			{
				_backgroundJob.Delete(notice.HangfireJobId);
				notice.HangfireJobId = null;
			}

			await _db.SaveChangesAsync(cancellationToken);
			return new ResultViewModel { StatusCode = 200, Description = "Notice deactivated." };
		}
	}
}
