-- ============================================================
-- Menu Insert : Employee Present-Status Report (overall)
-- ============================================================
-- Adds a child entry pointing at /report-present-status.
-- Parent is auto-resolved from an existing sibling report menu.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-present-status')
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
                             N'/report-joining-leave',
                             N'/report-punishment')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Present Status Report',
         N'কর্মচারীর বর্তমান অবস্থার প্রতিবেদন',
         @ParentId,
         N'pi-fw pi-id-card',
         'pi',
         NULL,
         1,
         N'/report-present-status',
         0, NULL, 0, NULL, NULL, NULL,
         56, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
