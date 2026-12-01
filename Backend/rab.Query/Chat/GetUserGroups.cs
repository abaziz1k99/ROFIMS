using MediatR;
using System;
using System.Collections.Generic;

namespace Queries.Chat
{
    public record GetUserGroups(string UserId) : IRequest<List<GroupDto>>;

    public class GroupDto
    {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public string CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; }
        public int MemberCount { get; set; }
        public string MyRole { get; set; }
        public DateTimeOffset? LastMessageAt { get; set; }
        public string LastMessagePreview { get; set; }
        /// <summary>
        /// Best-effort unread count: messages in this group sent by other users that are still flagged !IsSeen.
        /// Approximate because IsSeen is per-message (toggled when any member marks them seen), not per-user.
        /// Frontend keeps a session overlay on top of this via groupUnreadOverlay$.
        /// </summary>
        public int UnreadCount { get; set; }
        /// <summary>Optional FileID pointing to the group avatar image. Frontend resolves to a blob URL via the file-download endpoint.</summary>
        public long? GroupImageFileId { get; set; }
    }
}
