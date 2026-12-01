using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;

namespace Handler.Chat
{
    public class DeleteDirectMessageHandler : IRequestHandler<DeleteDirectMessage, ResultViewModel>
    {
        private readonly IDirectMessage _repo;

        public DeleteDirectMessageHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteDirectMessage request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            var messages = await _repo.FindByConditionAsync(m => m.MessageId == request.MessageId);
            var msg = messages.FirstOrDefault();
            if (msg == null)
            {
                result.StatusCode = 404;
                result.Description = "Message not found";
                return result;
            }
            if (msg.SenderUserId != request.UserId)
            {
                result.StatusCode = 403;
                result.Description = "You can only delete your own messages";
                return result;
            }
            if (msg.IsSeen)
            {
                result.StatusCode = 400;
                result.Description = "Cannot delete message after it has been seen";
                return result;
            }
            msg.IsDeleted = true;
            msg.DateUpdate = System.DateTimeOffset.UtcNow;
            var updateResult = await _repo.UpdateAsync(msg);
            result.StatusCode = updateResult.StatusCode;
            result.Description = updateResult.StatusCode == 200 ? "Message deleted" : updateResult.Description;
            result.Data = msg;
            return result;
        }
    }
}
