using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Notice;
using rab.Models;
using ViewModels;

namespace Handler.Notice
{
	/// <summary>
	/// Active, non-expired notices visible to a user: AudienceType = "All", or
	/// the user appears in NoticeRecipient for that notice.
	/// </summary>
	public class GetNoticesForUserHandler : IRequestHandler<GetNoticesForUser, List<NoticeListDto>>
	{
		private readonly Entity _db;

		public GetNoticesForUserHandler(Entity db) => _db = db;

		public async Task<List<NoticeListDto>> Handle(GetNoticesForUser request, CancellationToken cancellationToken)
		{
			var now = DateTimeOffset.UtcNow;
			var userId = request.UserId;

			var notices = await _db.Notice
				.Where(n => n.IsActive
					&& (n.ExpireDate == null || n.ExpireDate >= now)
					&& (n.AudienceType == NoticeAudienceType.All
						|| n.CreatedByUserId == userId   // the publisher always sees their own notice
						|| _db.NoticeRecipient.Any(r => r.NoticeId == n.NoticeId && r.UserId == userId)))
				.OrderByDescending(n => n.NoticeId)
				.ToListAsync(cancellationToken);

			// Resolve publisher display name (Rank + English name) from CreatedByUserId.
			var publisherIds = notices
				.Select(n => n.CreatedByUserId)
				.Where(id => !string.IsNullOrWhiteSpace(id))
				.Distinct()
				.ToList();

			var nameByUserId = new Dictionary<string, string>();
			if (publisherIds.Count > 0)
			{
				var maps = await _db.IdentityUserMapping.AsNoTracking()
					.Where(m => publisherIds.Contains(m.IdentityUserId))
					.Select(m => new { m.IdentityUserId, m.EmployeeId })
					.ToListAsync(cancellationToken);
				var empIds = maps.Select(m => m.EmployeeId).Distinct().ToList();
				var emps = await _db.VwEmployeeSearchInfo.AsNoTracking()
					.Where(e => empIds.Contains(e.EmployeeID))
					.Select(e => new { e.EmployeeID, e.Rank, e.FullNameEN })
					.ToListAsync(cancellationToken);
				var empById = emps.ToDictionary(e => e.EmployeeID);
				foreach (var m in maps)
				{
					if (!empById.TryGetValue(m.EmployeeId, out var e)) continue;
					var label = string.Join(" ", new[] { e.Rank, e.FullNameEN }.Where(s => !string.IsNullOrWhiteSpace(s)));
					if (!string.IsNullOrWhiteSpace(label)) nameByUserId[m.IdentityUserId] = label;
				}
			}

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
				CreatedByName = (n.CreatedByUserId != null && nameByUserId.TryGetValue(n.CreatedByUserId, out var nm)) ? nm : n.CreatedBy,
				FilesReferences = n.FilesReferences
			}).ToList();
		}
	}
}
