using System.Security.Claims;
using rab.Models;

namespace rab.Api.Services;

public sealed class OrganizationScopeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, OrganizationScopeService scopes, OrganizationDataScope current)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var id = CurrentUser.ResolveUserId(context.User);
            if (string.IsNullOrWhiteSpace(id)) { context.Response.StatusCode = 401; return; }
            await scopes.LoadAsync(id, current, context.RequestAborted);
            current.Actor = context.User.FindFirst(ClaimTypes.Email)?.Value;
            current.UserName = context.User.Identity?.Name;
        }
        try { await next(context); }
        catch (OrganizationScopeViolationException) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { message = "The record is outside your organization scope." });
        }
    }
}
