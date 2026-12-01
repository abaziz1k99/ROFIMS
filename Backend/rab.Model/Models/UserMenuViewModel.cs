#nullable enable

namespace rab.Models;

/// <summary>
/// DTO returned by GetUserMenus: menu fields + role permission flags.
/// </summary>
public class UserMenuViewModel
{
    public int MenuId { get; set; }
    public string MenuNameEn { get; set; } = null!;
    public string? MenuNameBangla { get; set; }
    public int? ParentMenuId { get; set; }
    public string? IconName { get; set; }
    public byte MenuType { get; set; }
    public string? RouterName { get; set; }
    public bool ExactMatch { get; set; }
    public bool IsExternal { get; set; }
    public string? Url { get; set; }
    public string? Target { get; set; }
    public int SortOrder { get; set; }
    public string? PermissionKey { get; set; }
    public bool CanView { get; set; }

    public bool CanSpecialView { get; set; }
    public bool CanInsert { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}
