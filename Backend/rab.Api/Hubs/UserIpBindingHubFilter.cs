using Identity.Services;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace rab.Api.Hubs;

public sealed class UserIpBindingHubFilter(IServiceScopeFactory scopes, UserIpConnections connections) : IHubFilter
{
    private async Task CheckAsync(HubCallerContext context, IServiceProvider hubServices)
    {
        // Public hubs remain public; protected hubs authenticate with the JWT gate first.
        if (context.User?.Identity?.IsAuthenticated != true) return;
        using var scope = scopes.CreateScope();
        var failure = await scope.ServiceProvider.GetRequiredService<UserSessionAccess>()
            .GetFailureAsync(context.User, UserIpBinding.GetClientIp(context.GetHttpContext()));
        if (failure != null)
        {
            context.Abort();
            throw new HubException(failure == UserIpBinding.DenialReason ? UserIpBinding.DenialMessage : "Session expired. Please login again.");
        }
        // Refresh the hub's own DI scope, whose Entity instances execute the invocation.
        var organizationScope = hubServices.GetRequiredService<rab.Models.OrganizationDataScope>();
        await hubServices.GetRequiredService<rab.Api.Services.OrganizationScopeService>().LoadAsync(
            context.User.FindFirst("Id")?.Value ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            organizationScope);
        organizationScope.Actor = context.User.FindFirst(ClaimTypes.Email)?.Value;
        organizationScope.UserName = context.User.Identity?.Name;
    }

    public async Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
    {
        var caller = context.Context;
        if (caller.User?.Identity?.IsAuthenticated == true)
        {
            var userId = caller.User.FindFirst("Id")?.Value ?? caller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // Register before reading the binding so an overlapping update cannot miss this connection.
            connections.Add(caller.ConnectionId, userId, UserIpBinding.GetClientIp(caller.GetHttpContext()), caller.Abort);
        }
        try
        {
            await CheckAsync(caller, context.ServiceProvider);
            await next(context);
        }
        catch
        {
            connections.Remove(caller.ConnectionId);
            throw;
        }
    }

    public async ValueTask<object> InvokeMethodAsync(HubInvocationContext context, Func<HubInvocationContext, ValueTask<object>> next)
    {
        await CheckAsync(context.Context, context.ServiceProvider);
        return await next(context);
    }

    public async Task OnDisconnectedAsync(HubLifetimeContext context, Exception exception, Func<HubLifetimeContext, Exception, Task> next)
    {
        connections.Remove(context.Context.ConnectionId);
        await next(context, exception);
    }
}
