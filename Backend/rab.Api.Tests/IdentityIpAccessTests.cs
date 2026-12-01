using Identity.Interfaces;
using Data;
using Identity.Models;
using Identity.Services;
using Logger;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Services;
using System.IdentityModel.Tokens.Jwt;
using System.Diagnostics;
using System.Net;
using System.Security.Claims;
using System.Text;
using ViewModels;
using Xunit;

namespace rab.Api.Tests;

public class IdentityIpAccessTests
{
    private static readonly JwtSettings Settings = new()
    {
        IssuerSigningKey = "test-key-for-ip-binding-tests-only-0123456789abcdef",
        ValidIssuer = "ip-binding-tests",
        ValidAudience = "ip-binding-tests",
        ValidateIssuerSigningKey = true,
        RequireExpirationTime = true
    };

    private static ServiceProvider CreateServices(ApplicationUser user)
    {
        GlobalVar.TokenLive = "10";
        GlobalVar.RefreshTokenLive = "60";
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("IpBindingTests"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddRouting();
        services.AddAuthorization();
        services.AddSingleton<UserManager<ApplicationUser>>(new TestUsers(user));
        services.AddSingleton<RoleManager<ApplicationRole>>(new TestRoles());
        services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor());
        services.AddSingleton<UserIpConnections>();
        services.AddScoped<UserSessionAccess>();
        services.AddScoped<UserSessionJwtEvents>();
        services.AddAuthentication("Bearer").AddJwtBearer(options =>
        {
            options.EventsType = typeof(UserSessionJwtEvents);
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Settings.IssuerSigningKey)),
                ValidateIssuerSigningKey = true,
                ValidIssuer = Settings.ValidIssuer,
                ValidAudience = Settings.ValidAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
        return services.BuildServiceProvider();
    }

    private static ApplicationUser NewUser(string ip = "192.168.0.10") => new()
    {
        Id = "test-user", Email = "test@example.com", UserName = "test-user", RoleName = "Admin",
        SecurityStamp = "current-stamp", IpAddress = ip
    };

    private static IdentityService Service(IServiceProvider provider, bool canManage = true, ApplicationDbContext db = null) =>
        new(provider, new SilentLogger(), Settings, null, db, new TestAccessRules(canManage));

    private static UserTokens Tokens(ApplicationUser user) => JwtHelpers.GenTokenkey(new UserTokens
    {
        UserId = user.Id, UserName = user.UserName, EmailId = user.Email,
        RoleName = user.RoleName, RoleId = "admin-role", SecurityStamp = user.SecurityStamp,
        ExpiredTime = DateTime.UtcNow.AddMinutes(10)
    }, Settings);

    [Fact]
    public async Task LoginRejectsWrongIpWithoutLeakingRestrictionForWrongPassword()
    {
        using var provider = CreateServices(NewUser());
        var service = Service(provider);
        var rejected = await service.GetToken(new LoginModel { Email = "test@example.com", Password = "correct" }, "192.168.0.11");
        Assert.Null(rejected.Token);
        Assert.Null(rejected.RefreshToken);
        Assert.Equal(UserIpBinding.DenialReason, rejected.FailureReason);
        var wrongPassword = await service.GetToken(new LoginModel { Email = "test@example.com", Password = "wrong" }, "192.168.0.11");
        Assert.Equal("InvalidCredentials", wrongPassword.FailureReason);
        var allowed = await service.GetToken(new LoginModel { Email = "test@example.com", Password = "correct" }, "192.168.0.10");
        Assert.False(string.IsNullOrEmpty(allowed.Token));
    }

    [Fact]
    public async Task RefreshEnforcesCurrentBindingStampAndTokenPurpose()
    {
        var user = NewUser();
        using var provider = CreateServices(user);
        var service = Service(provider);
        var tokens = Tokens(user);
        var request = new RefreshTokenRequestModel { RefreshToken = tokens.RefreshToken };
        var blocked = await service.GetRefreshToken(request, "192.168.0.11");
        Assert.Null(blocked.Token);
        Assert.Equal(UserIpBinding.DenialReason, blocked.FailureReason);

        var allowed = await service.GetRefreshToken(request, "192.168.0.10");
        var refreshed = new JwtSecurityTokenHandler().ReadJwtToken(allowed.Token);
        Assert.Equal(user.Id, refreshed.Claims.Single(c => c.Type == "Id").Value);
        Assert.Equal(user.SecurityStamp, refreshed.Claims.Single(c => c.Type == "SecurityStamp").Value);
        Assert.Equal("access", refreshed.Claims.Single(c => c.Type == "token_use").Value);

        user.IpAddress = null;
        Assert.NotNull((await service.GetRefreshToken(request, "192.168.0.11")).Token);
        user.SecurityStamp = "revoked-stamp";
        Assert.Null((await service.GetRefreshToken(request, "192.168.0.10")).Token);
        Assert.Null((await service.GetRefreshToken(new() { RefreshToken = tokens.Token }, "192.168.0.10")).Token);
        Assert.Null((await service.GetRefreshToken(new() { RefreshToken = "not-a-jwt" }, "192.168.0.10")).Token);
    }

    [Fact]
    public async Task DisabledAccountCannotRefresh()
    {
        var user = NewUser();
        using var provider = CreateServices(user);
        var tokens = Tokens(user);
        user.LockoutEnd = DateTimeOffset.UtcNow.AddDays(1);
        Assert.Null((await Service(provider).GetRefreshToken(new() { RefreshToken = tokens.RefreshToken }, "192.168.0.10")).Token);
    }

    [Fact]
    public async Task InvalidBindingIsRejectedBeforeUserMutationAndPermissionsRemainRequired()
    {
        using var provider = CreateServices(NewUser());
        var service = Service(provider);
        var invalid = new UserModel { IpAddress = "::1" };
        Assert.Equal("400", (await service.CreateUser(invalid, "admin@example.com")).ReturnCode);
        Assert.Equal("400", (await service.UpdateUser(invalid, "admin@example.com")).ReturnCode);
        var forbidden = await Service(provider, canManage: false).UpdateUser(new UserModel
        {
            UserName = "test-user", Email = "test@example.com", RoleName = "Admin", IpAddress = null
        }, "unprivileged@example.com");
        Assert.Equal("403", forbidden.ReturnCode);
        Assert.Equal("192.168.0.10", (await provider.GetRequiredService<UserManager<ApplicationUser>>().FindByIdAsync("test-user")).IpAddress);
    }

    [Fact]
    public async Task RealAuthenticationPipelineBlocksEndpointAndAppliesBindingChangesToExistingToken()
    {
        var user = NewUser();
        using var provider = CreateServices(user);
        var token = Tokens(user).Token;
        var executions = 0;
        var app = new ApplicationBuilder(provider);
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapGet("/protected", () => { executions++; return "allowed"; }).RequireAuthorization());
        var pipeline = app.Build();

        async Task<DefaultHttpContext> Request(string ip, string bearer = null)
        {
            using var scope = provider.CreateScope();
            var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
            context.Request.Method = "GET";
            context.Request.Path = "/protected";
            context.Connection.RemoteIpAddress = IPAddress.Parse(ip);
            context.Request.Headers.Authorization = "Bearer " + (bearer ?? token);
            context.Response.Body = new MemoryStream();
            await pipeline(context);
            return context;
        }

        Assert.Equal(200, (await Request("192.168.0.10")).Response.StatusCode);
        var denied = await Request("192.168.0.11");
        Assert.Equal(401, denied.Response.StatusCode);
        Assert.Contains(UserIpBinding.DenialReason, Encoding.UTF8.GetString(((MemoryStream)denied.Response.Body).ToArray()));
        Assert.Equal(1, executions);
        user.IpAddress = "192.168.0.11";
        Assert.Equal(401, (await Request("192.168.0.10")).Response.StatusCode);
        user.IpAddress = null;
        Assert.Equal(200, (await Request("192.168.0.10")).Response.StatusCode);
        Assert.Equal(401, (await Request("192.168.0.10", Tokens(user).RefreshToken)).Response.StatusCode);
        user.SecurityStamp = "new-stamp";
        Assert.Equal(401, (await Request("192.168.0.10")).Response.StatusCode);
        Assert.Equal(2, executions);
    }

    private sealed class TestUsers(ApplicationUser user) : UserManager<ApplicationUser>(
        new EmptyUserStore(), Microsoft.Extensions.Options.Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(),
        [], [], new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null, NullLogger<UserManager<ApplicationUser>>.Instance)
    {
        public override Task<ApplicationUser> FindByIdAsync(string id) => Task.FromResult(id == user.Id ? user : null);
        public override Task<ApplicationUser> FindByEmailAsync(string email) => Task.FromResult(email == user.Email ? user : null);
        public override Task<ApplicationUser> FindByNameAsync(string name) => Task.FromResult(name == user.UserName ? user : null);
        public override Task<bool> CheckPasswordAsync(ApplicationUser target, string password) => Task.FromResult(password == "correct");
        public override Task<string> GetSecurityStampAsync(ApplicationUser target) => Task.FromResult(target.SecurityStamp);
    }

    private sealed class EmptyUserStore : IUserStore<ApplicationUser>
    {
        public void Dispose() { }
        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken token) => Task.FromResult(user.Id);
        public Task<string> GetUserNameAsync(ApplicationUser user, CancellationToken token) => Task.FromResult(user.UserName);
        public Task<string> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken token) => Task.FromResult(user.NormalizedUserName);
        public Task SetUserNameAsync(ApplicationUser user, string name, CancellationToken token) => throw new NotSupportedException();
        public Task SetNormalizedUserNameAsync(ApplicationUser user, string name, CancellationToken token) => throw new NotSupportedException();
        public Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken token) => throw new NotSupportedException();
        public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken token) => throw new NotSupportedException();
        public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken token) => throw new NotSupportedException();
        public Task<ApplicationUser> FindByIdAsync(string id, CancellationToken token) => throw new NotSupportedException();
        public Task<ApplicationUser> FindByNameAsync(string name, CancellationToken token) => throw new NotSupportedException();
    }

    private sealed class TestRoles : RoleManager<ApplicationRole>
    {
        public TestRoles() : base(new EmptyRoleStore(), [], new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), NullLogger<RoleManager<ApplicationRole>>.Instance) { }
        public override Task<ApplicationRole> FindByNameAsync(string name) => Task.FromResult(new ApplicationRole { Id = "admin-role", Name = name });
    }

    private sealed class EmptyRoleStore : IRoleStore<ApplicationRole>
    {
        public void Dispose() { }
        public Task<IdentityResult> CreateAsync(ApplicationRole role, CancellationToken token) => throw new NotSupportedException();
        public Task<IdentityResult> UpdateAsync(ApplicationRole role, CancellationToken token) => throw new NotSupportedException();
        public Task<IdentityResult> DeleteAsync(ApplicationRole role, CancellationToken token) => throw new NotSupportedException();
        public Task<string> GetRoleIdAsync(ApplicationRole role, CancellationToken token) => Task.FromResult(role.Id);
        public Task<string> GetRoleNameAsync(ApplicationRole role, CancellationToken token) => Task.FromResult(role.Name);
        public Task SetRoleNameAsync(ApplicationRole role, string name, CancellationToken token) => throw new NotSupportedException();
        public Task<string> GetNormalizedRoleNameAsync(ApplicationRole role, CancellationToken token) => Task.FromResult(role.NormalizedName);
        public Task SetNormalizedRoleNameAsync(ApplicationRole role, string name, CancellationToken token) => throw new NotSupportedException();
        public Task<ApplicationRole> FindByIdAsync(string id, CancellationToken token) => throw new NotSupportedException();
        public Task<ApplicationRole> FindByNameAsync(string name, CancellationToken token) => throw new NotSupportedException();
    }

    private sealed class TestAccessRules(bool canManage) : IUserAccessRuleService
    {
        public Task<bool> CanAsync(string callerEmail, string role, UserAccessAction action) => Task.FromResult(canManage);
        public Task<MyUserAccessRulesModel> GetRulesForCallerAsync(string email) => Task.FromResult(new MyUserAccessRulesModel());
        public Task<bool> CanForUserIdAsync(string email, string id, params UserAccessAction[] actions) => throw new NotSupportedException();
        public Task<bool> HasFullAccessAsync(string email) => throw new NotSupportedException();
        public Task<HashSet<string>> GetRoleNamesWithAsync(string email, UserAccessAction action) => throw new NotSupportedException();
        public Task<List<RoleUserAccessRulesModel>> GetAllRulesAsync() => throw new NotSupportedException();
        public Task<(bool CanView, bool CanInsert, bool CanUpdate)> GetRolesPagePermissionAsync(string email) => throw new NotSupportedException();
        public Task<Responses> ReplaceRulesAsync(string id, IEnumerable<UserAccessRuleModel> rules, string email) => throw new NotSupportedException();
    }

    private sealed class SilentLogger : ICustomLogger
    {
        public void Information(CustomLog log) { }
        public void Debug(CustomLog log) { }
        public void Warning(CustomLog log) { }
        public void Error(CustomLog log) { }
    }

    [SqlServerFact]
    public async Task CreateAndEditPersistBindingAndClearingInSqlServer()
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB")).Options);
        // All temporary accounts and roles are rolled back, including when an assertion fails.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(db);
        services.AddSingleton<UserIpConnections>();
        services.AddIdentityCore<ApplicationUser>().AddRoles<ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        using var provider = services.BuildServiceProvider();
        var roleName = "IpBindingTest-" + Guid.NewGuid().ToString("N");
        Assert.True((await provider.GetRequiredService<RoleManager<ApplicationRole>>().CreateAsync(new ApplicationRole
        {
            Name = roleName, CanResetRoleIds = []
        })).Succeeded);
        var model = new UserModel
        {
            Email = "ip-binding-" + Guid.NewGuid().ToString("N") + "@example.com",
            UserName = "ip-binding-" + Guid.NewGuid().ToString("N"),
            PhoneNumber = "01" + Random.Shared.NextInt64(100000000, 999999999),
            Password = "IpBinding!123", RoleName = roleName, ConfirmUrl = "http://localhost/",
            IpAddress = " 192.168.0.10 "
        };
        var service = Service(provider, db: db);
        var created = await service.CreateUser(model, "test-admin@example.com");
        Assert.True(created.IsSuccess, created.Message);
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var saved = await users.FindByNameAsync(model.UserName);
        await db.Entry(saved).ReloadAsync();
        Assert.Equal("192.168.0.10", saved.IpAddress);

        var update = new UserModel
        {
            UserName = model.UserName, Email = model.Email, PhoneNumber = model.PhoneNumber,
            RoleName = model.RoleName, ConfirmUrl = model.ConfirmUrl
        };
        Assert.True((await service.UpdateUser(update, "test-admin@example.com")).IsSuccess);
        await db.Entry(saved).ReloadAsync();
        Assert.Equal("192.168.0.10", saved.IpAddress);

        update.IpAddress = "192.168.0.11";
        Assert.True((await service.UpdateUser(update, "test-admin@example.com")).IsSuccess);
        await db.Entry(saved).ReloadAsync();
        Assert.Equal("192.168.0.11", saved.IpAddress);

        update.IpAddress = "::1";
        Assert.Equal("400", (await service.UpdateUser(update, "test-admin@example.com")).ReturnCode);
        await db.Entry(saved).ReloadAsync();
        Assert.Equal("192.168.0.11", saved.IpAddress);

        update.IpAddress = null;
        Assert.True((await service.UpdateUser(update, "test-admin@example.com")).IsSuccess);
        await db.Entry(saved).ReloadAsync();
        Assert.Null(saved.IpAddress);
        await transaction.RollbackAsync();
    }
}

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ROFIMS_IP_BINDING_TEST_DB")))
            Skip = "Set ROFIMS_IP_BINDING_TEST_DB to run persistence checks inside a rolled-back SQL transaction.";
    }
}
