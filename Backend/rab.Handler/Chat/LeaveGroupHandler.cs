using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.Chat;

namespace Handler.Chat
{
    public class LeaveGroupHandler : IRequestHandler<LeaveGroup, ResultViewModel>
    {
        private readonly IChatGroupMember _memberRepo;
        private readonly IChatGroup _groupRepo;

        public LeaveGroupHandler(IChatGroupMember memberRepo, IChatGroup groupRepo)
        {
            _memberRepo = memberRepo;
            _groupRepo = groupRepo;
        }

        public async Task<ResultViewModel> Handle(LeaveGroup request, CancellationToken cancellationToken)
        {
            var result = new ResultViewModel();
            var members = await _memberRepo.FindByConditionAsync(m =>
                m.GroupId == request.GroupId && m.UserId == request.UserId);
            var member = members.FirstOrDefault();
            if (member == null)
            {
                result.StatusCode = 404;
                result.Description = "You are not in this group";
                return result;
            }

            var allMembers = await _memberRepo.FindByConditionAsync(m => m.GroupId == request.GroupId);
            var count = allMembers.Count();
            if (count <= 1)
            {
                result.StatusCode = 400;
                result.Description = "Cannot leave: you are the only member. Delete the group or add others first.";
                return result;
            }

            var deleteResult = await _memberRepo.DeleteAsync(m => m.MemberId == member.MemberId);
            result.StatusCode = deleteResult.StatusCode;
            result.Description = deleteResult.StatusCode == 200 ? "Left group" : deleteResult.Description;
            return result;
        }
    }
}
