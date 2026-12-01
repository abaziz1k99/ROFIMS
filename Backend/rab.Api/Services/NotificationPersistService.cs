using System;
using System.Text.Json;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace rab.Api.Services
{
    public class NotificationPersistService : INotificationPersistService
    {
        private readonly Entity _db;

        public NotificationPersistService(Entity db)
        {
            _db = db;
        }

        public async Task<long> PersistAsync(string recipientUserId, string type, string title, string message, string link = null, object data = null, int? sourceId = null)
        {
            if (string.IsNullOrWhiteSpace(recipientUserId))
                return 0;

            var dataJson = data != null ? JsonSerializer.Serialize(data) : null;

            var notification = new UserNotification
            {
                RecipientUserId = recipientUserId.Trim(),
                Type = type ?? "generic",
                Title = title ?? "Notification",
                Message = message ?? "",
                Link = link,
                DataJson = dataJson,
                IsRead = false,
                CreatedAt = DateTimeOffset.UtcNow,
                SourceId = sourceId
            };

            _db.UserNotification.Add(notification);
            await _db.SaveChangesAsync();
            return notification.Id;
        }
    }
}
