using MediatR;

namespace Queries.Chat
{
    public record GetDirectConversations(string UserId)
        : IRequest<List<DirectConversationDto>>;

    public class DirectConversationDto
    {
        public string OtherUserId { get; set; }
        public string LastMessage { get; set; }
        public DateTimeOffset LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
    }
}
