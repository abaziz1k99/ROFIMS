using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;

namespace Handler.Chat
{
    public class MarkGroupMessagesAsSeenHandler : IRequestHandler<MarkGroupMessagesAsSeen, ResultViewModel>
    {
        private readonly IGroupMessage _messageRepo;
        private readonly IChatGroupMember _memberRepo;

        public MarkGroupMessagesAsSeenHandler(IGroupMessage messageRepo, IChatGroupMember memberRepo)
        {
            _messageRepo = messageRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(MarkGroupMessagesAsSeen request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            if (request.MessageIds == null || request.MessageIds.Length == 0)
            {
                result.StatusCode = 200;
                result.Description = "No messages to mark";
                result.Data = new List<long>();
                return result;
            }

            var isMember = (await _memberRepo.FindByConditionAsync(m =>
                m.GroupId == request.GroupId && m.UserId == request.UserId)).Any();
            if (!isMember)
            {
                result.StatusCode = 403;
                result.Description = "Not a member of this group";
                return result;
            }

            var messages = (await _messageRepo.FindByConditionAsync(m =>
                request.MessageIds.Contains(m.MessageId) && m.GroupId == request.GroupId && !m.IsDeleted)).ToList();
            var marked = new List<long>();
            foreach (var msg in messages.Where(m => !m.IsSeen))
            {
                msg.IsSeen = true;
                var updateResult = await _messageRepo.UpdateAsync(msg);
                if (updateResult.StatusCode == 200)
                    marked.Add(msg.MessageId);
            }

            result.StatusCode = 200;
            result.Description = "Marked as seen";
            result.Data = marked;
            return result;
        }
    }
}
