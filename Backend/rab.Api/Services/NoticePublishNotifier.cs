using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using rab.Api.Hubs;
using rab.Models;

namespace rab.Api.Services
{
    /// <summary>Sends a bell + SignalR notification to the audience when a notice is published.</summary>
    public class NoticePublishNotifier : INoticePublishNotifier
    {
        private readonly Entity _db;
        private readonly INotificationPersistService _persistService;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly ILogger<NoticePublishNotifier> _logger;

        public NoticePublishNotifier(Entity db, INotificationPersistService persistService,
            IHubContext<ChatHub> hubContext, ILogger<NoticePublishNotifier> logger)
        {
            _db = db;
            _persistService = persistService;
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task NotifyPublishedAsync(int noticeId, string topic, string audienceType,
            IEnumerable<string> recipientUserIds, string publisherUserId)
        {
            try
            {
                // Resolve the recipient set.
                List<string> recipients;
                if (audienceType == NoticeAudienceType.Specific)
                {
                    recipients = (recipientUserIds ?? Enumerable.Empty<string>())
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Distinct()
                        .ToList();
                }
                else
                {
                    recipients = await _db.IdentityUserMapping.AsNoTracking()
                        .Select(m => m.IdentityUserId)
                        .Distinct()
                        .ToListAsync();
                }

                // Never notify the publisher about their own notice.
                if (!string.IsNullOrWhiteSpace(publisherUserId))
                    recipients = recipients.Where(id => id != publisherUserId).ToList();

                if (recipients.Count == 0) return;

                var publisher = await ResolvePublisherNameAsync(publisherUserId);
                var message = $"A new notice published by {publisher}";
                const string link = "/dashboard";

                foreach (var userId in recipients)
                {
                    try
                    {
                        var id = await _persistService.PersistAsync(userId, "notice", "New Notice", message, link,
                            new { noticeId, topic, publisher }, noticeId);
                        await _hubContext.Clients.Group($"user_{userId}").SendAsync("NoticePublished",
                            new { noticeId, topic, message, link, notificationId = id });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "NoticePublish: failed to notify user {UserId} for notice {NoticeId}", userId, noticeId);
                    }
                }

                _logger.LogInformation("NoticePublish: notified {Count} user(s) for notice {NoticeId}", recipients.Count, noticeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NoticePublish: fan-out failed for notice {NoticeId}", noticeId);
            }
        }

        /// <summary>userId → IdentityUserMapping → employee → "Rank FullNameEN"; falls back to "a user".</summary>
        private async Task<string> ResolvePublisherNameAsync(string publisherUserId)
        {
            if (string.IsNullOrWhiteSpace(publisherUserId)) return "a user";

            var map = await _db.IdentityUserMapping.AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdentityUserId == publisherUserId);
            if (map == null) return "a user";

            var emp = await _db.VwEmployeeSearchInfo.AsNoTracking()
                .Where(e => e.EmployeeID == map.EmployeeId)
                .Select(e => new { e.Rank, e.FullNameEN })
                .FirstOrDefaultAsync();
            if (emp == null) return "a user";

            var label = string.Join(" ", new[] { emp.Rank, emp.FullNameEN }.Where(s => !string.IsNullOrWhiteSpace(s)));
            return string.IsNullOrWhiteSpace(label) ? "a user" : label;
        }
    }
}
