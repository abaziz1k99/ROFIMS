-- ============================================================
-- Menu Insert : Unit & Specific Duration wise Nominal Roll report
-- ============================================================
-- Adds a child entry pointing at /report-unit-duration-nominal-roll.
-- Parent is auto-resolved from an existing sibling (/report-family-occupation
-- or /report-address-location) so this script tolerates environments where
-- the "Employee Reports" parent menu Id differs.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-unit-duration-nominal-roll')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) ParentMenuId
        FROM dbo.Menu
        WHERE RouterName IN (N'/report-family-occupation', N'/report-address-location',
                             N'/report-pending-inter-posting', N'/report-supernumerary')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Unit & Specific Duration wise Nominal Roll',
         N'ইউনিট এবং র‍্যাবে নির্দিষ্ট অবস্থান ভিত্তিক নামীয় তালিকা',
         @ParentId,
         N'pi-fw pi-id-card',
         'pi',
         NULL,
         1,
         N'/report-unit-duration-nominal-roll',
         0, NULL, 0, NULL, NULL, NULL,
         50, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
