using MediatR;
using System;
using System.Collections.Generic;

namespace Queries.Chat
{
    public record GetGroupMembers(long GroupId) : IRequest<List<GroupMemberDto>>;

    public class GroupMemberDto
    {
        public long MemberId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTimeOffset JoinedAt { get; set; }
    }
}
