-- ============================================================================
-- ROFIMS — Drop & create ALL Movement-related menu entries + role permissions.
-- ----------------------------------------------------------------------------
-- Safe to re-run. Removes existing rows for every Movement-related route
-- before re-inserting them so the seed is authoritative.
--
-- Visible entries (sidebar):
--   Parent 4  (Permanent Posting):
--     /movement-info                          - Create Movement
--     /movement-list                          - Movement List
--   Parent 8  (Basic Setup):
--     /basic-setup/movement-reason            - Movement Reason
--     /basic-setup/movement-letter-number-config - Movement Letter Number Config
--
-- Hidden entries (preview routes — needed for canUpdate / canInsert to gate
-- Edit / Print correctly, but not shown in sidebar):
--     /notesheet-preview/article-47-handover
--     /notesheet-preview/article-47-takeover
--     /notesheet-preview/mo
--
-- Permissions: every existing role in AspNetRoles is granted Full perms on
-- every new menu. Refine via /role-menu-permission UI afterwards if needed.
-- ============================================================================

BEGIN TRANSACTION;

----------------------------------------------------------------------
-- 1. Drop existing Movement-related menu rows + their permissions
----------------------------------------------------------------------
DECLARE @MovementRoutes TABLE (RouterName NVARCHAR(200));
INSERT INTO @MovementRoutes (RouterName) VALUES
    (N'/movement-info'),
    (N'/movement-list'),
    (N'/movement-list/cc'),
    (N'/movement-list/mo'),
    (N'/movement-list/article-47-handover'),
    (N'/movement-list/article-47-takeover'),
    (N'/basic-setup/movement-reason'),
    (N'/basic-setup/movement-letter-number-config'),
    (N'/notesheet-preview/article-47-handover'),
    (N'/notesheet-preview/article-47-takeover'),
    (N'/notesheet-preview/mo');

DELETE p
FROM   dbo.RoleMenuPermission p
JOIN   dbo.Menu m            ON m.Id = p.MenuId
WHERE  m.RouterName IN (SELECT RouterName FROM @MovementRoutes);

DELETE FROM dbo.Menu
WHERE  RouterName IN (SELECT RouterName FROM @MovementRoutes);

----------------------------------------------------------------------
-- 2. Re-insert menu rows (auto-generated IDs).
--    Sort order = MAX(SortOrder)+offset within each parent.
----------------------------------------------------------------------
DECLARE @PostingParent INT = 4;   -- "Permanent Posting"
DECLARE @SetupParent   INT = 8;   -- "Basic Setup"

DECLARE @PostingSort INT = (SELECT ISNULL(MAX(SortOrder), 0) FROM dbo.Menu WHERE ParentMenuId = @PostingParent);
DECLARE @SetupSort   INT = (SELECT ISNULL(MAX(SortOrder), 0) FROM dbo.Menu WHERE ParentMenuId = @SetupParent);

-- Visible — Permanent Posting (parent 4)
INSERT INTO dbo.Menu
    (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
     MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
     RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
    (N'Create Movement',                       N'মুভমেন্ট তৈরি',                       @PostingParent, N'pi-fw pi-send',              'pi', NULL, 1, N'/movement-info',                       0, NULL, 0, NULL, NULL, NULL, @PostingSort + 1, 1, 1, N'MovementInfo',           'system', 'system'),
    (N'Movement List',                         N'মুভমেন্ট তালিকা',                     @PostingParent, N'pi-fw pi-list',              'pi', NULL, 1, N'/movement-list',                       0, NULL, 0, NULL, NULL, NULL, @PostingSort + 2, 1, 1, N'MovementInfo',           'system', 'system');

-- Visible — Basic Setup (parent 8)
INSERT INTO dbo.Menu
    (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
     MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
     RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
    (N'Movement Reason',              N'মুভমেন্টের কারণ',         @SetupParent, N'pi-fw pi-arrows-h',          'pi', NULL, 1, N'/basic-setup/movement-reason',                0, NULL, 0, NULL, NULL, NULL, @SetupSort + 1, 1, 1, N'MovementReason',            'system', 'system'),
    (N'Movement Letter Number Config', N'মুভমেন্ট নং কনফিগারেশন',  @SetupParent, N'pi-fw pi-hashtag',           'pi', NULL, 1, N'/basic-setup/movement-letter-number-config',  0, NULL, 0, NULL, NULL, NULL, @SetupSort + 2, 1, 1, N'MovementLetterNumberConfig', 'system', 'system');

-- Hidden — Preview routes (IsVisible = 0). Parent kept under Permanent Posting
-- so admins can find them in the role-menu-permission UI if they need to tweak.
INSERT INTO dbo.Menu
    (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
     MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
     RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
    (N'Article 47 (Handover) Preview', N'ধারা ৪৭ (অর্পণ) প্রিভিউ', @PostingParent, N'pi-fw pi-file',  'pi', NULL, 1, N'/notesheet-preview/article-47-handover', 0, NULL, 0, NULL, NULL, NULL, @PostingSort +  3, 0, 1, N'MovementInfo', 'system', 'system'),
    (N'Article 47 (Takeover) Preview', N'ধারা ৪৭ (গ্রহণ) প্রিভিউ', @PostingParent, N'pi-fw pi-file',  'pi', NULL, 1, N'/notesheet-preview/article-47-takeover', 0, NULL, 0, NULL, NULL, NULL, @PostingSort +  4, 0, 1, N'MovementInfo', 'system', 'system'),
    (N'MO Preview',                    N'এমও প্রিভিউ',             @PostingParent, N'pi-fw pi-file',  'pi', NULL, 1, N'/notesheet-preview/mo',                  0, NULL, 0, NULL, NULL, NULL, @PostingSort +  5, 0, 1, N'MovementInfo', 'system', 'system');

----------------------------------------------------------------------
-- 3. Grant full permissions to every existing role on every new menu.
--    Idempotent — re-insert is impossible because section 1 wiped permissions.
----------------------------------------------------------------------
INSERT INTO dbo.RoleMenuPermission
    (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
     CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
SELECT r.Id, m.Id, 1, 1, 1, 1, 1,
       'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM   dbo.AspNetRoles r
CROSS JOIN dbo.Menu m
WHERE  m.RouterName IN (SELECT RouterName FROM @MovementRoutes);

COMMIT;
GO


----------------------------------------------------------------------
-- 4. Verify
----------------------------------------------------------------------
SELECT m.Id, m.MenuNameEn, m.RouterName, m.ParentMenuId, m.SortOrder, m.IsVisible
FROM   dbo.Menu m
WHERE  m.RouterName LIKE N'/movement%'
   OR  m.RouterName LIKE N'/basic-setup/movement%'
   OR  m.RouterName LIKE N'/notesheet-preview/article-47%'
   OR  m.RouterName LIKE N'/notesheet-preview/mo'
ORDER BY m.ParentMenuId, m.SortOrder;

SELECT m.MenuNameEn, COUNT(*) AS RolePermissionsGranted
FROM   dbo.RoleMenuPermission p
JOIN   dbo.Menu m ON m.Id = p.MenuId
WHERE  m.RouterName LIKE N'/movement%'
   OR  m.RouterName LIKE N'/basic-setup/movement%'
   OR  m.RouterName LIKE N'/notesheet-preview/article-47%'
   OR  m.RouterName LIKE N'/notesheet-preview/mo'
GROUP BY m.MenuNameEn
ORDER BY m.MenuNameEn;

SELECT '✓ Movement menu seed complete — users must log out and back in.' AS Status;
GO
