using Identity.Models;
using ViewModels;

namespace Identity.Interfaces
{
    public interface IIdentityService
    {
        Task<Responses> CreateRole(CreateRoleModel userrole, string callerEmail);
        Task<Responses> UpdateRole(UpdateRoleModel userrole, string callerEmail);
        Task<IQueryable<ApplicationRole>> GetRoles();
        Task<IQueryable<ApplicationUser>> GetAllUsers();
        Task<List<UserListItemModel>> GetManageableUsers(string callerEmail);
        Task<ApplicationUser> GetUserByName(string UserName);
        Task<ApplicationUser> GetUserByEmail(string Email);
        Task<Responses> CreateUser(UserModel user, string callerEmail);
        Task<Responses> UpdateUser(UserModel user, string callerEmail);

        Task<UserTokens> GetToken(LoginModel model, string ipAddress = null, string macAddress = null, string userAgent = null);
        Task<RefreshTokenModel> GetRefreshToken(RefreshTokenRequestModel model, string ipAddress = null);

        Task<Responses> ChangePassword(ChangePasswordModel user, string email);
        Task<Responses> ForgotPasswordToken(string email);
        Task<Responses> ForgotPassword(ResetPasswordModel model);
        Task<Responses> AdminResetPassword(AdminResetPasswordModel model, string callerEmail);
        Task<Responses> SetUserActive(SetUserActiveModel model, string callerEmail);
        Task<Responses> SetUserHidden(SetUserHiddenModel model, string callerEmail);

        // --- Session policy + force logout ---
        Task<SessionPolicyModel> GetSessionPolicy();
        Task<Responses> UpdateSessionPolicy(SessionPolicyModel model, string callerEmail);
        Task<Responses> ForceLogoutUser(ForceLogoutModel model, string callerEmail);
    }
}
