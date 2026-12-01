using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Posting;

/// <summary>Uses role/menu grants without trusting a route or actor in a request body.</summary>
public static class PostingWorkflowAccess
{
    public static string UserId(IHttpContextAccessor accessor) =>
        accessor.HttpContext?.User.FindFirst(ClaimTypes.UserData)?.Value
        ?? accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? accessor.HttpContext?.User.FindFirst("sub")?.Value
        ?? accessor.HttpContext?.User.FindFirst("Id")?.Value;

    public static string Actor(IHttpContextAccessor accessor, string internalActor) =>
        accessor.HttpContext == null ? internalActor :
        accessor.HttpContext.User.FindFirst(ClaimTypes.Email)?.Value
        ?? accessor.HttpContext.User.Identity?.Name ?? UserId(accessor);

    public static async Task<bool> CanUpdateAsync(Entity db, IHttpContextAccessor accessor,
        string[] routes, CancellationToken ct)
    {
        if (accessor.HttpContext == null) return true;
        var roleId = accessor.HttpContext.User.FindFirst("RoleId")?.Value;
        if (string.IsNullOrWhiteSpace(roleId) || string.IsNullOrWhiteSpace(UserId(accessor))) return false;
        var names = routes.SelectMany(r => new[] { r, "/" + r }).ToList();
        return await (from p in db.RoleMenuPermission.AsNoTracking()
                      join m in db.Menu.AsNoTracking() on p.MenuId equals m.Id
                      where p.RoleId == roleId && p.IsActive && p.CanUpdate && m.IsActive
                          && names.Contains(m.RouterName)
                      select p.Id).AnyAsync(ct);
    }
}
