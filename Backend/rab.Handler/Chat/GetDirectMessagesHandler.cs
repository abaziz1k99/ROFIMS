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
    public class GetDirectMessagesHandler : IRequestHandler<GetDirectMessages, List<DirectMessage>>
    {
        private readonly IDirectMessage _repo;

        public GetDirectMessagesHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<List<DirectMessage>> Handle(GetDirectMessages request, CancellationToken cancellationToken)
        {
            var all = await _repo.FindByConditionAsync(m =>
                !m.IsDeleted &&
                ((m.SenderUserId == request.UserId && m.ReceiverUserId == request.OtherUserId) ||
                 (m.SenderUserId == request.OtherUserId && m.ReceiverUserId == request.UserId)));
            var ordered = all.OrderByDescending(m => m.SentTime).ToList();
            var skip = (request.PageNumber - 1) * request.PageSize;
            var page = ordered.Skip(skip).Take(request.PageSize).Reverse().ToList();
            return page;
        }
    }
}
