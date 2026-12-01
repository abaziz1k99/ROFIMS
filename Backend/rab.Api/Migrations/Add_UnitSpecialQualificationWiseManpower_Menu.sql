-- Registers the "Unit Special Qualification Wise Manpower" report
-- (route: statistics/unit-special-qualification-wise-manpower) in the menu + permission
-- tables, cloning the existing 'statistics/unit-trade-wise-manpower' menu row.
--
-- Idempotent: safe to re-run. Run manually (auto-migration is disabled).

DECLARE @SrcRoute  NVARCHAR(300) = N'statistics/unit-trade-wise-manpower';
DECLARE @NewRoute  NVARCHAR(300) = N'statistics/unit-special-qualification-wise-manpower';
DECLARE @NewNameEn NVARCHAR(200) = N'Unit Special Qualification Wise Manpower';
DECLARE @NewNameBn NVARCHAR(200) = N'ইউনিট বিশেষ যোগ্যতা অনুযায়ী জনবল';

DECLARE @SrcMenuId INT = (SELECT TOP 1 Id FROM dbo.Menu WHERE RouterName = @SrcRoute);

IF @SrcMenuId IS NULL
BEGIN
    RAISERROR('Source menu ''%s'' not found — cannot clone. Add the menu manually.', 16, 1, @SrcRoute);
    RETURN;
END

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
