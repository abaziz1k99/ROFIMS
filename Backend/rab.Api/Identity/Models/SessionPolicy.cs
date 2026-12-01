#nullable disable
using System.ComponentModel.DataAnnotations;

namespace Identity.Models
{
    /// <summary>
    /// Singleton row holding global session/auth rules. Always Id=1 (enforced by check constraint).
    /// </summary>
    public class SessionPolicy
    {
        public int Id { get; set; } = 1;

        /// <summary>Auto-logout after this many minutes of inactivity (mouse/keyboard idle on the client).</summary>
        public int IdleTimeoutMinutes { get; set; } = 10;

        /// <summary>When true, frontend stores the auth token in sessionStorage so closing the tab/browser logs the user out.</summary>
        public bool LogoutOnBrowserClose { get; set; } = false;
    }

    /// <summary>Wire-shape DTO for the GET / UPDATE session policy endpoints.</summary>
    public class SessionPolicyModel
    {
        [Range(1, 1440)]
        public int IdleTimeoutMinutes { get; set; }
        public bool LogoutOnBrowserClose { get; set; }
    }

    /// <summary>Force-logout request: invalidates all of <c>Email</c>'s active tokens by rotating their security stamp.</summary>
    public class ForceLogoutModel
    {
        [Required]
        public string Email { get; set; }
    }
}
