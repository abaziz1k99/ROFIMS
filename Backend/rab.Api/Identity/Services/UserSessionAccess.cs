using Identity.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Identity.Services;

/// <summary>Checks current account state rather than trusting stale JWT claims.</summary>
public sealed class UserSessionAccess(UserManager<ApplicationUser> users, ILogger<UserSessionAccess> logger)
{
    public async Task<string> GetFailureAsync(ClaimsPrincipal principal, string clientIp, bool allowRefreshToken = false)
    {
        if (!allowRefreshToken && principal?.FindFirst("token_use")?.Value == "refresh") return "InvalidSession";
        var stamp = principal?.FindFirst("SecurityStamp")?.Value;
        var userId = principal?.FindFirst("Id")?.Value ?? principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(stamp) || string.IsNullOrEmpty(userId)) return "InvalidSession";

        var user = await users.FindByIdAsync(userId);
        if (user == null || !string.Equals(await users.GetSecurityStampAsync(user), stamp, StringComparison.Ordinal))
            return "SessionRevoked";
        if (user.LockoutEnd > DateTimeOffset.UtcNow) return "UserDisabled";

        if (!UserIpBinding.TryNormalize(user.IpAddress, out _))
            logger.LogError("Invalid IP binding stored for user {UserId}; access denied.", user.Id);
        return UserIpBinding.IsAllowed(user.IpAddress, clientIp) ? null : UserIpBinding.DenialReason;
    }
}
