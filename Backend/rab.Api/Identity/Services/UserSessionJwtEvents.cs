using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Identity.Services;

public sealed class UserSessionJwtEvents(UserSessionAccess sessions) : JwtBearerEvents
{
    public override Task MessageReceived(MessageReceivedContext context)
    {
        var token = context.Request.Query["access_token"];
        var path = context.HttpContext.Request.Path;
        if (!string.IsNullOrEmpty(token) && (path.StartsWithSegments("/hubs") || path.StartsWithSegments("/rab/hubs")))
            context.Token = token;
        return Task.CompletedTask;
    }

    public override async Task TokenValidated(TokenValidatedContext context)
    {
        var failure = await sessions.GetFailureAsync(context.Principal, UserIpBinding.GetClientIp(context.HttpContext));
        if (failure == null) return;
        context.HttpContext.Items[typeof(UserSessionJwtEvents)] = failure;
        context.Fail(failure);
    }

    public override async Task Challenge(JwtBearerChallengeContext context)
    {
        if (context.HttpContext.Items[typeof(UserSessionJwtEvents)] as string != UserIpBinding.DenialReason) return;
        context.HandleResponse();
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.Headers.WWWAuthenticate = "Bearer";
        await context.Response.WriteAsJsonAsync(new { message = UserIpBinding.DenialMessage, reason = UserIpBinding.DenialReason });
    }
}
