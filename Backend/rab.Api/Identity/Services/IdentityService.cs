#nullable disable
using Data;
using Identity.Interfaces;
using Identity.Models;
using Identity.Services;
using Logger;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using ViewModels;


namespace Services
{

    public class IdentityService : IIdentityService
    {
        private readonly IServiceProvider serviceProvider;
        private readonly JwtSettings jwtSettings;
        private readonly ICustomLogger Logger;
        private readonly IEmailSender<ApplicationUser> emailSender;
        private readonly ApplicationDbContext _appDb;
        private readonly IUserAccessRuleService _accessRules;
        private readonly CustomLog CustomLog= new();

        public IdentityService(IServiceProvider _serviceProvider, ICustomLogger _logger, JwtSettings _jwtSettings,IEmailSender<ApplicationUser> _emailSender, ApplicationDbContext appDb, IUserAccessRuleService accessRules)
        {
            serviceProvider = _serviceProvider;
            Logger = _logger;
            jwtSettings = _jwtSettings;
            emailSender = _emailSender;
            _appDb = appDb;
            _accessRules = accessRules;
        }
        public async Task<Responses> CreateRole(CreateRoleModel userrole, string callerEmail)
        {
            Responses responses = new();
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            try
            {
                // Access to the Roles page is the only gate for role settings (incl. user management access):
                // adding a role needs the page's Create permission.
                if (!(await _accessRules.GetRolesPagePermissionAsync(callerEmail)).CanInsert)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You don't have permission to add roles.";
                    responses.Success = "Failed";
                    return responses;
                }

                var RoleManager1 = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var canSelfResetPassword = userrole.CanSelfResetPassword ?? true;

                var roleExist = await RoleManager1.RoleExistsAsync(userrole.Name);
                if (!roleExist)
                {
                    //create the roles and seed them to the database: Question 1
                    var AppRole = new ApplicationRole()
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = userrole.Name,
                        CanResetRoleIds = Array.Empty<string>(),
                        CanSelfResetPassword = canSelfResetPassword,
                    };
                    IdentityResult roleResult = await RoleManager1.CreateAsync(AppRole);
                    if (roleResult.Succeeded)
                    {
                        if (userrole.UserAccessRules != null && userrole.UserAccessRules.Count > 0)
                        {
                            var rulesRes = await _accessRules.ReplaceRulesAsync(AppRole.Id, userrole.UserAccessRules, callerEmail);
                            if (!rulesRes.IsSuccess)
                            {
                                rulesRes.Message = "Role created, but its user management access was not saved: " + rulesRes.Message;
                                return rulesRes;
                            }
                        }
                        responses.IsSuccess = true;
                        responses.ReturnCode = "200";
                        responses.Message = "Save Success";
                        responses.Success = "OK";
                        CustomLog.Message = "Role Created Successfully";
                        CustomLog.Properties = userrole;
                        Logger.Information(CustomLog);
                    }
                    else
                    {

                        responses.IsSuccess = false;
                        responses.ReturnCode = "500";
                        responses.Message = "Role Created Failed";
                        responses.Success = "Failed";
                        CustomLog.Message = "Role Created Failed";
                        CustomLog.Properties = userrole;
                        Logger.Warning(CustomLog);
                        throw new Exception(CustomLog.Message);
                    }
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = "Role already exist. Role Create Failed";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = userrole;
                    Logger.Warning(CustomLog);
                    throw new Exception(CustomLog.Message);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = "Role create failed. " + ex.ToString();
                responses.Success = "Failed";

                CustomLog.Properties = userrole;
                CustomLog.Message = responses.Message;
                Logger.Error(CustomLog);
                throw;

            }
            return responses;
        }
        public async Task<Responses> UpdateRole(UpdateRoleModel userrole, string callerEmail)
        {
            Responses responses = new();
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            try
            {
                // Access to the Roles page is the only gate for role settings (incl. user management access):
                // updating a role needs the page's Edit permission.
                if (!(await _accessRules.GetRolesPagePermissionAsync(callerEmail)).CanUpdate)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You don't have permission to update roles.";
                    responses.Success = "Failed";
                    return responses;
                }

                var RoleManager1 = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var roleExist = await RoleManager1.FindByIdAsync(userrole.Id);

                //var roleExists = await db.AspNetRoles.Where(x => x.NormalizedName == userrole.ShortName.ToUpper()).ToListAsync();
                if (roleExist != null)
                {
                    //var roleExist = roleExists.First();

                    // Rules are saved before the role is touched, so a failed rules save changes nothing.
                    if (userrole.UserAccessRules != null)
                    {
                        var rulesRes = await _accessRules.ReplaceRulesAsync(roleExist.Id, userrole.UserAccessRules, callerEmail);
                        if (!rulesRes.IsSuccess)
                        {
                            return rulesRes;
                        }
                    }
                    if (userrole.CanSelfResetPassword.HasValue)
                    {
                        roleExist.CanSelfResetPassword = userrole.CanSelfResetPassword.Value;
                    }
                    roleExist.Name = userrole.Name;
                    await RoleManager1.UpdateAsync(roleExist);

                    //db.AspNetRoles.Update(roleExist);
                    //await db.SaveChangesAsync();

                    responses.IsSuccess = true;
                    responses.ReturnCode = "200";
                    responses.Message = "Role updated successfully.";
                    responses.Success = "OK";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = userrole;
                    Logger.Information(CustomLog);

                }
                else
                {
                    responses.IsSuccess = true;
                    responses.ReturnCode = "500";
                    responses.Message = "Failed to updat role .";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = userrole;
                    Logger.Information(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = "Role updated failed. " + ex.Message;
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = userrole;
                Logger.Error(CustomLog);
                throw;
            }
            return responses;
        }

        public async Task<IQueryable<ApplicationRole>> GetRoles()
        {
            try
            {
                var RoleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var roles = RoleManager.Roles;
                await Task.Delay(0);
                return roles;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        /// <summary>
        /// CreateUser Method create new user and assign this uer to particular Role, office and organization
        /// Initially it create admin@gmail.com user with p@ssw0rd password
        /// </summary>
        /// <param name="user">user paramter is UserModel at ApplicationUser file</param>
        /// <returns>string with successful or failed</returns>
        public async Task<ApplicationUser> GetUserByName(string UserName)
        {
            CustomLog.FunctionName = this.ToString();
            CustomLog.CorrelationId = null;
            Responses responses = new();
            ApplicationUser AppUser = new();
            try
            {
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var login = await userManager.FindByNameAsync(UserName);
                
                // if (login != null)
                //{
                //    AppUser = new ()
                //    {
                //        Id = login.Id,
                //        UserName = login.UserName,
                //        FullName = login.FullName,
                //        Email = login.Email,
                //        PhoneNumber = login.PhoneNumber,
                //        RoleName = login.RoleName

                //        //OfficeCode = login.OfficeCode,
                //        //Organization = login.Organization,
                //    };
                //}
                return login;
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
           
                responses.Success = "Failed";

                responses.Message = ex.ToString();
                CustomLog.Message = responses.Message;
                CustomLog.Properties = AppUser;
                Logger.Error(CustomLog);
                throw;
            }
        }
        public async Task<ApplicationUser> GetUserByEmail(string Email)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            Responses responses = new();
            ApplicationUser AppUser = new();
            try
            {
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var login = await userManager.FindByEmailAsync(Email);
                if (login != null)
                {
                    AppUser = new ApplicationUser()
                    {
                        Id = login.Id,
                        Email = login.Email,
                        PhoneNumber = login.PhoneNumber,
                       //OfficeCode = login.OfficeCode,
                       // Organization = login.Organization,
                    };
                }
                return login;
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";

                responses.Success = "Failed";

                responses.Message = ex.ToString();
                CustomLog.Message = responses.Message;
                CustomLog.Properties = AppUser;
                Logger.Error(CustomLog);
                throw;
            }
        }
        public async Task<IQueryable<ApplicationUser>> GetAllUsers()
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            Responses responses = new();
            ///ApplicationUser AppUser = new();
            try
            {
                await Task.Delay(100);
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var logins =  userManager.Users;               
                return logins.AsQueryable();                
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";

                responses.Success = "Failed";

                responses.Message = ex.ToString();
                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
                throw;
            }
        }

        /// <summary>
        /// Users the caller may see on /identity/user-create (View rule), as a safe projection.
        /// Hidden users are included — the page splits them into the normal and "Hidden users" views.
        /// </summary>
        public async Task<List<UserListItemModel>> GetManageableUsers(string callerEmail)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var viewableRoleNames = await _accessRules.GetRoleNamesWithAsync(callerEmail, UserAccessAction.View);

            var query = userManager.Users;
            if (viewableRoleNames != null)
            {
                if (viewableRoleNames.Count == 0) return new List<UserListItemModel>();
                var names = viewableRoleNames.ToList();
                query = query.Where(u => names.Contains(u.RoleName));
            }
            return await query.Select(UserListItemModel.Projection).ToListAsync();
        }

        public async Task<Responses> CreateUser(UserModel user, string callerEmail)
        {
            if (user == null)
                return null;

            if (!UserIpBinding.TryNormalize(user.IpAddress, out var normalizedIp))
                return InvalidIpAddress();

            var callerId = serviceProvider.GetService<rab.Models.OrganizationDataScope>()?.UserId;
            if (user.OrganizationMode != null || user.OrganizationIds != null || callerId != null)
            {
                var error = await serviceProvider.GetRequiredService<rab.Api.Services.OrganizationScopeService>()
                    .ValidateAsync(user.OrganizationMode ?? "all", user.OrganizationIds ?? [], null, callerId);
                if (error != null) return OrganizationError(error);
            }

            CustomLog.FunctionName = this.ToString();
            CustomLog.CorrelationId = null;
            Responses responses = new();

            // Permission gate: caller needs Create on the role being assigned.
            {
                if (!await _accessRules.CanAsync(callerEmail, user.RoleName, UserAccessAction.Create))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You are not allowed to create users with this role.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, attemptedRole = user.RoleName };
                    Logger.Warning(CustomLog);
                    return responses;
                }
            }

            if (string.IsNullOrEmpty(user.Email))
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "5001";
                responses.Success = "Failed";

                responses.Message = "Invalid e-mail Address";
                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Warning(CustomLog);
                throw new Exception(CustomLog.Message);
            }

            string email = user.Email;
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            Match match = regex.Match(email);

            if (!match.Success)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "5002";
                responses.Message = "Invalid format e-mail address";
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Warning(CustomLog);
                throw new Exception(CustomLog.Message);
            }

            regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,20}$");
            match = regex.Match(user.Password);
            if (!match.Success)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "5005";
                responses.Message = "Complex password required with at least 6 characters, 1 upper, 1 lower, 1 number and 1 symbol";
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Warning(CustomLog);
                throw new Exception(CustomLog.Message);
            }

            try
            {
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                // E-mail and phone must both be unique across all users (disabled / hidden included).
                var invalidContact = await ValidateContactAsync(userManager, user.Email, user.PhoneNumber, null);
                if (invalidContact != null)
                {
                    CustomLog.Message = invalidContact.Message;
                    CustomLog.Properties = new { callerEmail, user.Email, user.PhoneNumber };
                    Logger.Warning(CustomLog);
                    return invalidContact;
                }

                var login = await userManager.FindByEmailAsync(user.Email);
                if (login == null)
                {
                    ApplicationUser appUser = new()
                    {
                        Id = Guid.NewGuid().ToString(),
                        PhoneNumber = CleanPhone(user.PhoneNumber),
                        IpAddress = normalizedIp,
                        Email = user.Email,
                        UserName = string.IsNullOrWhiteSpace(user.UserName) ? user.Email : user.UserName.Trim(),
                        RoleName = user.RoleName,
                        // No confirmation e-mail is sent on creation, so the account is
                        // confirmed up-front (SignIn.RequireConfirmedEmail is enabled).
                        EmailConfirmed = true
                    };
                    if (user.OrganizationMode == "specific")
                        foreach (var id in user.OrganizationIds.Distinct())
                            appUser.OrganizationAccesses.Add(rab.Api.Services.OrganizationScopeService.NewGrant(appUser.Id, id, callerEmail));
                    IdentityResult res1 = await userManager.CreateAsync(appUser, user.Password);

                    if (res1.Succeeded)
                    {
                        IdentityResult res2 = await userManager.AddToRoleAsync(appUser, user.RoleName);
                        if (res2.Succeeded)
                        {
                            responses.IsSuccess = true;
                            responses.ReturnCode = "200";
                            responses.Message = "Save Success";
                            responses.UserId = appUser.Id;
                            responses.Success = "OK";

                            CustomLog.Message = responses.Message;
                            CustomLog.Properties = user;
                            Logger.Information(CustomLog);
                        }
                        else
                        {
                            responses.IsSuccess = false;
                            responses.ReturnCode = "5006";
                            responses.Message = "User not added to the Group. Group assign failed";

                            CustomLog.Message = responses.Message;
                            CustomLog.Properties = user;
                            Logger.Warning(CustomLog);
                            throw new Exception(CustomLog.Message);
                        }
                    }
                    else
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "5007";
                        responses.Message = "User Creation Failed";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = user;
                        Logger.Warning(CustomLog);
                        throw new Exception(CustomLog.Message);
                    }
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5008";
                    responses.Message = "User already Exists. Create failed";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = user;
                    Logger.Warning(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Success = "Failed";

                responses.Message = ex.ToString();
                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Error(CustomLog);
                throw;
            }
            return responses;
        }
        // True when the configured relay can actually deliver to this address.
        // An empty SmtpSettings:DeliverableDomains means "no restriction" - clearing the list
        // is all that is needed once RAB permits outbound relay.
        private static bool IsDeliverableAddress(string email)
        {
            var domains = GlobalVar.SmtpDeliverableDomains;
            if (domains == null || domains.Length == 0)
            {
                return true;
            }

            var at = email.LastIndexOf('@');
            if (at < 0 || at == email.Length - 1)
            {
                return false;
            }

            var domain = email[(at + 1)..];
            return domains.Any(d => string.Equals(d, domain, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Responses> ForgotPasswordToken(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));
            }
            Responses responses = new();

            // Deliverability gate. The RAB relay refuses external recipients with
            // "554 Relay rejected for policy reasons", so a reset mail to any other domain is
            // accepted by us and then dropped - the user would be told to check an inbox that
            // never receives anything. Refuse up front with a message they can act on.
            //
            // Checked BEFORE the account lookup on purpose: the reply describes the address the
            // caller typed, not any account, so it reveals nothing an attacker could enumerate.
            if (!IsDeliverableAddress(email))
            {
                var allowed = string.Join(", ", GlobalVar.SmtpDeliverableDomains.Select(d => "@" + d));
                responses.IsSuccess = false;
                responses.ReturnCode = "200"; // keep HTTP 200 so the client treats it as a normal response and shows the message
                responses.Message = $"Password reset links can only be sent to an official {allowed} address. Please contact your administrator to reset your password.";
                responses.Success = "Failed";
                return responses;
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            ApplicationUser AppUser = await userManager.FindByEmailAsync(email);
            if (AppUser == null)
            {
                responses.IsSuccess = true;
                responses.ReturnCode = "200";
                responses.Message = "If an account exists with this email, you will receive reset instructions.";
                responses.Success = "Successful";
                return responses;
            }

            // Self-service reset gate: if the user's role disallows it, refuse with a clear message.
            if (!await IsSelfResetAllowedForUser(roleManager, AppUser))
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "200"; // keep HTTP 200 so the client treats it as a normal response and shows the message
                responses.Message = "Your account doesn't allow self-service password reset. Please contact your administrator to reset your password.";
                responses.Success = "Failed";
                return responses;
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(AppUser);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            try
            {
                await emailSender.SendPasswordResetCodeAsync(AppUser, email, encodedToken);
            }
            catch (Exception ex)
            {
                // A relay failure previously escaped as an unhandled 500 whose detail went only
                // to Console.WriteLine - invisible under IIS. Record it where Serilog can see it
                // (wwwroot/log/log-*.txt) and return something the caller can act on.
                CustomLog.FunctionName = ToString();
                CustomLog.CorrelationId = null;
                CustomLog.Message = $"Password reset email to '{email}' could not be sent: {ex.Message}";
                CustomLog.Properties = ex.ToString();
                Logger.Error(CustomLog);

                responses.IsSuccess = false;
                responses.ReturnCode = "200"; // keep HTTP 200 so the client shows the message instead of a generic failure
                responses.Message = "We could not send the reset email right now. Please contact your administrator.";
                responses.Success = "Failed";
                return responses;
            }

            responses.IsSuccess = true;
            responses.ReturnCode = "200";
            responses.Message = "If an account exists with this email, you will receive reset instructions.";
            responses.Success = "Successful";

            return responses;
        }
        public async Task<Responses> ForgotPassword(ResetPasswordModel model)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            Responses responses = new();
            try
            {
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                ApplicationUser AppUser = new();
                AppUser = await userManager.FindByEmailAsync(model.Email);
                if (AppUser != null)
                {
                    // Defense in depth: even if the caller has a valid token, refuse if role disallows self-reset.
                    if (!await IsSelfResetAllowedForUser(roleManager, AppUser))
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "403";
                        responses.Message = "Your account doesn't allow self-service password reset. Please contact your administrator.";
                        responses.Success = "Failed";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = new { model.Email };
                        Logger.Warning(CustomLog);
                        return responses;
                    }

                    var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.ResetPasswordToken));
                    IdentityResult res1 = await userManager.ResetPasswordAsync(AppUser, decodedToken, model.NewPassword);

                    if (res1.Succeeded)
                    {
                        responses.IsSuccess = true;
                        responses.ReturnCode = "200";
                        responses.Message = "Save Success";
                        responses.Success = "Successful";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Information(CustomLog);
                    }
                    else
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "500";
                        responses.Message = "Reset Password Failed";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Warning(CustomLog);
                        throw new Exception(CustomLog.Message);
                    }
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = "User not Exists. Password changed failed";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                    throw new Exception(CustomLog.Message);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.ToString();
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
            }
            return responses;
        }
        public async Task<Responses> AdminResetPassword(AdminResetPasswordModel model, string callerEmail)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            Responses responses = new();
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5001";
                    responses.Message = "Email and new password are required.";
                    responses.Success = "Failed";
                    return responses;
                }

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

                var appUser = await userManager.FindByEmailAsync(model.Email);
                if (appUser == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5000";
                    responses.Message = "User not found.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (IsSameAccount(callerEmail, appUser))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You can't reset your own password here. Use Change Password instead.";
                    responses.Success = "Failed";
                    return responses;
                }

                // Permission gate: caller needs ResetPassword on the target's role.
                if (!await _accessRules.CanAsync(callerEmail, appUser.RoleName, UserAccessAction.ResetPassword))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You are not allowed to reset this user's password.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = model.Email };
                    Logger.Warning(CustomLog);
                    return responses;
                }

                var token = await userManager.GeneratePasswordResetTokenAsync(appUser);
                var result = await userManager.ResetPasswordAsync(appUser, token, model.NewPassword);
                if (result.Succeeded)
                {
                    responses.IsSuccess = true;
                    responses.ReturnCode = "200";
                    responses.Message = "Password reset successfully.";
                    responses.Success = "Successful";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { model.Email };
                    Logger.Information(CustomLog);
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = string.Join("; ", result.Errors.Select(e => e.Description));
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { model.Email };
                    Logger.Warning(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.Message;
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
            }
            return responses;
        }

        /// <summary>True when the target account is the caller's own (self-disable / self-reset / self-logout are blocked).</summary>
        private static bool IsSameAccount(string callerEmail, ApplicationUser target) =>
            !string.IsNullOrWhiteSpace(callerEmail) && target != null &&
            string.Equals(callerEmail.Trim(), target.Email?.Trim(), StringComparison.OrdinalIgnoreCase);

        private static readonly Regex EmailFormat = new(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
        private static readonly Regex PhoneFormat = new(@"^\+?\d{10,15}$");

        /// <summary>Resolves the target of an admin action by id first, then by e-mail (legacy callers).</summary>
        private static async Task<ApplicationUser> FindTargetUserAsync(
            UserManager<ApplicationUser> userManager, string userId, string email)
        {
            if (!string.IsNullOrWhiteSpace(userId))
                return await userManager.FindByIdAsync(userId.Trim());
            if (!string.IsNullOrWhiteSpace(email))
                return await userManager.FindByEmailAsync(email.Trim());
            return null;
        }

        /// <summary>Stored form of a phone number: trimmed, without spaces, dashes or brackets.</summary>
        private static string CleanPhone(string phone) =>
            string.IsNullOrWhiteSpace(phone) ? null : Regex.Replace(phone.Trim(), @"[\s\-\(\)]", "");

        /// <summary>
        /// Comparison key for phone uniqueness: digits only, with the Bangladesh country code folded
        /// so "+8801712345678" and "01712345678" count as the same number. Mirrors normalizePhone in the UI.
        /// </summary>
        private static string PhoneKey(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return null;
            var digits = Regex.Replace(phone, @"\D", "");
            if (digits.Length == 13 && digits.StartsWith("880")) digits = "0" + digits[3..];
            return digits.Length == 0 ? null : digits;
        }

        /// <summary>
        /// Validates a required, unique e-mail + phone pair. Uniqueness is checked against every other user,
        /// including disabled and hidden ones. Returns null when valid, otherwise the failure response.
        /// </summary>
        private async Task<Responses> ValidateContactAsync(
            UserManager<ApplicationUser> userManager, string email, string phone, string excludeUserId)
        {
            static Responses Fail(string code, string message) =>
                new() { IsSuccess = false, ReturnCode = code, Message = message, Success = "Failed" };

            if (string.IsNullOrWhiteSpace(email))
                return Fail("400", "Email is required.");
            if (!EmailFormat.IsMatch(email.Trim()))
                return Fail("400", "Invalid format e-mail address.");
            var cleanPhone = CleanPhone(phone);
            if (string.IsNullOrEmpty(cleanPhone))
                return Fail("400", "Phone number is required.");
            if (!PhoneFormat.IsMatch(cleanPhone))
                return Fail("400", "Invalid phone number. Use 10-15 digits, optionally starting with +.");

            var normalizedEmail = userManager.NormalizeEmail(email.Trim());
            var emailTaken = await _appDb.Users.AsNoTracking()
                .AnyAsync(u => u.NormalizedEmail == normalizedEmail && u.Id != excludeUserId);
            if (emailTaken)
                return Fail("409", "This email is already used by another user.");

            // Stored phone numbers are not normalised consistently, so compare the keys in memory.
            var key = PhoneKey(cleanPhone);
            var phones = await _appDb.Users.AsNoTracking()
                .Where(u => u.PhoneNumber != null && u.PhoneNumber != "" && u.Id != excludeUserId)
                .Select(u => u.PhoneNumber)
                .ToListAsync();
            if (phones.Any(p => PhoneKey(p) == key))
                return Fail("409", "This phone number is already used by another user.");

            return null;
        }

        /// <summary>
        /// True when the user's role permits the self-service "Forgot Password" flow.
        /// Defaults to allow when the role can't be resolved (matches the role's own default).
        /// </summary>
        private async Task<bool> IsSelfResetAllowedForUser(
            RoleManager<ApplicationRole> roleManager,
            ApplicationUser user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.RoleName)) return true;
            var role = await roleManager.FindByNameAsync(user.RoleName);
            if (role == null) return true;
            return role.CanSelfResetPassword;
        }

        public async Task<Responses> SetUserActive(SetUserActiveModel model, string callerEmail)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            Responses responses = new();
            try
            {
                if (model == null || (string.IsNullOrWhiteSpace(model.UserId) && string.IsNullOrWhiteSpace(model.Email)))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "400";
                    responses.Message = "User id or email is required.";
                    responses.Success = "Failed";
                    return responses;
                }

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var appUser = await FindTargetUserAsync(userManager, model.UserId, model.Email);
                if (appUser == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "404";
                    responses.Message = "User not found.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (IsSameAccount(callerEmail, appUser))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = model.IsActive
                        ? "You can't enable your own account."
                        : "You can't disable your own account.";
                    responses.Success = "Failed";
                    return responses;
                }

                // Permission gate: caller needs Disable on the target's role (covers enable too).
                if (!await _accessRules.CanAsync(callerEmail, appUser.RoleName, UserAccessAction.Disable))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = model.IsActive
                        ? "You are not allowed to enable this user."
                        : "You are not allowed to disable this user.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = appUser.Id };
                    Logger.Warning(CustomLog);
                    return responses;
                }

                // Enabling needs a unique e-mail + phone (the account may have had them cleared on disable).
                if (model.IsActive)
                {
                    var invalid = await ValidateContactAsync(userManager, model.NewEmail, model.NewPhoneNumber, appUser.Id);
                    if (invalid != null) return invalid;
                }

                if (!appUser.LockoutEnabled)
                {
                    appUser.LockoutEnabled = true;
                }

                // Enabling always unhides; disabling hides only when asked. SetLockoutEndDateAsync saves the
                // whole user, so these flags and the contact changes persist in the same update.
                var previousContact = new { appUser.Email, appUser.PhoneNumber };
                if (model.IsActive)
                {
                    appUser.IsHidden = false;
                    appUser.HiddenAt = null;
                    appUser.HiddenBy = null;

                    var newEmail = model.NewEmail.Trim();
                    if (!string.Equals(appUser.Email, newEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        appUser.Email = newEmail;
                        appUser.NormalizedEmail = userManager.NormalizeEmail(newEmail);
                    }
                    // Admin-set address, same as CreateUser (SignIn.RequireConfirmedEmail is enabled).
                    appUser.EmailConfirmed = true;
                    var newPhone = CleanPhone(model.NewPhoneNumber);
                    if (appUser.PhoneNumber != newPhone)
                    {
                        appUser.PhoneNumber = newPhone;
                        appUser.PhoneNumberConfirmed = false;
                    }
                }
                else
                {
                    if (model.Hide)
                    {
                        appUser.IsHidden = true;
                        appUser.HiddenAt = DateTime.UtcNow;
                        appUser.HiddenBy = callerEmail;
                    }
                    if (model.ClearContact)
                    {
                        appUser.Email = null;
                        appUser.NormalizedEmail = null;
                        appUser.EmailConfirmed = false;
                        appUser.PhoneNumber = null;
                        appUser.PhoneNumberConfirmed = false;
                    }
                }

                var lockoutEnd = model.IsActive ? (DateTimeOffset?)null : DateTimeOffset.MaxValue;
                var result = await userManager.SetLockoutEndDateAsync(appUser, lockoutEnd);
                if (result.Succeeded)
                {
                    responses.IsSuccess = true;
                    responses.ReturnCode = "200";
                    responses.Message = model.IsActive
                        ? "User enabled."
                        : (model.Hide ? "User disabled and hidden." : "User disabled.")
                          + (model.ClearContact ? " Email and phone number cleared." : "");
                    responses.Success = "Successful";

                    // Log the old contact so a cleared e-mail / phone can be traced back.
                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new
                    {
                        callerEmail, targetUserId = appUser.Id, model.IsActive, model.Hide, model.ClearContact,
                        previousEmail = previousContact.Email, previousPhone = previousContact.PhoneNumber,
                        newEmail = appUser.Email, newPhone = appUser.PhoneNumber
                    };
                    Logger.Information(CustomLog);
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = string.Join("; ", result.Errors.Select(e => e.Description));
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { targetUserId = appUser.Id, model.IsActive };
                    Logger.Warning(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.Message;
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
            }
            return responses;
        }

        /// <summary>
        /// Hides or unhides a user in the /identity/user-create list without changing their lock.
        /// Only disabled users can be hidden. Needs the Disable action on the target's role.
        /// </summary>
        public async Task<Responses> SetUserHidden(SetUserHiddenModel model, string callerEmail)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            Responses responses = new();
            try
            {
                if (model == null || (string.IsNullOrWhiteSpace(model.UserId) && string.IsNullOrWhiteSpace(model.Email)))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "400";
                    responses.Message = "User id or email is required.";
                    responses.Success = "Failed";
                    return responses;
                }

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var appUser = await FindTargetUserAsync(userManager, model.UserId, model.Email);
                if (appUser == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "404";
                    responses.Message = "User not found.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (IsSameAccount(callerEmail, appUser))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You can't hide or unhide your own account.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (!await _accessRules.CanAsync(callerEmail, appUser.RoleName, UserAccessAction.Disable))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You are not allowed to hide or unhide this user.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = appUser.Id };
                    Logger.Warning(CustomLog);
                    return responses;
                }

                var isActive = !(appUser.LockoutEnd.HasValue && appUser.LockoutEnd.Value > DateTimeOffset.UtcNow);
                if (model.IsHidden && isActive)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "400";
                    responses.Message = "Only disabled users can be hidden.";
                    responses.Success = "Failed";
                    return responses;
                }

                appUser.IsHidden = model.IsHidden;
                appUser.HiddenAt = model.IsHidden ? DateTime.UtcNow : null;
                appUser.HiddenBy = model.IsHidden ? callerEmail : null;

                var result = await userManager.UpdateAsync(appUser);
                if (result.Succeeded)
                {
                    responses.IsSuccess = true;
                    responses.ReturnCode = "200";
                    responses.Message = model.IsHidden ? "User hidden." : "User unhidden.";
                    responses.Success = "Successful";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = appUser.Id, model.IsHidden };
                    Logger.Information(CustomLog);
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = string.Join("; ", result.Errors.Select(e => e.Description));
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { targetUserId = appUser.Id, model.IsHidden };
                    Logger.Warning(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.Message;
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
            }
            return responses;
        }

        // ---------------- Session policy + force logout ----------------

        /// <summary>Returns the singleton session policy row, creating it with defaults on first read.</summary>
        public async Task<SessionPolicyModel> GetSessionPolicy()
        {
            var row = await _appDb.SessionPolicies.FindAsync(1);
            if (row == null)
            {
                row = new SessionPolicy { Id = 1, IdleTimeoutMinutes = 10, LogoutOnBrowserClose = false };
                _appDb.SessionPolicies.Add(row);
                await _appDb.SaveChangesAsync();
            }
            return new SessionPolicyModel
            {
                IdleTimeoutMinutes = row.IdleTimeoutMinutes,
                LogoutOnBrowserClose = row.LogoutOnBrowserClose
            };
        }

        /// <summary>Updates the singleton session policy. Restricted to callers whose role has full ["*"] access.</summary>
        public async Task<Responses> UpdateSessionPolicy(SessionPolicyModel model, string callerEmail)
        {
            CustomLog.FunctionName = ToString();
            Responses responses = new();
            try
            {
                if (model == null || model.IdleTimeoutMinutes < 1 || model.IdleTimeoutMinutes > 1440)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5001";
                    responses.Message = "IdleTimeoutMinutes must be between 1 and 1440.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (!await _accessRules.HasFullAccessAsync(callerEmail))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "Only full-access administrators may modify the session policy.";
                    responses.Success = "Failed";
                    return responses;
                }

                var row = await _appDb.SessionPolicies.FindAsync(1);
                if (row == null)
                {
                    row = new SessionPolicy { Id = 1 };
                    _appDb.SessionPolicies.Add(row);
                }
                row.IdleTimeoutMinutes = model.IdleTimeoutMinutes;
                row.LogoutOnBrowserClose = model.LogoutOnBrowserClose;
                await _appDb.SaveChangesAsync();

                responses.IsSuccess = true;
                responses.ReturnCode = "200";
                responses.Message = "Session policy updated.";
                responses.Success = "Successful";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = new { callerEmail, model.IdleTimeoutMinutes, model.LogoutOnBrowserClose };
                Logger.Information(CustomLog);
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.Message;
                responses.Success = "Failed";
                CustomLog.Message = responses.Message;
                Logger.Error(CustomLog);
            }
            return responses;
        }

        /// <summary>
        /// Forcibly logs out all of <paramref name="model"/>.Email's active sessions by rotating their SecurityStamp.
        /// Caller must be allowed to manage the target's role (same gate as the other user-mgmt actions).
        /// </summary>
        public async Task<Responses> ForceLogoutUser(ForceLogoutModel model, string callerEmail)
        {
            CustomLog.FunctionName = ToString();
            Responses responses = new();
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5001";
                    responses.Message = "Email is required.";
                    responses.Success = "Failed";
                    return responses;
                }

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var target = await userManager.FindByEmailAsync(model.Email);
                if (target == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5000";
                    responses.Message = "User not found.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (IsSameAccount(callerEmail, target))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You can't force-logout your own account. Use Logout instead.";
                    responses.Success = "Failed";
                    return responses;
                }

                if (!await _accessRules.CanAsync(callerEmail, target.RoleName, UserAccessAction.ForceLogout))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You are not allowed to force-logout this user.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = model.Email };
                    Logger.Warning(CustomLog);
                    return responses;
                }

                // Rotating the security stamp invalidates every JWT we've issued for this user — the
                // OnTokenValidated handler in Program.cs compares the claim against this value on every request.
                var result = await userManager.UpdateSecurityStampAsync(target);
                if (!result.Succeeded)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "500";
                    responses.Message = string.Join("; ", result.Errors.Select(e => e.Description));
                    responses.Success = "Failed";
                    return responses;
                }

                responses.IsSuccess = true;
                responses.ReturnCode = "200";
                responses.Message = "User has been force-logged-out from all devices.";
                responses.Success = "Successful";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = new { callerEmail, target = model.Email };
                Logger.Information(CustomLog);
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = ex.Message;
                responses.Success = "Failed";
                CustomLog.Message = responses.Message;
                Logger.Error(CustomLog);
            }
            return responses;
        }

        public async Task<Responses> ChangePassword(ChangePasswordModel user, string email)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            Responses responses = new();
            try
            {

                if (!string.IsNullOrEmpty(user.ConfirmPassword) && user.NewPassword != user.ConfirmPassword)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "400";
                    responses.Message = "New Password and Confirm Password do not match";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                    return responses;
                }

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                ApplicationUser AppUser = await userManager.FindByEmailAsync(email);
                if (AppUser != null)
                {
                    bool isCurrentPasswordValid = await userManager.CheckPasswordAsync(AppUser, user.OldPassword);
                    if (!isCurrentPasswordValid)
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "400";
                        responses.Message = "Current Password is not correct";
                        responses.Success = "Failed";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Warning(CustomLog);
                        return responses;
                    }

                    IdentityResult res1 = await userManager.ChangePasswordAsync(AppUser, user.OldPassword, user.NewPassword);

                    if (res1.Succeeded)
                    {
                        responses.IsSuccess = true;
                        responses.ReturnCode = "200";
                        responses.Message = "Save Success";
                        responses.Success = "Successful";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Information(CustomLog);
                    }
                    else
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "400";
                        responses.Message = string.Join("; ", res1.Errors.Select(e => e.Description));
                        responses.Success = "Failed";

                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Warning(CustomLog);
                    }
                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "400";
                    responses.Message = "User not Exists. Password changed failed";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                }
            }
            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Message = "An unexpected error occurred while changing password";
                responses.Success = "Failed";

                CustomLog.Message = ex.ToString();
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
            }
            return responses;
        }
        public async Task<Responses> UpdateUser(UserModel user, string callerEmail)
        {
            if (user == null || !UserIpBinding.TryNormalize(user.IpAddress, out var normalizedIp))
                return InvalidIpAddress();
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;

            Responses responses = new Responses();

            if (string.IsNullOrEmpty(user.Email))
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "5001";
                //responses.ReturnId = 5001;
                responses.Message = "Invalid e-mail Address";
                responses.Success = "Failed";

                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Warning(CustomLog);
                throw new Exception(CustomLog.Message);
                //return responses;
            }

            string email = user.Email;
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            Match match = regex.Match(email);

            if (!match.Success)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "5002";
                responses.Success = "Failed";

                responses.Message = "Invalid format e-mail address";
                CustomLog.Message = responses.Message;
                CustomLog.Properties = user;
                Logger.Warning(CustomLog);
                throw new Exception(CustomLog.Message);
                //return responses;
            }

            try
            {

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();


                ApplicationUser AppUser = null;
                if (!string.IsNullOrWhiteSpace(user.UserName))
                {
                    AppUser = await userManager.FindByNameAsync(user.UserName.Trim());
                }
                AppUser ??= await userManager.FindByEmailAsync(user.Email);

                if (AppUser == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5000";
                    responses.Success = "Failed";

                    responses.Message = "User does not found to update";
                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                    return responses;
                }

                // Permission gate: Edit on the user's current role; moving them to a different role also
                // needs Create on the new role (putting someone into a role = creating a user there), so a
                // lower-tier admin can't escalate users into a role they don't manage.
                var roleChanged = !string.Equals(AppUser.RoleName?.Trim(), user.RoleName?.Trim(), StringComparison.OrdinalIgnoreCase);
                if (!await _accessRules.CanAsync(callerEmail, AppUser.RoleName, UserAccessAction.Edit)
                    || (roleChanged && !await _accessRules.CanAsync(callerEmail, user.RoleName, UserAccessAction.Create)))
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "403";
                    responses.Message = "You are not allowed to update this user.";
                    responses.Success = "Failed";

                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = new { callerEmail, target = user.Email, currentRole = AppUser.RoleName, newRole = user.RoleName };
                    Logger.Warning(CustomLog);
                    return responses;
                }

                var AppRole = await roleManager.FindByNameAsync(user.RoleName);
                if (AppRole == null)
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5000";
                    responses.Success = "Failed";

                    responses.Message = "User Role does not found to update";
                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                    return responses;
                }

                // E-mail and phone must both be unique across all other users (disabled / hidden included).
                var invalidContact = await ValidateContactAsync(userManager, user.Email, user.PhoneNumber, AppUser.Id);
                if (invalidContact != null)
                {
                    CustomLog.Message = invalidContact.Message;
                    CustomLog.Properties = new { callerEmail, targetUserId = AppUser.Id, user.Email, user.PhoneNumber };
                    Logger.Warning(CustomLog);
                    return invalidContact;
                }

                var organizationChange = user.OrganizationMode != null || user.OrganizationIds != null;
                var organizationService = organizationChange
                    ? serviceProvider.GetRequiredService<rab.Api.Services.OrganizationScopeService>() : null;
                if (organizationChange)
                {
                    var error = await organizationService.ValidateAsync(user.OrganizationMode, user.OrganizationIds, AppUser.Id,
                        serviceProvider.GetService<rab.Models.OrganizationDataScope>()?.UserId);
                    if (error != null) return OrganizationError(error);
                }

                if (!string.Equals(AppUser.Email, user.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var setEmailRes = await userManager.SetEmailAsync(AppUser, user.Email);
                    if (!setEmailRes.Succeeded)
                    {
                        responses.IsSuccess = false;
                        responses.ReturnCode = "5009";
                        responses.Success = "Failed";
                        responses.Message = string.Join("; ", setEmailRes.Errors.Select(e => e.Description));
                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Warning(CustomLog);
                        return responses;
                    }
                }
                AppUser.PhoneNumber = CleanPhone(user.PhoneNumber);
                AppUser.RoleName = user.RoleName;
                if (user.IpAddressSpecified) AppUser.IpAddress = normalizedIp;
                if (organizationChange)
                    await organizationService.StageAsync(AppUser, user.OrganizationMode, user.OrganizationIds, callerEmail);

                IdentityResult res1 = await userManager.UpdateAsync(AppUser);
                if (res1.Succeeded)
                {
                    serviceProvider.GetRequiredService<UserIpConnections>().DisconnectDisallowed(AppUser.Id, AppUser.IpAddress);
                    if (organizationChange) organizationService.ScopeChanged(AppUser.Id);
                    var isInRole = await userManager.IsInRoleAsync(AppUser, AppRole.Name);
                    if (!isInRole)
                    {
                        var currentRoles = await userManager.GetRolesAsync(AppUser);
                        var rolesToRemove = currentRoles
                            .Where(r => !string.Equals(r, AppRole.Name, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                        if (rolesToRemove.Count > 0)
                        {
                            var removeRes = await userManager.RemoveFromRolesAsync(AppUser, rolesToRemove);
                            if (!removeRes.Succeeded)
                            {
                                responses.IsSuccess = false;
                                responses.ReturnCode = "5007";
                                responses.Success = "Failed";
                                responses.Message = "Failed to remove existing role(s) from user.";
                                CustomLog.Message = responses.Message;
                                CustomLog.Properties = null;
                                Logger.Warning(CustomLog);
                                throw new Exception(CustomLog.Message);
                            }
                        }

                        IdentityResult res2 = await userManager.AddToRoleAsync(AppUser, AppRole.Name);
                        if (res2.Succeeded)
                        {
                            responses.IsSuccess = true;
                            responses.ReturnCode = "200";
                            responses.Success = "OK";

                            responses.Message = "Update Ueser Successfully";
                            CustomLog.Message = responses.Message;
                            CustomLog.Properties = null;
                            Logger.Information(CustomLog);
                        }
                        else
                        {
                            responses.IsSuccess = false;
                            responses.ReturnCode = "5007";
                            responses.Success = "Failed";

                            responses.Message = "User not added to the Organization. Organization assign failed";
                            CustomLog.Message = responses.Message;
                            CustomLog.Properties = null;
                            Logger.Warning(CustomLog);
                            throw new Exception(CustomLog.Message);
                        }
                    }
                    else
                    {
                        responses.IsSuccess = true;
                        responses.ReturnCode = "200";
                        responses.Success = "OK";

                        responses.Message = "Update Ueser Successfully";
                        CustomLog.Message = responses.Message;
                        CustomLog.Properties = null;
                        Logger.Information(CustomLog);
                    }

                }
                else
                {
                    responses.IsSuccess = false;
                    responses.ReturnCode = "5008";
                    responses.Success = "Failed";

                    responses.Message = "update user failed";
                    CustomLog.Message = responses.Message;
                    CustomLog.Properties = null;
                    Logger.Warning(CustomLog);
                    throw new Exception(CustomLog.Message);
                }
            }

            catch (Exception ex)
            {
                responses.IsSuccess = false;
                responses.ReturnCode = "500";
                responses.Success = "Failed";

                responses.Message = ex.Message;
                CustomLog.Message = responses.Message;
                CustomLog.Properties = null;
                Logger.Error(CustomLog);
                throw;
            }
            return responses;
        }

        public async Task<UserTokens> GetToken(LoginModel model, string ipAddress = null, string macAddress = null, string userAgent = null)
        {
            if (model == null)
                return null;

            ipAddress ??= UserIpBinding.GetClientIp(serviceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext);

            var tok = new UserTokens();
            var token = new UserTokens();
            Console.WriteLine("GetToken called");
            Console.WriteLine("TokenLive: " + GlobalVar.TokenLive);
            Console.WriteLine("RefreshTokenLive: " + GlobalVar.RefreshTokenLive);
            try
            {
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

                var identifier = model.Email?.Trim();
                ApplicationUser user = null;
                if (!string.IsNullOrEmpty(identifier))
                {
                    user = await userManager.FindByEmailAsync(identifier)
                           ?? await userManager.FindByNameAsync(identifier);
                }

                if (user == null)
                {
                    await RecordLoginAudit(identifier, false, "UserNotFound", null, ipAddress, macAddress, userAgent);
                    token.FailureReason = "InvalidCredentials";
                    return token;
                }

                if (!await userManager.CheckPasswordAsync(user, model.Password))
                {
                    await RecordLoginAudit(identifier, false, "InvalidPassword", user.Id, ipAddress, macAddress, userAgent);
                    token.FailureReason = "InvalidCredentials";
                    return token;
                }

                if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
                {
                    await RecordLoginAudit(identifier, false, "UserDisabled", user.Id, ipAddress, macAddress, userAgent);
                    token.FailureReason = "UserDisabled";
                    return token;
                }

                var role = await roleManager.FindByNameAsync(user.RoleName);
                if (role == null)
                {
                    await RecordLoginAudit(identifier, false, "RoleNotFound", user.Id, ipAddress, macAddress, userAgent);
                    token.FailureReason = "RoleNotFound";
                    return token;
                }

                if (!UserIpBinding.IsAllowed(user.IpAddress, ipAddress))
                {
                    await RecordLoginAudit(identifier, false, UserIpBinding.DenialReason, user.Id, ipAddress, macAddress, userAgent);
                    token.FailureReason = UserIpBinding.DenialReason;
                    return token;
                }

                var guid = Guid.NewGuid();
                tok.RoleId = role.Id;
                tok.RoleName = role.Name;
                var accessRules = await _accessRules.GetRulesForCallerAsync(user.Email);
                tok.UserAccessRules = accessRules.Rules;
                tok.HasFullUserAccess = accessRules.HasFullUserAccess;
                tok.SecurityStamp = await userManager.GetSecurityStampAsync(user);
                tok.Id = guid;
                tok.UserName = user.UserName;
                tok.UserId = user.Id;
                tok.EmailId = user.Email;
                tok.ExpiredTime = DateTime.UtcNow.AddMinutes(Convert.ToInt32(GlobalVar.TokenLive));
                tok.Validity = TimeSpan.FromMinutes(Convert.ToInt32(GlobalVar.TokenLive));
                token = JwtHelpers.GenTokenkey(tok, jwtSettings);

                await RecordLoginAudit(identifier, true, null, user.Id, ipAddress, macAddress, userAgent);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return token;
        }

        private async Task RecordLoginAudit(string email, bool isSuccess, string failureReason, string userId, string ipAddress, string macAddress, string userAgent)
        {
            try
            {
                var audit = new LoginAudit
                {
                    AttemptedEmail = email ?? "",
                    AttemptedAt = DateTime.UtcNow,
                    IsSuccess = isSuccess,
                    FailureReason = failureReason,
                    UserId = userId,
                    IpAddress = ipAddress,
                    MacAddress = macAddress,
                    UserAgent = userAgent?.Length > 500 ? userAgent[..500] : userAgent
                };
                _appDb.LoginAudits.Add(audit);
                await _appDb.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to record login audit: " + ex.Message);
            }
        }
        //public async Task<UserTokens> GetToken(LoginModel model)
        //{
        //    var tok = new UserTokens();
        //    var token = new UserTokens();

        //    try
        //    {
        //        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        //        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        //        var user = await userManager.FindByNameAsync(model.UserName);

        //        if (user != null && await userManager.CheckPasswordAsync(user, model.Password))
        //        {
        //            var role = roleManager.FindByNameAsync(user.RoleName).Result;
        //            if (role == null)
        //                return null;


        //            var off = await (from o in db.OfficeInfo
        //                             join org in db.Organization on o.OrgId equals org.id
        //                             where o.OrgId == user.Organization && o.OfficeCode == user.OfficeCode
        //                             select new { officeName = o.OfficeName, OrgName = org.org_name }).ToListAsync();
        //            if (off.Any())
        //            {
        //                var office = off.FirstOrDefault();
        //                var guid = Guid.NewGuid();

        //                tok.RoleId = role.Id;
        //                tok.UserName = user.UserName;
        //                tok.RoleName = user.RoleName;
        //                tok.Expired = DateTime.Now.AddMinutes(Convert.ToInt32(UserConstant.TokenLive));
        //                tok.Organization = user.Organization;
        //                tok.OrganizationName = office.OrgName;
        //                tok.OfficeCode = user.OfficeCode;
        //                tok.OfficeName = office.officeName;
        //                tok.PhoneNumber = user.PhoneNumber;
        //                tok.Email = user.Email;
        //                tok.OfficeId = user.OfficeId;
        //                token = JwtHelpers.GenTokenkey(tok, jwtSettings);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        throw;
        //    }
        //    return token;
        //}
        private static Responses OrganizationError(string error) => new()
        {
            IsSuccess = false, ReturnCode = "400", Success = "Failed", Message = error
        };

        private static Responses InvalidIpAddress() => new()
        {
            IsSuccess = false,
            ReturnCode = "400",
            Success = "Failed",
            Message = UserIpBinding.ValidationMessage
        };

        public async Task<RefreshTokenModel> GetRefreshToken(RefreshTokenRequestModel model, string ipAddress = null)
        {
            if (string.IsNullOrWhiteSpace(model?.RefreshToken)) return new RefreshTokenModel();
            ipAddress ??= UserIpBinding.GetClientIp(serviceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext);
            try
            {
                var principal = new JwtSecurityTokenHandler().ValidateToken(model.RefreshToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.IssuerSigningKey)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.ValidIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.ValidAudience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromMinutes(2)
                }, out _);
                if (principal.FindFirst("token_use")?.Value != "refresh") return new RefreshTokenModel();

                var failure = await serviceProvider.GetRequiredService<UserSessionAccess>().GetFailureAsync(principal, ipAddress, allowRefreshToken: true);
                if (failure != null) return new RefreshTokenModel { FailureReason = failure };

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var user = await userManager.FindByIdAsync(principal.FindFirst("Id").Value);
                var role = await roleManager.FindByNameAsync(user.RoleName);
                if (role == null) return new RefreshTokenModel();

                var tokens = JwtHelpers.GenTokenkey(new UserTokens
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    EmailId = user.Email,
                    RoleId = role.Id,
                    RoleName = role.Name,
                    SecurityStamp = await userManager.GetSecurityStampAsync(user),
                    ExpiredTime = DateTime.UtcNow.AddMinutes(Convert.ToInt32(GlobalVar.TokenLive)),
                    Validity = TimeSpan.FromMinutes(Convert.ToInt32(GlobalVar.TokenLive))
                }, jwtSettings);
                return new RefreshTokenModel { Token = tokens.Token, RefreshToken = tokens.RefreshToken };
            }
            catch (SecurityTokenException)
            {
                return new RefreshTokenModel();
            }
            catch (ArgumentException)
            {
                return new RefreshTokenModel();
            }
        }
        public async Task<UserTokens> Authenticate(LoginModel model)
        {
            return await GetToken(model);
        }
    }
}
