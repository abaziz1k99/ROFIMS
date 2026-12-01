using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;

namespace Handler.Chat
{
    public class SearchDirectMessagesHandler : IRequestHandler<SearchDirectMessages, List<DirectMessageSearchResultDto>>
    {
        private readonly IDirectMessage _repo;

        public SearchDirectMessagesHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<List<DirectMessageSearchResultDto>> Handle(SearchDirectMessages request, CancellationToken cancellationToken)
        {
            var q = (request.Query ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(q))
                return new List<DirectMessageSearchResultDto>();

            // Limit to messages where current user is sender or receiver, not deleted, and content contains the query.
            // Case-insensitive substring search via ToLower comparison.
            var qLower = q.ToLower();
            var all = await _repo.FindByConditionAsync(m =>
                (m.SenderUserId == request.UserId || m.ReceiverUserId == request.UserId)
                && !m.IsDeleted
                && m.MessageContent != null
                && m.MessageContent.ToLower().Contains(qLower));

            var limit = request.Limit <= 0 ? 50 : Math.Min(request.Limit, 200);
            return all
                .OrderByDescending(m => m.SentTime)
                .Take(limit)
                .Select(m => new DirectMessageSearchResultDto
                {
                    MessageId = m.MessageId,
                    SenderUserId = m.SenderUserId,
                    ReceiverUserId = m.ReceiverUserId,
                    OtherUserId = m.SenderUserId == request.UserId ? m.ReceiverUserId : m.SenderUserId,
                    MessageContent = m.MessageContent,
                    SentTime = m.SentTime,
                    IsSeen = m.IsSeen
                })
                .ToList();
        }
    }
}
