using System.Collections.Generic;

namespace ViewModels
{
    public class UserMemberTypeAccessDto
    {
        public string UserId { get; set; }
        public List<int> MemberTypeIds { get; set; } = new();
        public List<string> MemberTypeNames { get; set; } = new();
    }

    public class SetUserMemberTypeAccessesRequest
    {
        public string UserId { get; set; }
        public List<int> MemberTypeIds { get; set; } = new();
    }
}
