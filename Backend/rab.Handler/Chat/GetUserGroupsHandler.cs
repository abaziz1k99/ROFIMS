using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.Chat;
using rab.Models;

namespace Handler.Chat
{
    public class GetUserGroupsHandler : IRequestHandler<GetUserGroups, List<GroupDto>>
    {
        private readonly IChatGroupMember _memberRepo;
        private readonly IChatGroup _groupRepo;
        private readonly IGroupMessage _messageRepo;

        public GetUserGroupsHandler(IChatGroupMember memberRepo, IChatGroup groupRepo, IGroupMessage messageRepo)
        {
            _memberRepo = memberRepo;
            _groupRepo = groupRepo;
            _messageRepo = messageRepo;
        }

        public async Task<List<GroupDto>> Handle(GetUserGroups request, CancellationToken cancellationToken)
        {
            var myMemberships = await _memberRepo.FindByConditionAsync(m => m.UserId == request.UserId);
            var myList = myMemberships.ToList();
            if (myList.Count == 0)
                return new List<GroupDto>();

            var groupIds = myList.Select(m => m.GroupId).Distinct().ToList();
            var groups = new List<ChatGroup>();
            foreach (var gid in groupIds)
            {
                var g = await _groupRepo.FindByConditionAsync(g => g.GroupId == gid);
                var first = g.FirstOrDefault();
                if (first != null)
                    groups.Add(first);
            }

            var result = new List<GroupDto>();
            foreach (var g in groups)
            {
                var membership = myList.First(m => m.GroupId == g.GroupId);
                var memberCount = (await _memberRepo.FindByConditionAsync(m => m.GroupId == g.GroupId)).Count();
                var lastMsg = (await _messageRepo.FindByConditionAsync(m => m.GroupId == g.GroupId && !m.IsDeleted))
                    .OrderByDescending(m => m.SentTime)
                    .FirstOrDefault();
                var unreadCount = (await _messageRepo.FindByConditionAsync(m =>
                    m.GroupId == g.GroupId && !m.IsDeleted && !m.IsSeen && m.SenderUserId != request.UserId)).Count();

                result.Add(new GroupDto
                {
                    GroupId = g.GroupId,
                    GroupName = g.GroupName,
                    CreatedByUserId = g.CreatedByUserId,
                    CreatedByUserName = null,
                    MemberCount = memberCount,
                    MyRole = membership.Role ?? "Member",
                    LastMessageAt = lastMsg?.SentTime,
                    LastMessagePreview = lastMsg != null
                        ? ChatPreviewHelper.Compose(lastMsg.MessageContent, lastMsg.Attachments)
                        : null,
                    UnreadCount = unreadCount,
                    GroupImageFileId = g.GroupImageFileId
                });
            }

            return result.OrderByDescending(r => r.LastMessageAt ?? DateTimeOffset.MinValue).ToList();
        }
    }
}
