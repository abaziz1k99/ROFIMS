using System.Net;
using Hangfire.Dashboard;
using Microsoft.Extensions.Hosting;

namespace rab.Api.Hangfire;

/// <summary>
/// Authorization filter for the <c>/hangfire</c> dashboard.
/// <para>
/// Two access paths:
/// <list type="number">
///   <item>
///     <description>
///       In <c>Development</c>, requests from the loopback IP (<c>127.0.0.1</c> / <c>::1</c>)
///       are allowed unconditionally so developers can hit the dashboard without
///       wiring a Bearer token into the browser.
///     </description>
///   </item>
///   <item>
///     <description>
///       In <c>Staging</c> / <c>Production</c>, the user must already be authenticated
///       (JWT Bearer) <em>and</em> be in the <c>Admin</c> role. Note that browser navigation
///       does not normally attach the <c>Authorization</c> header, so direct dashboard
///       access from a normal browser tab requires an extension like ModHeader, an
///       SSH tunnel from a dev box, or the upcoming admin monitoring component.
///     </description>
///   </item>
/// </list>
/// </para>
/// </summary>
public class HangfireDashboardAuthFilter : IDashboardAuthorizationFilter
{
    private const string AdminRole = "Admin";

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        if (httpContext == null) return false;

        // Dev convenience: loopback access without a token.
        var env = httpContext.RequestServices.GetService(typeof(IHostEnvironment)) as IHostEnvironment;
        if (env != null && env.IsDevelopment())
        {
            var remoteIp = httpContext.Connection.RemoteIpAddress;
            if (remoteIp != null && IPAddress.IsLoopback(remoteIp))
            {
                return true;
            }
        }

        // Prod: must be authenticated and in the Admin role.
        var user = httpContext.User;
        return user?.Identity?.IsAuthenticated == true && user.IsInRole(AdminRole);
    }
}
