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
    public class CreateGroupHandler : IRequestHandler<CreateGroup, ResultViewModel>
    {
        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;

        public CreateGroupHandler(IChatGroup groupRepo, IChatGroupMember memberRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(CreateGroup request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                if (string.IsNullOrWhiteSpace(request.GroupName))
                {
                    result.StatusCode = 400;
                    result.Description = "GroupName is required";
                    return result;
                }

                var memberIds = (request.MemberUserIds ?? Array.Empty<string>())
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Select(id => id!.Trim())
                    .ToHashSet();
                if (!memberIds.Contains(request.CreatorUserId))
                    memberIds.Add(request.CreatorUserId);

                var group = new ChatGroup
                {
                    GroupName = request.GroupName.Trim(),
                    CreatedByUserId = request.CreatorUserId,
                    InsertBy = request.CreatorUserId,
                    UpdateBy = request.CreatorUserId,
                    DateAdded = DateTimeOffset.UtcNow,
                    DateUpdate = DateTimeOffset.UtcNow
                };

                var saveGroup = await _groupRepo.SaveAsync(group);
                if (saveGroup.StatusCode >= 400)
                {
                    result.StatusCode = 500;
                    result.Description = saveGroup.Description ?? "Failed to create group";
                    return result;
                }

                var now = DateTimeOffset.UtcNow;
                foreach (var userId in memberIds)
                {
                    var member = new ChatGroupMember
                    {
                        GroupId = group.GroupId,
                        UserId = userId,
                        Role = userId == request.CreatorUserId ? "Admin" : "Member",
                        JoinedAt = now,
                        InsertBy = request.CreatorUserId,
                        UpdateBy = request.CreatorUserId,
                        DateAdded = now,
                        DateUpdate = now
                    };
                    await _memberRepo.SaveAsync(member);
                }

                result.StatusCode = 200;
                result.Description = "Group created";
                result.Data = group;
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
