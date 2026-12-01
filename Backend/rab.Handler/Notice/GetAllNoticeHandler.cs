using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Notice;
using rab.Models;
using ViewModels;

namespace Handler.Notice
{
	public class GetAllNoticeHandler : IRequestHandler<GetAllNotice, List<NoticeListDto>>
	{
		private readonly Entity _db;

		public GetAllNoticeHandler(Entity db) => _db = db;

		public async Task<List<NoticeListDto>> Handle(GetAllNotice request, CancellationToken cancellationToken)
		{
			var notices = await _db.Notice
				.OrderByDescending(n => n.NoticeId)
				.ToListAsync(cancellationToken);

			var ids = notices.Select(n => n.NoticeId).ToList();
			var recipients = await _db.NoticeRecipient
				.Where(r => ids.Contains(r.NoticeId))
				.ToListAsync(cancellationToken);

			return notices.Select(n => new NoticeListDto
			{
				NoticeId = n.NoticeId,
				Topic = n.Topic,
				Details = n.Details,
				ExpireDate = n.ExpireDate,
				AudienceType = n.AudienceType,
				Tags = NoticeTagHelper.Parse(n.Tags),
				IsComplete = n.IsComplete,
				IsActive = n.IsActive,
				CreatedDate = n.CreatedDate,
				CreatedBy = n.CreatedBy,
				FilesReferences = n.FilesReferences,
				RecipientUserIds = recipients.Where(r => r.NoticeId == n.NoticeId).Select(r => r.UserId).ToList()
			}).ToList();
		}
	}

	/// <summary>Shared helper for tag JSON (de)serialization.</summary>
	internal static class NoticeTagHelper
	{
		public static List<string> Parse(string json)
		{
			if (string.IsNullOrWhiteSpace(json)) return new List<string>();
			try { return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>(); }
			catch { return new List<string>(); }
		}
	}
}
