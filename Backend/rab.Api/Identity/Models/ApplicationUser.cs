#nullable disable
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Models
{
    public class ApplicationUser: IdentityUser
    {

        //[StringLength(256)]
        //public string FullName { get; set; } = "";
        //[StringLength(450)]
        //public string Address { get; set; } = "";
        //[StringLength(20)]
        //public string Org { get; set; } = "";
        //[Required]
        //public bool Status { get; set; } = true;
        //[StringLength(20)]
        //public string NID { get; set; }
        [Required]
        public string RoleName { get; set; }

        /// <summary>Optional exact IPv4 binding. Null allows access from any IP.</summary>
        [StringLength(15)]
        public string IpAddress { get; set; }
        public ICollection<rab.Models.IdentityUserOrganizationAccess> OrganizationAccesses { get; set; } = new List<rab.Models.IdentityUserOrganizationAccess>();

        /// <summary>
        /// When true, this (always disabled) user is kept out of the normal /identity/user-create list and shown
        /// under "Hidden users" instead. Enabling the user clears it. See rofims/alter-AspNetUsers-add-IsHidden.sql.
        /// </summary>
        public bool IsHidden { get; set; }
        public DateTime? HiddenAt { get; set; }
        [StringLength(256)]
        public string HiddenBy { get; set; }
    }

    public class ApplicationRole: IdentityRole
    {
        /// <summary>
        /// LEGACY — no longer read. Replaced by the RoleUserAccessRules table (see RoleUserAccessRule).
        /// Kept mapped so the column survives for rollback; drop it once the new rules are confirmed.
        /// </summary>
        public string[] CanResetRoleIds { get; set; }

        /// <summary>
        /// When false, users in this role can't use the "Forgot Password" self-service flow —
        /// they must contact an admin who has reset permission for their role.
        /// Default true so existing roles keep working unchanged.
        /// </summary>
        public bool CanSelfResetPassword { get; set; } = true;
    }

    public class UserModel
    {
        /// <summary>Omitted leaves organization scope unchanged on update.</summary>
        public string OrganizationMode { get; set; }
        public List<int> OrganizationIds { get; set; }
        private string ipAddress;
        /// <summary>Explicit null/blank clears a binding; omitted on update leaves it unchanged.</summary>
        public string IpAddress
        {
            get => ipAddress;
            set { ipAddress = value; IpAddressSpecified = true; }
        }
        [System.Text.Json.Serialization.JsonIgnore]
        public bool IpAddressSpecified { get; private set; }

        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        [Required]
        public string RoleName { get; set; }
        [Required]
        public string ConfirmUrl { get; set; }

    }
    public class AdminResetPasswordModel
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
    public class SetUserActiveModel
    {
        /// <summary>Preferred key: a disabled user may have had their e-mail cleared, so the UI sends the id.</summary>
        public string UserId { get; set; }
        /// <summary>Fallback key when UserId is empty (legacy callers).</summary>
        public string Email { get; set; }
        public bool IsActive { get; set; }
        /// <summary>Only used when disabling: also hide the user from the normal user list.</summary>
        public bool Hide { get; set; }
        /// <summary>Only used when disabling: reset the user's e-mail and phone number to null.</summary>
        public bool ClearContact { get; set; }
        /// <summary>Required when enabling: the unique e-mail the account is enabled with.</summary>
        public string NewEmail { get; set; }
        /// <summary>Required when enabling: the unique phone number the account is enabled with.</summary>
        public string NewPhoneNumber { get; set; }
    }
    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class ChangePasswordModel
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
    public class ResetPasswordModel
    {
        public string ResetPasswordToken { get; set; }
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
   
    public class UpdateRoleModel
    {
        public string Name { get; set; }
        public string Id { get; set; }
        /// <summary>Full replacement of the role's user-management rules. Null = leave unchanged. Full-access callers only.</summary>
        public List<UserAccessRuleModel> UserAccessRules { get; set; }
        public bool? CanSelfResetPassword { get; set; }
    }
    public class CreateRoleModel
    {
        [Required]
        public string Name { get; set; }
        /// <summary>Initial user-management rules. Ignored unless the caller has full access.</summary>
        public List<UserAccessRuleModel> UserAccessRules { get; set; }
        public bool? CanSelfResetPassword { get; set; }
    }
    public class TokenModel
    {
        public string UserName { get; set; }
        public string Token { get; set; }
        public DateTime? Expired { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public string RoleId { get; set; }
        //public int? BranchId { get; set; }
        public string Email { get; set; }
        public string RefreshToken { get; set; }
    }
    public class RefreshTokenRequestModel
    {
        //public string OldToken { get; set; }
        public string RefreshToken { get; set; }

    }
    public class ResetPasswordTokenReuestModel
    {
        public string Email { get; set; }

    }

    public class RefreshTokenModel
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string FailureReason { get; set; }
    }
}
