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
    public class SetGroupImageHandler : IRequestHandler<SetGroupImage, ResultViewModel>
    {
        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;

        public SetGroupImageHandler(IChatGroup groupRepo, IChatGroupMember memberRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(SetGroupImage request, CancellationToken cancellationToken)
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

                var members = await _memberRepo.FindByConditionAsync(m =>
                    m.GroupId == request.GroupId && m.UserId == request.RequestedByUserId);
                var requester = members.FirstOrDefault();
                if (requester == null)
                {
                    result.StatusCode = 403;
                    result.Description = "You are not a member of this group";
                    return result;
                }
                if (requester.Role != "Admin")
                {
                    result.StatusCode = 403;
                    result.Description = "Only admins can change the group picture";
                    return result;
                }

                group.GroupImageFileId = request.GroupImageFileId;
                group.UpdateBy = request.RequestedByUserId;
                group.DateUpdate = DateTimeOffset.UtcNow;
                var updateResult = await _groupRepo.UpdateAsync(group);
                if (updateResult.StatusCode >= 400)
                {
                    result.StatusCode = 500;
                    result.Description = updateResult.Description ?? "Failed to update group picture";
                    return result;
                }

                result.StatusCode = 200;
                result.Description = "Group picture updated";
                result.Data = new { groupId = group.GroupId, groupImageFileId = group.GroupImageFileId };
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
