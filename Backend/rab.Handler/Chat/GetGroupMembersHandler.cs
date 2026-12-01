using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class GetGroupMembersHandler : IRequestHandler<GetGroupMembers, List<GroupMemberDto>>
    {
        private readonly IChatGroupMember _memberRepo;
        private readonly IChatGroup _groupRepo;

        public GetGroupMembersHandler(IChatGroupMember memberRepo, IChatGroup groupRepo)
        {
            _memberRepo = memberRepo;
            _groupRepo = groupRepo;
        }

        public async Task<List<GroupMemberDto>> Handle(GetGroupMembers request, CancellationToken cancellationToken)
        {
            var groupExists = (await _groupRepo.FindByConditionAsync(g => g.GroupId == request.GroupId)).Any();
            if (!groupExists)
                return new List<GroupMemberDto>();

            var members = await _memberRepo.FindByConditionAsync(m => m.GroupId == request.GroupId);
            return members
                .OrderBy(m => m.Role == "Admin" ? 0 : 1)
                .ThenBy(m => m.JoinedAt)
                .Select(m => new GroupMemberDto
                {
                    MemberId = m.MemberId,
                    UserId = m.UserId,
                    UserName = null,
                    Email = null,
                    Role = m.Role ?? "Member",
                    JoinedAt = m.JoinedAt
                })
                .ToList();
        }
    }
}
