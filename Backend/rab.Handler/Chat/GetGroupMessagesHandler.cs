using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class GetGroupMessagesHandler : IRequestHandler<GetGroupMessages, List<GroupMessageDto>>
    {
        private readonly IGroupMessage _messageRepo;
        private readonly IChatGroupMember _memberRepo;

        public GetGroupMessagesHandler(IGroupMessage messageRepo, IChatGroupMember memberRepo)
        {
            _messageRepo = messageRepo;
            _memberRepo = memberRepo;
        }

        public async Task<List<GroupMessageDto>> Handle(GetGroupMessages request, CancellationToken cancellationToken)
        {
            var isMember = (await _memberRepo.FindByConditionAsync(m =>
                m.GroupId == request.GroupId && m.UserId == request.UserId)).Any();
            if (!isMember)
                return new List<GroupMessageDto>();

            var all = await _messageRepo.FindByConditionAsync(m =>
                m.GroupId == request.GroupId && !m.IsDeleted);
            var ordered = all.OrderByDescending(m => m.SentTime).ToList();
            var skip = (request.PageNumber - 1) * request.PageSize;
            var page = ordered.Skip(skip).Take(request.PageSize).Reverse().ToList();

            return page.Select(m => new GroupMessageDto
            {
                MessageId = m.MessageId,
                GroupId = m.GroupId,
                SenderUserId = m.SenderUserId,
                SenderUserName = null,
                MessageContent = m.MessageContent,
                SentTime = m.SentTime,
                IsDeleted = m.IsDeleted,
                IsSeen = m.IsSeen
            }).ToList();
        }
    }
}
