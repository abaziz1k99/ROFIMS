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
    public class AddGroupMembersHandler : IRequestHandler<AddGroupMembers, ResultViewModel>
    {
        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;

        public AddGroupMembersHandler(IChatGroup groupRepo, IChatGroupMember memberRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(AddGroupMembers request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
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
                var isAdmin = memberList.Any(m => m.UserId == request.RequestedByUserId && (m.Role == "Admin" || m.Role == null));
                if (!memberList.Any(m => m.UserId == request.RequestedByUserId))
                {
                    result.StatusCode = 403;
                    result.Description = "You are not a member of this group";
                    return result;
                }
                if (!isAdmin)
                {
                    result.StatusCode = 403;
                    result.Description = "Only admins can add members";
                    return result;
                }

                var existingIds = memberList.Select(m => m.UserId).ToHashSet();
                var toAdd = (request.UserIdsToAdd ?? Array.Empty<string>())
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Select(id => id!.Trim())
                    .Where(id => !existingIds.Contains(id))
                    .Distinct()
                    .ToList();

                var now = DateTimeOffset.UtcNow;
                foreach (var userId in toAdd)
                {
                    var member = new ChatGroupMember
                    {
                        GroupId = request.GroupId,
                        UserId = userId,
                        Role = "Member",
                        JoinedAt = now,
                        InsertBy = request.RequestedByUserId,
                        UpdateBy = request.RequestedByUserId,
                        DateAdded = now,
                        DateUpdate = now
                    };
                    await _memberRepo.SaveAsync(member);
                }

                result.StatusCode = 200;
                result.Description = $"Added {toAdd.Count} member(s)";
                result.Data = toAdd.Count;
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
