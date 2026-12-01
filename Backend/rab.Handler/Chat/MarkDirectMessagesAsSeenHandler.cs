using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class MarkDirectMessagesAsSeenHandler : IRequestHandler<MarkDirectMessagesAsSeen, ResultViewModel>
    {
        private readonly IDirectMessage _repo;

        public MarkDirectMessagesAsSeenHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(MarkDirectMessagesAsSeen request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            var messages = await _repo.FindByConditionAsync(m =>
                !m.IsDeleted &&
                m.SenderUserId == request.SenderUserId &&
                m.ReceiverUserId == request.ReceiverUserId &&
                !m.IsSeen);
            var list = messages.ToList();
            foreach (var m in list)
            {
                m.IsSeen = true;
                m.DateUpdate = System.DateTimeOffset.UtcNow;
                var updateResult = await _repo.UpdateAsync(m);
                if (updateResult.StatusCode != 200)
                {
                    result.StatusCode = updateResult.StatusCode;
                    result.Description = updateResult.Description;
                    return result;
                }
            }
            result.StatusCode = 200;
            result.Description = "Marked as seen";
            result.Data = list.Select(m => m.MessageId).ToList();
            return result;
        }
    }
}
