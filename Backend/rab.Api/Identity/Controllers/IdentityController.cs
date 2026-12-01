using Identity.Interfaces;
using Identity.Models;
using Identity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using ViewModels;

namespace Sms.Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("/[controller]/[action]")]
    [ApiController]
    public class IdentityController : ControllerBase
    {
        IIdentityService Srv;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserAccessRuleService accessRules;
        public IdentityController(IIdentityService _svr, UserManager<ApplicationUser> _userManager, IUserAccessRuleService _accessRules)
        {
            Srv = _svr;
            userManager = _userManager;
            accessRules = _accessRules;
         }

        private string CallerEmail => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        /// <summary>
        /// All users as a safe projection (no password hash / security stamp). Used by approver and
        /// recipient pickers across the app — NOT filtered by user-management rules.
        /// </summary>
        [HttpGet]
        public async Task<List<UserListItemModel>> GetAllUsers()
        {
            try
            {
                var data = await Srv.GetAllUsers();
                return data
                    .Where(u => u.LockoutEnd == null)
                    .Select(UserListItemModel.Projection)
                    .ToList();

            }
            catch (Exception ex)
            {
                await Console.Out.WriteLineAsync(ex.ToString());
                throw;
            }
        }

        /// <summary>Users the caller may see on /identity/user-create (View rule). Includes hidden users.</summary>
        [HttpGet]
        public async Task<List<UserListItemModel>> GetManageableUsers()
        {
            return await Srv.GetManageableUsers(CallerEmail);
        }

        /// <summary>The caller's own user-management rules, so pages can refresh them without a new login.</summary>
        [HttpGet]
        public async Task<MyUserAccessRulesModel> GetMyUserAccessRules()
        {
            return await accessRules.GetRulesForCallerAsync(CallerEmail);
        }

        /// <summary>Every role's user-management rules (Roles page grid). Needs View on the Roles page.</summary>
        [HttpGet]
        public async Task<ActionResult<List<RoleUserAccessRulesModel>>> GetRoleUserAccessRules()
        {
            if (!(await accessRules.GetRolesPagePermissionAsync(CallerEmail)).CanView)
                return StatusCode(403, new { message = "You don't have access to the Roles page." });
            return await accessRules.GetAllRulesAsync();
        }

        [HttpGet("{UserName}")]
        public async Task<ActionResult<UserListItemModel>> GetUserByName(string UserName)
        {
            try
            {
                var data = await Srv.GetUserByName(UserName);
                if (data == null || !await accessRules.CanAsync(CallerEmail, data.RoleName, UserAccessAction.View))
                    return NotFound();
                return UserListItemModel.Projection.Compile()(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        [HttpGet("{Email}")]
        public async Task<ActionResult<UserListItemModel>> GetUserByEmail(string Email)
        {
            try
            {
                var data = await Srv.GetUserByEmail(Email);
                if (data == null || !await accessRules.CanAsync(CallerEmail, data.RoleName, UserAccessAction.View))
                    return NotFound();
                return UserListItemModel.Projection.Compile()(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        //[AllowAnonymous]
        [HttpPost]
        public async Task<Responses> CreateRole([FromBody] CreateRoleModel userrole)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.CreateRole(userrole, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }
        [HttpGet]
        public async Task<IQueryable<ApplicationRole>> GetRoles()
        {
            return await Srv.GetRoles();
        }
        [HttpPost]
        public async Task<Responses> UpdateRole(UpdateRoleModel userrole)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.UpdateRole(userrole, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }
        [HttpPost]
        public async Task<Responses> CreateUser(UserModel user)
        {
            try
            {
                var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                Responses result = await Srv.CreateUser(user, callerEmail);
                // No confirmation e-mail is sent on user creation; the account is
                // created already confirmed by IIdentityService.CreateUser.
                if (int.TryParse(result.ReturnCode, out var status) && status >= 100 && status <= 599)
                    HttpContext.Response.StatusCode = status;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                return BadRequest("Invalid confirmation request.");
            }
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            var result = await userManager.ConfirmEmailAsync(user, decodedToken);
            if (result.Succeeded)
            {
                return Ok("Email confirmed successfully.");
            }

            return BadRequest("Email confirmation failed.");
        }
        [HttpPost]
        public async Task<Responses> UpdateUser(UserModel user)
        {
            try
            {
                var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                Responses result = await Srv.UpdateUser(user, callerEmail);
                HttpContext.Response.StatusCode = Convert.ToInt32(result.ReturnCode);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

        }
        [HttpGet("{Email}")]
        [AllowAnonymous]
        public async Task<Responses> GetForgotToken(string Email)
        {
            Responses result = await Srv.ForgotPasswordToken(Email);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<Responses> ForgotPassword(ResetPasswordModel model)
        {
            Responses result = await Srv.ForgotPassword(model);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        public async Task<Responses> AdminResetPassword(AdminResetPasswordModel model)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.AdminResetPassword(model, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        public async Task<Responses> SetUserActive(SetUserActiveModel model)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.SetUserActive(model, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        public async Task<Responses> SetUserHidden([FromBody] SetUserHiddenModel model)
        {
            Responses result = await Srv.SetUserHidden(model, CallerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        // --- Session policy + force logout ---

        [HttpGet]
        public async Task<SessionPolicyModel> GetSessionPolicy()
        {
            return await Srv.GetSessionPolicy();
        }

        [HttpPost]
        public async Task<Responses> UpdateSessionPolicy([FromBody] SessionPolicyModel model)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.UpdateSessionPolicy(model, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        public async Task<Responses> ForceLogoutUser([FromBody] ForceLogoutModel model)
        {
            var callerEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.ForceLogoutUser(model, callerEmail);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [HttpPost]
        public async Task<Responses> ChangePassword(ChangePasswordModel model)
        {
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            Responses result = await Srv.ChangePassword(model, email);
            Response.StatusCode = Convert.ToInt32(result.ReturnCode);
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> GetToken(LoginModel model)
        {
            var ipAddress = UserIpBinding.GetClientIp(HttpContext);
            var macAddress = Request.Headers["X-MAC-Address"].FirstOrDefault();
            var userAgent = Request.Headers["User-Agent"].FirstOrDefault();

            var info = await Srv.GetToken(model, ipAddress, macAddress, userAgent);
            if (info == null || string.IsNullOrEmpty(info.Token))
            {
                var reason = info?.FailureReason;
                var message = reason switch
                {
                    "UserDisabled" => "Your account has been disabled. Please contact the administrator.",
                    "RoleNotFound" => "No role is assigned to this account. Please contact the administrator.",
                    UserIpBinding.DenialReason => UserIpBinding.DenialMessage,
                    _ => "Invalid email or password."
                };
                return Unauthorized(new { message, reason });
            }
            return Ok(info);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> GetRefreshToken(RefreshTokenRequestModel model)
        {
            var info = await Srv.GetRefreshToken(model, UserIpBinding.GetClientIp(HttpContext));
            if (info == null || string.IsNullOrEmpty(info.Token))
            {
                if (info?.FailureReason == UserIpBinding.DenialReason)
                    return Unauthorized(new { message = UserIpBinding.DenialMessage, reason = UserIpBinding.DenialReason });
                return Unauthorized(new { message = "Session expired. Please login again." });
            }
            return Ok(info);
        }
        protected private string GetUri()
        {
            //var request = httpContextAccessor.HttpContext.Request;
            //return $"{request.Scheme}://{request.Host}{request.Path}";
            return $"{Request.Scheme}://{Request.Host}{Request.Path}";

        }


    }
}
