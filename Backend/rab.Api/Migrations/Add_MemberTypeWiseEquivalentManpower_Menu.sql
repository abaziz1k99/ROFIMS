-- Registers the "Member-Type-Wise Manpower (Equivalent Name)" report
-- (route: statistics/member-type-wise-equivalent-manpower) in the menu + permission
-- tables, by cloning the existing 'statistics/member-type-wise-manpower' menu row and
-- copying every role's permissions onto the new menu. Same users get the same access.
--
-- Idempotent: safe to re-run. Run manually (auto-migration is disabled).

DECLARE @SrcRoute  NVARCHAR(300) = N'statistics/member-type-wise-manpower';
DECLARE @NewRoute  NVARCHAR(300) = N'statistics/member-type-wise-equivalent-manpower';
DECLARE @NewNameEn NVARCHAR(200) = N'Member Type Wise Manpower (Equivalent Name)';
DECLARE @NewNameBn NVARCHAR(200) = N'সদস্য প্রকার অনুযায়ী জনবল (সমতুল্য নাম)';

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
