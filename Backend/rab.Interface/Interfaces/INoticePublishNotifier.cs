using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>Fan-out bell/SignalR notifications when a notice is published.</summary>
    public interface INoticePublishNotifier
    {
        /// <summary>
        /// Notify the audience that a new notice was published — every mapped user when
        /// <paramref name="audienceType"/> is "All", otherwise the given recipient userIds.
        /// The publisher (<paramref name="publisherUserId"/>) is always skipped.
        /// </summary>
        Task NotifyPublishedAsync(int noticeId, string topic, string audienceType,
            IEnumerable<string> recipientUserIds, string publisherUserId);
    }
}
