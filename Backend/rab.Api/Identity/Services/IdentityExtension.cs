namespace mad.Identity.Services
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.AspNetCore.Mvc;

    public static class IdentityApiExtensions
    {
        public static void MapIdentityApi<TUser, TRole>(this IEndpointRouteBuilder endpoints)
            where TUser : IdentityUser
            where TRole : IdentityRole
        {
            endpoints.MapPost("/api/identity/register", async (UserManager<TUser> userManager, [FromBody] TUser user, [FromBody] string password) =>
            {
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    return Results.Ok();
                }
                return Results.BadRequest(result.Errors);
            });

        }
    }


}
