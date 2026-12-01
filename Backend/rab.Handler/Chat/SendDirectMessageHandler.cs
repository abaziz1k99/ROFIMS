using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class SendDirectMessageHandler : IRequestHandler<SendDirectMessage, ResultViewModel>
    {
        private readonly IDirectMessage _repo;

        public SendDirectMessageHandler(IDirectMessage repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SendDirectMessage request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                var message = new DirectMessage
                {
                    SenderUserId = request.SenderUserId,
                    ReceiverUserId = request.ReceiverUserId,
                    MessageContent = request.MessageContent,
                    Attachments = string.IsNullOrWhiteSpace(request.Attachments) ? null : request.Attachments,
                    SentTime = DateTimeOffset.UtcNow,
                    IsSeen = false,
                    IsDeleted = false,
                    InsertBy = request.SenderUserId,
                    UpdateBy = request.SenderUserId,
                    DateAdded = DateTimeOffset.UtcNow,
                    DateUpdate = DateTimeOffset.UtcNow
                };

                var insertResult = await _repo.SaveAsync(message);
                if (insertResult.StatusCode >= 400)
                {
                    result.StatusCode = 500;
                    result.Description = insertResult.Description ?? "Failed to send message";
                    return result;
                }

                result.StatusCode = 200;
                result.Description = "Message sent";
                result.Data = message;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Description = ex.Message;
                return result;
            }
        }
    }
}
