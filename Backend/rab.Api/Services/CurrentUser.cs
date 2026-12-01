using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace rab.Api.Services
{
    /// <summary>
    /// Resolves the current JWT actor (id + display name) from the request principal.
    /// </summary>
    public interface ICurrentUser
    {
        string UserId { get; }
        string UserName { get; }
    }

    /// <summary>
    /// Scoped <see cref="ICurrentUser"/> backed by <see cref="IHttpContextAccessor"/>.
    /// Claim names match those issued by JwtHelpers ("Id" / ClaimTypes.Name), with the
    /// usual fallbacks ("sub", NameIdentifier) for tokens minted by the Identity APIs.
    /// </summary>
    public sealed class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUser(IHttpContextAccessor http) => _http = http;

        public string UserId => ResolveUserId(_http?.HttpContext?.User);
        public string UserName => ResolveUserName(_http?.HttpContext?.User);

        // Shared with the audit pipeline (AuditSetup) so the JWT->user mapping lives in one place.
        public static string ResolveUserId(ClaimsPrincipal user)
        {
            if (user == null) return null;
            return user.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("sub")?.Value
                ?? user.FindFirst("Id")?.Value;
        }

        public static string ResolveUserName(ClaimsPrincipal user)
        {
            if (user == null) return null;
            return user.FindFirst(ClaimTypes.Name)?.Value
                ?? user.FindFirst("name")?.Value
                ?? user.FindFirst(ClaimTypes.Email)?.Value
                ?? user.Identity?.Name;
        }
    }
}
