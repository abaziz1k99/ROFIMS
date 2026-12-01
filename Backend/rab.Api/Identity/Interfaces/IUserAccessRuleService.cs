using Identity.Models;
using ViewModels;

namespace Identity.Interfaces
{
    /// <summary>
    /// Resolves and edits <see cref="RoleUserAccessRule"/>s — which roles' user accounts a caller may see and manage.
    /// The caller is identified by email (ClaimTypes.Email) → ApplicationUser.RoleName → role.
    /// </summary>
    public interface IUserAccessRuleService
    {
        /// <summary>True when the caller's role allows <paramref name="action"/> on users of <paramref name="targetRoleName"/>.</summary>
        Task<bool> CanAsync(string callerEmail, string targetRoleName, UserAccessAction action);

        /// <summary>True when the caller may perform ANY of <paramref name="anyOf"/> on the user with <paramref name="targetUserId"/>.</summary>
        Task<bool> CanForUserIdAsync(string callerEmail, string targetUserId, params UserAccessAction[] anyOf);

        /// <summary>True when the caller's role has all six actions on all roles.</summary>
        Task<bool> HasFullAccessAsync(string callerEmail);

        /// <summary>Role names the caller may perform <paramref name="action"/> on. <c>null</c> = every role.</summary>
        Task<HashSet<string>> GetRoleNamesWithAsync(string callerEmail, UserAccessAction action);

        Task<MyUserAccessRulesModel> GetRulesForCallerAsync(string callerEmail);

        Task<List<RoleUserAccessRulesModel>> GetAllRulesAsync();

        /// <summary>
        /// The caller's menu permission (RoleMenuPermission) for the /identity/roles page. Access to that page is
        /// the only gate for editing role settings, including user management access rules.
        /// </summary>
        Task<(bool CanView, bool CanInsert, bool CanUpdate)> GetRolesPagePermissionAsync(string callerEmail);

        /// <summary>
        /// Replaces every rule held by <paramref name="roleId"/>. Callers must check Roles page permission first.
        /// Normalises the input: unknown targets dropped, duplicates merged, any action implies View.
        /// </summary>
        Task<Responses> ReplaceRulesAsync(string roleId, IEnumerable<UserAccessRuleModel> rules, string callerEmail);
    }
}
