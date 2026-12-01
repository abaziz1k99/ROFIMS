using Microsoft.EntityFrameworkCore;
using rab.Models;
using System.Security.Claims;

namespace rab.Api.Services;

/// <summary>Request-local sensitive-data grants. Never trust browser-supplied role IDs.</summary>
public class ProfileSpecialViewService(Entity db, IHttpContextAccessor accessor)
{
    public const string PermissionKey = "MemberProfileSensitiveInfo";

    public virtual Task<bool> CanViewAsync()
    {
        var roleId = accessor.HttpContext?.User.FindFirstValue("RoleId");
        if (string.IsNullOrWhiteSpace(roleId)) return Task.FromResult(false);
        return (from permission in db.RoleMenuPermission.AsNoTracking()
                join menu in db.Menu.AsNoTracking() on permission.MenuId equals menu.Id
                where permission.RoleId == roleId && permission.IsActive && menu.IsActive
                    && menu.PermissionKey == PermissionKey && permission.CanSpecialView
                select permission.Id).AnyAsync();
    }

}
