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
    public class RenameGroupHandler : IRequestHandler<RenameGroup, ResultViewModel>
    {
        /// <summary>Prefix used to mark in-channel system messages (rename, etc.). The frontend strips this and renders the rest as a centered, muted notice.</summary>
        public const string SystemMessagePrefix = "__SYSTEM__:";

        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;
        private readonly IGroupMessage _messageRepo;

        public RenameGroupHandler(IChatGroup groupRepo, IChatGroupMember memberRepo, IGroupMessage messageRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
            _messageRepo = messageRepo;
        }

        public async Task<ResultViewModel> Handle(RenameGroup request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                var newName = (request.NewGroupName ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(newName))
                {
                    result.StatusCode = 400;
                    result.Description = "New group name is required";
                    return result;
                }

                var groups = await _groupRepo.FindByConditionAsync(g => g.GroupId == request.GroupId);
                var group = groups.FirstOrDefault();
                if (group == null)
                {
                    result.StatusCode = 404;
                    result.Description = "Group not found";
                    return result;
                }

                var members = await _memberRepo.FindByConditionAsync(m => m.GroupId == request.GroupId);
                var memberList = members.ToList();
                var requester = memberList.FirstOrDefault(m => m.UserId == request.RequestedByUserId);
                if (requester == null)
                {
                    result.StatusCode = 403;
                    result.Description = "You are not a member of this group";
                    return result;
                }
                if (requester.Role != "Admin")
                {
                    result.StatusCode = 403;
                    result.Description = "Only admins can rename the group";
                    return result;
                }

                var oldName = group.GroupName ?? string.Empty;
                if (string.Equals(oldName.Trim(), newName, StringComparison.Ordinal))
                {
                    result.StatusCode = 200;
                    result.Description = "Group name unchanged";
                    return result;
                }

                group.GroupName = newName;
                group.UpdateBy = request.RequestedByUserId;
                group.DateUpdate = DateTimeOffset.UtcNow;
                var updateResult = await _groupRepo.UpdateAsync(group);
                if (updateResult.StatusCode >= 400)
                {
                    result.StatusCode = 500;
                    result.Description = updateResult.Description ?? "Failed to rename group";
                    return result;
                }

                var renamer = string.IsNullOrWhiteSpace(request.RenamerDisplayName)
                    ? request.RequestedByUserId
                    : request.RenamerDisplayName.Trim();
                var content = $"{SystemMessagePrefix}Group name changed to \"{newName}\" by {renamer}";

                var systemMessage = new GroupMessage
                {
                    GroupId = group.GroupId,
                    SenderUserId = request.RequestedByUserId,
                    MessageContent = content,
                    Attachments = null,
                    SentTime = DateTimeOffset.UtcNow,
                    IsSeen = false,
                    IsDeleted = false,
                    InsertBy = request.RequestedByUserId,
                    UpdateBy = request.RequestedByUserId,
                    DateAdded = DateTimeOffset.UtcNow,
                    DateUpdate = DateTimeOffset.UtcNow
                };
                await _messageRepo.SaveAsync(systemMessage);

                result.StatusCode = 200;
                result.Description = "Group renamed";
                result.Data = systemMessage;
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
