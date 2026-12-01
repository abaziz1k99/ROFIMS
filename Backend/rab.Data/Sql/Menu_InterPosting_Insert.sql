INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (N'Add Draft Inter Posting', N'খসড়া আন্তঃপোস্টিং যোগ করুন', 11, N'pi-fw pi-file-edit', 'pi', NULL, 1, N'/posting/add-draft-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 8, 1, 1, NULL, 'system', 'system');

-- 2. Update existing "Inter-Posting Order" (Id = 111) → enable it & set correct router
UPDATE dbo.Menu
SET RouterName    = N'/posting/inter-posting-notesheet-generate',
    MenuNameEn    = N'Inter Posting Order Note Sheet',
    MenuNameBangla = N'আন্তঃপোস্টিং আদেশ নোটশীট',
    IsVisible     = 1,
    IsActive      = 1,
    SortOrder     = 9,
    LastUpdatedBy = 'system',
    Lastupdate    = SYSDATETIMEOFFSET()
WHERE Id = 111;