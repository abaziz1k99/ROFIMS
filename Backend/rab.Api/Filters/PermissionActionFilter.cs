using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using rab.Models;

namespace rab.Api.Filters;

/// <summary>
/// Global action filter that enforces server-side permission checks.
/// Reads the RoleId from JWT claims, looks up Menu by PermissionKey,
/// then checks RoleMenuPermission flags for write operations.
/// Read operations (GET requests + POST-based queries) are always allowed.
/// Permission lookups are cached in-memory (5 min) to avoid repeated DB queries.
/// </summary>
public class PermissionActionFilter : IAsyncActionFilter
{
    private readonly Entity _db;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public PermissionActionFilter(Entity db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Always allow GET requests (read-only)
        if (HttpMethods.IsGet(context.HttpContext.Request.Method))
        {
            await next();
            return;
        }

        // Check for RequirePermission attribute on action or controller
        var permAttr = context.ActionDescriptor.EndpointMetadata
            .OfType<RequirePermissionAttribute>()
            .FirstOrDefault();

        if (permAttr == null)
        {
            await next();
            return;
        }

        // Determine required permission type from action name and HTTP method
        var actionName = (context.ActionDescriptor.RouteValues["action"] ?? "").ToLower();
        var requiredPerm = ResolvePermissionType(actionName, context.HttpContext.Request.Method);

        // Allow read operations (POST-based queries like GetAllPaginated, GetEmployeeList, etc.)
        if (requiredPerm == PermissionType.View)
        {
            await next();
            return;
        }

        // Get RoleId from JWT claims
        var roleId = context.HttpContext.User.FindFirst("RoleId")?.Value;
        if (string.IsNullOrEmpty(roleId))
        {
            context.Result = new ObjectResult(new { message = "You do not have permission to access this resource. No role assigned." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        var permissionKey = permAttr.PermissionKey;

        // Look up permissions (cached — single cache entry per role+key)
        var cacheKey = string.Concat("perm:", roleId, ":", permissionKey);
        if (!_cache.TryGetValue(cacheKey, out PermissionCacheEntry? cached))
        {
            cached = await LoadPermissions(roleId, permissionKey);
            _cache.Set(cacheKey, cached, CacheDuration);
        }

        // No menu configured for this PermissionKey OR no permission for this role — DENY
        if (!cached.HasPermission)
        {
            context.Result = new ObjectResult(new { message = "You do not have permission to access this resource for your current role." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        // Check the specific permission flag
        bool allowed = requiredPerm switch
        {
            PermissionType.Insert => cached.CanInsert,
            PermissionType.Update => cached.CanUpdate,
            PermissionType.Delete => cached.CanDelete,
            PermissionType.InsertOrUpdate => cached.CanInsert || cached.CanUpdate,
            _ => false
        };

        if (!allowed)
        {
            var operationName = requiredPerm switch
            {
                PermissionType.Insert => "create",
                PermissionType.Update => "update",
                PermissionType.Delete => "delete",
                PermissionType.InsertOrUpdate => "create or update",
                _ => "access"
            };
            context.Result = new ObjectResult(new { message = $"You do not have permission to {operationName} this resource for your current role." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        await next();
    }

    /// <summary>
    /// Loads permission flags from DB (2 queries on indexed columns) and returns a lightweight cache entry.
    /// </summary>
    private async Task<PermissionCacheEntry> LoadPermissions(string roleId, string permissionKey)
    {
        // Query 1: find menu IDs by PermissionKey (indexed)
        var menuIds = await _db.Menu
            .AsNoTracking()
            .Where(m => m.PermissionKey == permissionKey && m.IsActive)
            .Select(m => m.Id)
            .ToListAsync();

        if (menuIds.Count == 0)
            return PermissionCacheEntry.NotConfigured;

        // Query 2: aggregate permission flags for this role (indexed by RoleId+MenuId)
        var flags = await _db.RoleMenuPermission
            .AsNoTracking()
            .Where(p => p.RoleId == roleId && menuIds.Contains(p.MenuId) && p.IsActive)
            .Select(p => new { p.CanView, p.CanInsert, p.CanUpdate, p.CanDelete })
            .ToListAsync();

        if (flags.Count == 0)
            return PermissionCacheEntry.NoneForRole;

        // OR-aggregate: if ANY matched menu grants the permission, allow
        return new PermissionCacheEntry(
            MenuConfigured: true,
            HasPermission: true,
            CanView: flags.Any(f => f.CanView),
            CanInsert: flags.Any(f => f.CanInsert),
            CanUpdate: flags.Any(f => f.CanUpdate),
            CanDelete: flags.Any(f => f.CanDelete)
        );
    }

    private static PermissionType ResolvePermissionType(string actionName, string httpMethod)
    {
        // POST-based read operations — action name starts with read-like prefixes
        if (actionName.StartsWith("get") || actionName.StartsWith("search") || actionName.StartsWith("find"))
            return PermissionType.View;

        // Explicit delete
        if (actionName.Contains("delete") || actionName.Contains("remove"))
            return PermissionType.Delete;

        // Upsert (insert or update) — check BEFORE "update" since "saveupdate" contains "update"
        if (actionName.Contains("saveupdate"))
            return PermissionType.InsertOrUpdate;

        // Explicit update operations
        if (actionName.Contains("update") || actionName.Contains("set") || actionName.Contains("upload"))
            return PermissionType.Update;

        // Explicit insert operations
        if (actionName.Contains("save") || actionName.Contains("insert") || actionName.Contains("create") || actionName.Contains("allocate"))
            return PermissionType.Insert;

        // Fallback to HTTP method
        if (HttpMethods.IsDelete(httpMethod))
            return PermissionType.Delete;

        if (HttpMethods.IsPut(httpMethod) || HttpMethods.IsPatch(httpMethod))
            return PermissionType.Update;

        if (HttpMethods.IsPost(httpMethod))
            return PermissionType.Insert;

        return PermissionType.View;
    }

    /// <summary>
    /// Lightweight immutable cache entry — only 6 booleans (~6 bytes) instead of full EF entities.
    /// </summary>
    private sealed record PermissionCacheEntry(
        bool MenuConfigured,
        bool HasPermission,
        bool CanView,
        bool CanInsert,
        bool CanUpdate,
        bool CanDelete)
    {
        public static readonly PermissionCacheEntry NotConfigured = new(false, false, false, false, false, false);
        public static readonly PermissionCacheEntry NoneForRole = new(true, false, false, false, false, false);
    }

    private enum PermissionType
    {
        View,
        Insert,
        Update,
        Delete,
        InsertOrUpdate
    }
}
