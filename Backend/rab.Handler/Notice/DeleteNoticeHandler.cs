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
	public class DeleteNoticeHandler : IRequestHandler<DeleteNotice, ResultViewModel>
	{
		private readonly Entity _db;
		private readonly IBackgroundJobClient _backgroundJob;

		public DeleteNoticeHandler(Entity db, IBackgroundJobClient backgroundJob)
		{
			_db = db;
			_backgroundJob = backgroundJob;
		}

		public async Task<ResultViewModel> Handle(DeleteNotice request, CancellationToken cancellationToken)
		{
			var notice = await _db.Notice.FirstOrDefaultAsync(n => n.NoticeId == request.NoticeId, cancellationToken);
			if (notice == null)
				return new ResultViewModel { StatusCode = 404, Description = "Notice not found." };

			if (!string.IsNullOrEmpty(notice.HangfireJobId))
				_backgroundJob.Delete(notice.HangfireJobId);

			// NoticeRecipient rows cascade-delete via FK.
			_db.Notice.Remove(notice);
			await _db.SaveChangesAsync(cancellationToken);
			return new ResultViewModel { StatusCode = 200, Description = "Notice deleted." };
		}
	}
}
