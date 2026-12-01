using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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
	/// <summary>
	/// Insert or update a notice in one transaction-ish flow:
	/// persists the row, replaces its specific-recipient set, then schedules
	/// (or cancels/reschedules) the Hangfire auto-expiry job from ExpireDate.
	/// </summary>
	public class SaveNoticeHandler : IRequestHandler<SaveNotice, ResultViewModel>
	{
		private readonly Entity _db;
		private readonly IBackgroundJobClient _backgroundJob;

		public SaveNoticeHandler(Entity db, IBackgroundJobClient backgroundJob)
		{
			_db = db;
			_backgroundJob = backgroundJob;
		}

		public async Task<ResultViewModel> Handle(SaveNotice request, CancellationToken cancellationToken)
		{
			var dto = request.Dto;
			var actor = request.Actor ?? "system";
			var now = DateTimeOffset.UtcNow;

			var audience = dto.AudienceType == NoticeAudienceType.Specific
				? NoticeAudienceType.Specific
				: NoticeAudienceType.All;

			var tagsJson = (dto.Tags != null && dto.Tags.Count > 0)
				? JsonSerializer.Serialize(dto.Tags.Where(t => !string.IsNullOrWhiteSpace(t)).ToList())
				: null;

			rab.Models.Notice notice;
			var isInsert = dto.NoticeId <= 0;

			if (isInsert)
			{
				notice = new rab.Models.Notice
				{
					CreatedBy = actor,
					CreatedByUserId = request.ActorUserId,
					CreatedDate = now,
					IsActive = true
				};
				_db.Notice.Add(notice);
			}
			else
			{
				notice = await _db.Notice.FirstOrDefaultAsync(n => n.NoticeId == dto.NoticeId, cancellationToken);
				if (notice == null)
					return new ResultViewModel { StatusCode = 404, Description = "Notice not found." };
			}

			notice.Topic = dto.Topic;
			notice.Details = dto.Details;
			notice.ExpireDate = dto.ExpireDate;
			notice.AudienceType = audience;
			notice.Tags = tagsJson;
			notice.FilesReferences = string.IsNullOrWhiteSpace(dto.FilesReferences) ? null : dto.FilesReferences;
			notice.IsComplete = dto.IsComplete;
			notice.LastUpdatedBy = actor;
			notice.Lastupdate = now;

			// If the expire date is already in the past, the notice is born/edited inactive.
			if (dto.ExpireDate.HasValue && dto.ExpireDate.Value <= now)
				notice.IsActive = false;

			await _db.SaveChangesAsync(cancellationToken); // assigns NoticeId on insert

			// Replace the specific-recipient set.
			if (!isInsert)
			{
				var existing = _db.NoticeRecipient.Where(r => r.NoticeId == notice.NoticeId);
				_db.NoticeRecipient.RemoveRange(existing);
			}
			if (audience == NoticeAudienceType.Specific && dto.RecipientUserIds != null)
			{
				var ids = dto.RecipientUserIds
					.Where(id => !string.IsNullOrWhiteSpace(id))
					.Distinct();
				foreach (var id in ids)
					_db.NoticeRecipient.Add(new NoticeRecipient { NoticeId = notice.NoticeId, UserId = id });
			}

			// (Re)schedule auto-expiry. Always cancel a prior job first so we never leak two.
			if (!string.IsNullOrEmpty(notice.HangfireJobId))
			{
				_backgroundJob.Delete(notice.HangfireJobId);
				notice.HangfireJobId = null;
			}
			if (notice.IsActive && notice.ExpireDate.HasValue && notice.ExpireDate.Value > now)
			{
				var noticeId = notice.NoticeId;
				notice.HangfireJobId = _backgroundJob.Schedule<INoticeExpiryJob>(
					j => j.ApplyAsync(noticeId, null), notice.ExpireDate.Value);
			}

			await _db.SaveChangesAsync(cancellationToken);

			return new ResultViewModel
			{
				StatusCode = 200,
				Description = isInsert ? "Notice created." : "Notice updated.",
				Data = notice.NoticeId
			};
		}
	}
}
