#nullable disable
using System;

namespace Identity.Models
{
    public class UserTokens
    {
        public string Token { get; set; }
        public string UserName { get; set; }
        public TimeSpan Validity { get; set; }
        public string RefreshToken { get; set; }
        public string UserId { get; set; }
        public string EmailId { get; set; }
        public string RoleId { get; set; }
        public DateTime ExpiredTime { get; set; }
        public string RoleName { get; set; }
        /// <summary>The caller's user-management rules (which roles' users they may see / manage, per action).</summary>
        public List<UserAccessRuleModel> UserAccessRules { get; set; }
        /// <summary>All six actions on all roles — may edit role permissions and the session policy.</summary>
        public bool HasFullUserAccess { get; set; }
        /// <summary>Identity SecurityStamp at issue time — embedded as a claim and re-checked on every request.</summary>
        public string SecurityStamp { get; set; }
        public Guid Id { get; set; }
        public string FailureReason { get; set; }
    }
}
