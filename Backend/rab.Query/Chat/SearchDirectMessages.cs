using MediatR;

namespace Queries.Chat
{
    public record SearchDirectMessages(
        string UserId,
        string Query,
        int Limit = 50
    ) : IRequest<List<DirectMessageSearchResultDto>>;

    public class DirectMessageSearchResultDto
    {
        public long MessageId { get; set; }
        public string SenderUserId { get; set; }
        public string ReceiverUserId { get; set; }
        /// <summary>The "other" party in the conversation (counterpart to the searching user). </summary>
        public string OtherUserId { get; set; }
        public string MessageContent { get; set; }
        public DateTimeOffset SentTime { get; set; }
        public bool IsSeen { get; set; }
    }
}
