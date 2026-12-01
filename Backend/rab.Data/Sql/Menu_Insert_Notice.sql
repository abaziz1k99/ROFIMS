-- ============================================================
-- Menu Insert : Notices (admin notice broadcast feature)
-- ============================================================
-- 1) Adds a top-level menu entry pointing at /notice/list.
-- 2) Grants full CRUD RoleMenuPermission to EVERY existing role so the
--    "New Notice" / edit / deactivate / delete buttons appear. Admins can
--    narrow these per role afterwards via the role-permission UI.
--
-- NOTE: Menus are cached in the browser at login (UserMenuService reads them
-- from localStorage), so users must re-login to pick up the new entry/perms.
-- ============================================================

-- 1) Menu row -------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notice/list')
BEGIN
    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Notices',
         N'নোটিশ',
         NULL,
         N'pi-fw pi-megaphone',
         'pi',
         NULL,
         1,
         N'/notice/list',
         0, NULL, 0, NULL, NULL, NULL,
         90, 1, 1, N'Notice',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
GO

-- 2) Permissions for every role ------------------------------
DECLARE @MenuId INT = (SELECT TOP (1) Id FROM dbo.Menu WHERE RouterName = N'/notice/list');

IF @MenuId IS NOT NULL
BEGIN
    INSERT INTO dbo.RoleMenuPermission
        (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
         CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
    SELECT
        r.[Id], @MenuId, 1, 1, 1, 1, 1,
        'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
    FROM dbo.AspNetRoles r
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.RoleMenuPermission p
        WHERE p.RoleId = r.[Id] AND p.MenuId = @MenuId
    );
END;
GO
