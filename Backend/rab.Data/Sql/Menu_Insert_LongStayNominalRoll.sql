-- ============================================================
-- Menu Insert : Nominal Roll of Stay in RAB Above N Years
-- ============================================================
-- Adds a child entry pointing at /report-long-stay-nominal-roll.
-- Parent is auto-resolved from an existing sibling report menu.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-long-stay-nominal-roll')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) ParentMenuId
        FROM dbo.Menu
        WHERE RouterName IN (N'/report-family-occupation', N'/report-address-location',
                             N'/report-pending-inter-posting', N'/report-supernumerary',
                             N'/report-unit-duration-nominal-roll')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Stay in RAB Above N Years',
         N'র‍্যাবে নির্দিষ্ট বছরের অধিক অবস্থানরত সদস্যের তালিকা',
         @ParentId,
         N'pi-fw pi-clock',
         'pi',
         NULL,
         1,
         N'/report-long-stay-nominal-roll',
         0, NULL, 0, NULL, NULL, NULL,
         51, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
