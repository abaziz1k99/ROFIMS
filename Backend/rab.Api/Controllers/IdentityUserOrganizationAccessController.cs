using Data;
using Identity.Interfaces;
using Identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rab.Api.Services;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[ApiController]
[Route("rab/api/[controller]/[action]")]
public sealed class IdentityUserOrganizationAccessController(
    ApplicationDbContext db, OrganizationScopeService scopes, IUserAccessRuleService permissions) : ControllerBase
{
    private string CallerId => CurrentUser.ResolveUserId(User);
    private string CallerEmail => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

    [HttpGet]
    public async Task<ActionResult<UserOrganizationScope>> GetByUserId(string userId, CancellationToken ct)
    {
        if (!await permissions.CanForUserIdAsync(CallerEmail, userId, UserAccessAction.View)) return Forbid();
        if (!await db.Users.AnyAsync(u => u.Id == userId, ct)) return NotFound();
        return await scopes.GetAsync(userId, ct);
    }

    [HttpGet]
    public Task<UserOrganizationScope> GetMyScope(CancellationToken ct) => scopes.GetAsync(CallerId, ct);

    [HttpGet]
    public async Task<List<UserOrganizationScope>> GetAllByUser(CancellationToken ct)
    {
        var roles = await permissions.GetRoleNamesWithAsync(CallerEmail, UserAccessAction.View);
        var users = await db.Users.AsNoTracking().Where(u => roles == null || roles.Contains(u.RoleName)).Select(u => u.Id).ToListAsync(ct);
        var result = new List<UserOrganizationScope>();
        foreach (var id in users) result.Add(await scopes.GetAsync(id, ct));
        return result;
    }

    [HttpPost]
    public async Task<IActionResult> SetAccesses(OrganizationAccessRequest request, CancellationToken ct)
    {
        if (!await permissions.CanForUserIdAsync(CallerEmail, request.UserId, UserAccessAction.Edit)) return Forbid();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Id == request.UserId, ct);
        if (user == null) return NotFound();
        var error = await scopes.ValidateAsync(request.OrganizationMode, request.OrganizationIds, user.Id, CallerId, ct);
        if (error != null) return BadRequest(new { message = error });
        await scopes.StageAsync(user, request.OrganizationMode, request.OrganizationIds, CallerEmail, ct);
        await db.SaveChangesAsync(ct);
        scopes.ScopeChanged(user.Id);
        return Ok(await scopes.GetAsync(user.Id, ct));
    }
}

public sealed record OrganizationAccessRequest(string UserId, string OrganizationMode, List<int> OrganizationIds);
