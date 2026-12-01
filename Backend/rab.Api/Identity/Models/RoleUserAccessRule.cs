#nullable disable
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace Identity.Models
{
    /// <summary>Actions a role can be granted over the user accounts of another role.</summary>
    public enum UserAccessAction
    {
        View,
        Create,
        Edit,
        Disable,
        ResetPassword,
        ForceLogout
    }

    /// <summary>
    /// One row per (holder role → target role): which actions members of <see cref="RoleId"/> may perform
    /// on users of <see cref="TargetRoleId"/>. <c>TargetRoleId = "*"</c> covers every role, including roles
    /// created later. Every action implies <see cref="CanView"/> (normalised on save).
    /// Table: rofims/create-RoleUserAccessRules-table.sql. Replaces <c>ApplicationRole.CanResetRoleIds</c>.
    /// </summary>
    public class RoleUserAccessRule
    {
        public const string AllRoles = "*";

        public int Id { get; set; }

        [Required, StringLength(450)]
        public string RoleId { get; set; }

        [Required, StringLength(400)]
        public string TargetRoleId { get; set; }

        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDisable { get; set; }
        public bool CanResetPassword { get; set; }
        public bool CanForceLogout { get; set; }

        [StringLength(256)]
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool Allows(UserAccessAction action) => action switch
        {
            UserAccessAction.View => CanView,
            UserAccessAction.Create => CanCreate,
            UserAccessAction.Edit => CanEdit,
            UserAccessAction.Disable => CanDisable,
            UserAccessAction.ResetPassword => CanResetPassword,
            UserAccessAction.ForceLogout => CanForceLogout,
            _ => false
        };

        /// <summary>All six actions on all roles — the equivalent of the old <c>CanResetRoleIds = ["*"]</c>.</summary>
        public bool IsFullAccess =>
            TargetRoleId == AllRoles && CanView && CanCreate && CanEdit && CanDisable && CanResetPassword && CanForceLogout;
    }

    /// <summary>Wire shape of one rule (the holder role is implied by the endpoint).</summary>
    public class UserAccessRuleModel
    {
        public string TargetRoleId { get; set; }
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDisable { get; set; }
        public bool CanResetPassword { get; set; }
        public bool CanForceLogout { get; set; }

        public static UserAccessRuleModel From(RoleUserAccessRule r) => new()
        {
            TargetRoleId = r.TargetRoleId,
            CanView = r.CanView,
            CanCreate = r.CanCreate,
            CanEdit = r.CanEdit,
            CanDisable = r.CanDisable,
            CanResetPassword = r.CanResetPassword,
            CanForceLogout = r.CanForceLogout
        };
    }

    /// <summary>All rules held by one role — used by the Roles page grid.</summary>
    public class RoleUserAccessRulesModel
    {
        public string RoleId { get; set; }
        public List<UserAccessRuleModel> Rules { get; set; } = new();
    }

    /// <summary>The logged-in user's effective rules (login response + GetMyUserAccessRules).</summary>
    public class MyUserAccessRulesModel
    {
        public bool HasFullUserAccess { get; set; }
        public List<UserAccessRuleModel> Rules { get; set; } = new();
    }

    /// <summary>
    /// Safe user projection for list endpoints — never exposes PasswordHash, SecurityStamp or other
    /// Identity internals that serialising <see cref="ApplicationUser"/> directly would leak.
    /// </summary>
    public class UserListItemModel
    {
        public List<int> OrganizationIds { get; set; } = new();
        public List<rab.Api.Services.OrganizationOption> Organizations { get; set; } = new();
        public string IpAddress { get; set; }
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleName { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool IsHidden { get; set; }
        public DateTime? HiddenAt { get; set; }
        public string HiddenBy { get; set; }

        public static readonly Expression<Func<ApplicationUser, UserListItemModel>> Projection = u => new UserListItemModel
        {
            IpAddress = u.IpAddress,
            OrganizationIds = u.OrganizationAccesses.Select(a => a.OrganizationId).ToList(),
            Organizations = u.OrganizationAccesses.Select(a => new rab.Api.Services.OrganizationOption(
                a.OrganizationId, a.Organization.OrgNameEN, a.Organization.OrgNameBN, a.Organization.Status == true)).ToList(),
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            RoleName = u.RoleName,
            LockoutEnd = u.LockoutEnd,
            EmailConfirmed = u.EmailConfirmed,
            IsHidden = u.IsHidden,
            HiddenAt = u.HiddenAt,
            HiddenBy = u.HiddenBy
        };
    }

    /// <summary>Hide or unhide a disabled user in the /identity/user-create list.</summary>
    public class SetUserHiddenModel
    {
        /// <summary>Preferred key: a disabled user may have had their e-mail cleared.</summary>
        public string UserId { get; set; }
        /// <summary>Fallback key when UserId is empty.</summary>
        public string Email { get; set; }
        public bool IsHidden { get; set; }
    }
}
