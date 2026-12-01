-- ============================================================
-- Menu Insert : List of Death Members Serving in RAB
-- ============================================================
-- Adds a child entry pointing at /report-deceased. Parent is auto-resolved
-- from any existing sibling report menu.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/report-deceased')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) ParentMenuId
        FROM dbo.Menu
        WHERE RouterName IN (N'/report-family-occupation', N'/report-address-location',
                             N'/report-pending-inter-posting', N'/report-supernumerary',
                             N'/report-unit-duration-nominal-roll',
                             N'/report-long-stay-nominal-roll',
                             N'/report-stay-after-reliever-joined')
          AND ParentMenuId IS NOT NULL
        ORDER BY ParentMenuId
    );

    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Death Members Serving in RAB',
         N'র‍্যাবে কর্মরত মৃত সদস্যদের তালিকা',
         @ParentId,
         N'pi-fw pi-heart',
         'pi',
         NULL,
         1,
         N'/report-deceased',
         0, NULL, 0, NULL, NULL, NULL,
         53, 1, 1, N'EmployeeInfo',
         'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET());
END;
