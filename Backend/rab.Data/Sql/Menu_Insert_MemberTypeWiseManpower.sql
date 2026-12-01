-- ============================================================
-- Menu Insert : Organization & Employee Type Wise Manpower
-- ============================================================
-- Adds a child entry under the existing "Statistics" parent (Id = 2127)
-- pointing at /statistics/member-type-wise-manpower.
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/statistics/member-type-wise-manpower')
BEGIN
    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Organization & Employee Type Wise Manpower',
         N'বাহিনী ও কর্মচারী প্রকার অনুযায়ী জনবল',
         2127,
         N'pi-fw pi-users',
         'pi',
         NULL,
         1,
         N'/statistics/member-type-wise-manpower',
         0, NULL, 0, NULL, NULL, NULL,
         8, 1, 1, NULL,
         'system', SYSUTCDATETIME(), 'system', SYSUTCDATETIME());
END;
