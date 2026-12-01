using System;

namespace rab.Api.Filters;

/// <summary>
/// Marks a controller or action for server-side permission enforcement.
/// The PermissionKey must match the Menu.PermissionKey column in the database.
/// Write operations (POST/PUT/DELETE) are checked against RoleMenuPermission flags.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequirePermissionAttribute : Attribute
{
    public string PermissionKey { get; }

    public RequirePermissionAttribute(string permissionKey)
    {
        PermissionKey = permissionKey;
    }
}
