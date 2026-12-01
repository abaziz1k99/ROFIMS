-- Registers the "Equivalent Name Man Power Setup" screen
-- (route: basic-setup/equivalent-name-vacancy) in the menu + permission tables.
--
-- WHY: getPermissionsByRoute() returns all-false when a route has no Menu row,
-- which hides permission-gated UI (e.g. the per-office entry LOCK button needs
-- CanUpdate). This script clones the existing 'vacancy-distribution-summary'
-- menu row and copies every role's permissions onto the new menu, so the same
-- users get the same access — including the lock.
--
-- Idempotent: safe to re-run. Run manually (auto-migration is disabled).

DECLARE @SrcRoute   NVARCHAR(300) = N'basic-setup/vacancy-distribution-summary';
DECLARE @NewRoute   NVARCHAR(300) = N'basic-setup/equivalent-name-vacancy';
DECLARE @NewNameEn  NVARCHAR(200) = N'Equivalent Name Man Power Setup';
DECLARE @NewNameBn  NVARCHAR(200) = N'সমতুল্য নাম জনবল সেটআপ';

DECLARE @SrcMenuId INT = (SELECT TOP 1 Id FROM dbo.Menu WHERE RouterName = @SrcRoute);

IF @SrcMenuId IS NULL
BEGIN
    RAISERROR('Source menu ''%s'' not found — cannot clone. Add the menu manually.', 16, 1, @SrcRoute);
    RETURN;
END

-- 1) Insert the new Menu row, cloned from the source (sibling, just after it).
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = @NewRoute)
BEGIN
    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    SELECT
        @NewNameEn, @NewNameBn, ParentMenuId, IconName, IconType, CssClass,
        MenuType, @NewRoute, ExactMatch, RouterOutlet, IsExternal, Url, Target,
        RouteParamsJson, SortOrder + 1, IsVisible, IsActive, @NewRoute,
        N'System', SYSDATETIMEOFFSET(), N'System', SYSDATETIMEOFFSET()
    FROM dbo.Menu
    WHERE Id = @SrcMenuId;
END

DECLARE @NewMenuId INT = (SELECT TOP 1 Id FROM dbo.Menu WHERE RouterName = @NewRoute);

-- 2) Copy every role's permissions from the source menu to the new menu.
INSERT INTO dbo.RoleMenuPermission
    (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
     CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
SELECT
    src.RoleId, @NewMenuId, src.CanView, src.CanInsert, src.CanUpdate, src.CanDelete,
    src.IsActive, N'System', SYSDATETIMEOFFSET(), N'System', SYSDATETIMEOFFSET()
FROM dbo.RoleMenuPermission src
WHERE src.MenuId = @SrcMenuId
  AND NOT EXISTS (
      SELECT 1 FROM dbo.RoleMenuPermission dst
      WHERE dst.MenuId = @NewMenuId AND dst.RoleId = src.RoleId
  );
GO
