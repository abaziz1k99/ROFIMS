using MediatR;
using System.Collections.Generic;

namespace Queries.Chat
{
    public record GetGroupMessages(
        long GroupId,
        string UserId,
        int PageNumber = 1,
        int PageSize = 50
    ) : IRequest<List<GroupMessageDto>>;

    public class GroupMessageDto
    {
        public long MessageId { get; set; }
        public long GroupId { get; set; }
        public string SenderUserId { get; set; }
        public string SenderUserName { get; set; }
        public string MessageContent { get; set; }
        public System.DateTimeOffset SentTime { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>True if the message has been seen; when true, sender cannot delete.</summary>
        public bool IsSeen { get; set; }
    }
}
