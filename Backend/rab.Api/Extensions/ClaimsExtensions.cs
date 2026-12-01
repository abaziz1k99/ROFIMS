using System.Security.Claims;

namespace rab.Api.Extensions
{
    public static class ClaimsExtensions
    {
        /// <summary>
        /// Extracts the current user ID from JWT claims.
        /// Checks "userdata" claim first (custom), then falls back to standard claims.
        /// </summary>
        public static string GetCurrentUserId(this ClaimsPrincipal user)
        {
            // Check userdata claim first (custom claim for actual UserId)
            var userId = user?.FindFirstValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata");
            if (!string.IsNullOrWhiteSpace(userId)) return userId;

            // Fallback to standard claims
            userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userId)) return userId;

            userId = user?.FindFirstValue("sub");
            if (!string.IsNullOrWhiteSpace(userId)) return userId;

            userId = user?.FindFirstValue("Id");
            return string.IsNullOrWhiteSpace(userId) ? null : userId;
        }
    }
}
