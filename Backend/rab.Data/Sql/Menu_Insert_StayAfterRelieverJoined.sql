-- ============================================================
-- Menu Insert : Nominal Roll of Stay in RAB after Reliever Joined
-- ============================================================
-- Adds a child entry pointing at /report-stay-after-reliever-joined.
-- Parent is auto-resolved from an existing sibling report menu.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-stay-after-reliever-joined')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) ParentMenuId
        FROM dbo.Menu
        WHERE RouterName IN (N'/report-family-occupation', N'/report-address-location',
                             N'/report-pending-inter-posting', N'/report-supernumerary',
                             N'/report-unit-duration-nominal-roll',
                             N'/report-long-stay-nominal-roll')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Stay in RAB after Reliever Joined',
         N'প্রতিস্থাপক যোগদানের পর র‍্যাবে অবস্থানরত সদস্যের তালিকা',
         @ParentId,
         N'pi-fw pi-user-plus',
         'pi',
         NULL,
         1,
         N'/report-stay-after-reliever-joined',
         0, NULL, 0, NULL, NULL, NULL,
         52, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
