using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class GetDirectConversationsHandler : IRequestHandler<GetDirectConversations, List<DirectConversationDto>>
    {
        private readonly IDirectMessage _repo;

        public GetDirectConversationsHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<List<DirectConversationDto>> Handle(GetDirectConversations request, CancellationToken cancellationToken)
        {
            var all = await _repo.FindByConditionAsync(m =>
                (m.SenderUserId == request.UserId || m.ReceiverUserId == request.UserId) && !m.IsDeleted);
            var list = all.ToList();

            var byOther = list
                .GroupBy(m => m.SenderUserId == request.UserId ? m.ReceiverUserId : m.SenderUserId)
                .Select(g =>
                {
                    var last = g.OrderByDescending(x => x.SentTime).First();
                    var unread = g.Count(x =>
                        x.SenderUserId == g.Key
                        && x.ReceiverUserId == request.UserId
                        && !x.IsSeen
                        && !x.IsDeleted);
                    return new DirectConversationDto
                    {
                        OtherUserId = g.Key,
                        LastMessage = ChatPreviewHelper.Compose(last.MessageContent, last.Attachments),
                        LastMessageDate = last.SentTime,
                        UnreadCount = unread
                    };
                })
                .OrderByDescending(c => c.LastMessageDate)
                .ToList();

            return byOther;
        }
    }
}
