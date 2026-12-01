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
    public class SendGroupMessageHandler : IRequestHandler<SendGroupMessage, ResultViewModel>
    {
        private readonly IGroupMessage _messageRepo;
        private readonly IChatGroupMember _memberRepo;

        public SendGroupMessageHandler(IGroupMessage messageRepo, IChatGroupMember memberRepo)
        {
            _messageRepo = messageRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(SendGroupMessage request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                var members = await _memberRepo.FindByConditionAsync(m => m.GroupId == request.GroupId);
                var memberList = members.ToList();
                if (!memberList.Any(m => m.UserId == request.SenderUserId))
                {
                    result.StatusCode = 403;
                    result.Description = "You are not a member of this group";
                    return result;
                }

                var hasContent = !string.IsNullOrWhiteSpace(request.MessageContent);
                var hasAttachments = !string.IsNullOrWhiteSpace(request.Attachments);
                if (!hasContent && !hasAttachments)
                {
                    result.StatusCode = 400;
                    result.Description = "Provide MessageContent or at least one attachment";
                    return result;
                }

                var message = new GroupMessage
                {
                    GroupId = request.GroupId,
                    SenderUserId = request.SenderUserId,
                    MessageContent = hasContent ? request.MessageContent.Trim() : string.Empty,
                    Attachments = hasAttachments ? request.Attachments : null,
                    SentTime = DateTimeOffset.UtcNow,
                    IsSeen = false,
                    IsDeleted = false,
                    InsertBy = request.SenderUserId,
                    UpdateBy = request.SenderUserId,
                    DateAdded = DateTimeOffset.UtcNow,
                    DateUpdate = DateTimeOffset.UtcNow
                };

                var insertResult = await _messageRepo.SaveAsync(message);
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
