using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;

namespace Handler.Chat
{
    public class RemoveGroupMemberHandler : IRequestHandler<RemoveGroupMember, ResultViewModel>
    {
        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;

        public RemoveGroupMemberHandler(IChatGroup groupRepo, IChatGroupMember memberRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(RemoveGroupMember request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            try
            {
                if (string.IsNullOrWhiteSpace(request.UserIdToRemove))
                {
                    result.StatusCode = 400;
                    result.Description = "UserIdToRemove is required";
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
                    result.Description = "Only admins can remove members";
                    return result;
                }

                if (request.UserIdToRemove == request.RequestedByUserId)
                {
                    result.StatusCode = 400;
                    result.Description = "Use Leave Group to remove yourself";
                    return result;
                }

                var target = memberList.FirstOrDefault(m => m.UserId == request.UserIdToRemove);
                if (target == null)
                {
                    result.StatusCode = 404;
                    result.Description = "User is not a member of this group";
                    return result;
                }

                var deleteResult = await _memberRepo.DeleteAsync(m => m.MemberId == target.MemberId);
                result.StatusCode = deleteResult.StatusCode;
                result.Description = deleteResult.StatusCode == 200 ? "Member removed" : deleteResult.Description;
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
