-- ============================================================
-- Menu Insert : Punishment Report (report #23)
-- ============================================================
-- Adds a child entry pointing at /report-punishment.
-- Parent is auto-resolved from an existing sibling report menu.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-punishment')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) ParentMenuId
        FROM dbo.Menu
        WHERE RouterName IN (N'/report-family-occupation', N'/report-address-location',
                             N'/report-pending-inter-posting', N'/report-supernumerary',
                             N'/report-unit-duration-nominal-roll',
                             N'/report-long-stay-nominal-roll',
                             N'/report-stay-after-reliever-joined',
                             N'/report-near-home-district',
                             N'/report-joining-leave')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Punishment Report',
         N'শাস্তির প্রতিবেদন',
         @ParentId,
         N'pi-fw pi-flag',
         'pi',
         NULL,
         1,
         N'/report-punishment',
         0, NULL, 0, NULL, NULL, NULL,
         55, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
