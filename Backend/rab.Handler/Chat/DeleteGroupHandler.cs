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
    /// <summary>
    /// Deletes a group from the user's perspective: removes all memberships so the group disappears from every member's group list.
    /// The ChatGroup row and all GroupMessage rows are preserved so historical data is not lost.
    /// Only the user who created the group may invoke this.
    /// </summary>
    public class DeleteGroupHandler : IRequestHandler<DeleteGroup, ResultViewModel>
    {
        private readonly IChatGroup _groupRepo;
        private readonly IChatGroupMember _memberRepo;

        public DeleteGroupHandler(IChatGroup groupRepo, IChatGroupMember memberRepo)
        {
            _groupRepo = groupRepo;
            _memberRepo = memberRepo;
        }

        public async Task<ResultViewModel> Handle(DeleteGroup request, CancellationToken cancellationToken)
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

                if (group.CreatedByUserId != request.RequestedByUserId)
                {
                    result.StatusCode = 403;
                    result.Description = "Only the group creator can delete the group";
                    return result;
                }

                // RepositoryBase<T>.DeleteAsync only removes the first matching row (it calls .First() on the
                // result of FindByConditionAsync), so a single call against `GroupId == X` would peel off just
                // one member per request. Delete every membership explicitly by its unique MemberId instead.
                var allMembers = (await _memberRepo.FindByConditionAsync(m => m.GroupId == request.GroupId)).ToList();
                foreach (var member in allMembers)
                {
                    var deleteResult = await _memberRepo.DeleteAsync(m => m.MemberId == member.MemberId);
                    if (deleteResult.StatusCode >= 400)
                    {
                        result.StatusCode = 500;
                        result.Description = deleteResult.Description ?? "Failed to delete group memberships";
                        return result;
                    }
                }

                result.StatusCode = 200;
                result.Description = "Group deleted";
                result.Data = request.GroupId;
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
