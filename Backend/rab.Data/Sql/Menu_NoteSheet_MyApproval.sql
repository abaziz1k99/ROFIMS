-- ============================================================
-- Menu seed: System-Generate "My Approval" note-sheet lists
--   /notesheet-list/my-approval                  (General)      -> same parent as /notesheet-list/pending                 (9)
--   /notesheet-list/my-approval-ex-bd-leave       (ExBDLeave)    -> same parent as /notesheet-list/pending-ex-bd-leave     (4168)
--   /notesheet-list/my-approval-new-posting       (NewPosting)   -> same parent as /notesheet-list/pending-new-posting     (11)
--   /notesheet-list/my-approval-inter-posting     (InterPosting) -> same parent as /notesheet-list/pending-inter-posting   (2127)
--
-- These are the per-logged-in-user approval lists for system-generate note sheets.
-- The AuthGuard is fail-open (a route absent from the menu table is allowed for everyone),
-- so we BOTH insert the menu rows AND grant RoleMenuPermission — otherwise the permission
-- gate would silently not apply.
--
-- Each "My Approval" menu is placed under the SAME parent as its matching "Pending" list
-- (derived from the source row, so it stays correct across environments); the hardcoded
-- FallbackParent is used only if that pending list is missing.
--
-- Idempotent:
--   * each menu is inserted only when its RouterName is absent
--   * permissions are copied from the matching existing "pending" list, so the exact same
--     roles that can see Pending also see My Approval (skipping rows that already exist)
--
-- Run in SSMS after menu_script.sql.
-- ============================================================

SET NOCOUNT ON;

DECLARE @NewMenus TABLE (
    RouterName     NVARCHAR(300),
    MenuNameEn     NVARCHAR(200),
    MenuNameBangla NVARCHAR(200),
    FallbackParent INT,             -- used only if the source "pending" list is not found
    IconName       NVARCHAR(100),
    SortOrder      INT,
    SourceRouter   NVARCHAR(300)    -- existing "pending" list whose parent + role grants we copy
);

INSERT INTO @NewMenus (RouterName, MenuNameEn, MenuNameBangla, FallbackParent, IconName, SortOrder, SourceRouter)
VALUES
 (N'/notesheet-list/my-approval',               N'My Approval (Note-Sheet)',    N'আমার অনুমোদন (নোটশীট)',         9,    N'pi-fw pi-inbox', 10, N'/notesheet-list/pending'),
 (N'/notesheet-list/my-approval-ex-bd-leave',   N'My Approval (Ex-BD Leave)',   N'আমার অনুমোদন (এক্স-বিডি ছুটি)',  4168, N'pi-fw pi-inbox', 13, N'/notesheet-list/pending-ex-bd-leave'),
 (N'/notesheet-list/my-approval-new-posting',   N'My Approval (New Posting)',   N'আমার অনুমোদন (নতুন পোস্টিং)',    11,   N'pi-fw pi-inbox', 12, N'/notesheet-list/pending-new-posting'),
 (N'/notesheet-list/my-approval-inter-posting', N'My Approval (Inter Posting)', N'আমার অনুমোদন (আন্তঃপোস্টিং)',    2127, N'pi-fw pi-inbox', 13, N'/notesheet-list/pending-inter-posting');

-- 1. Insert the menu rows that don't already exist (matched by RouterName).
--    Parent = the SAME parent as the matching "pending" list (falls back to FallbackParent).
INSERT INTO dbo.Menu (
    MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName,
    ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive,
    PermissionKey, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate
)
SELECT
    n.MenuNameEn, n.MenuNameBangla, COALESCE(srcm.ParentMenuId, n.FallbackParent), n.IconName, 'pi', NULL, 1, n.RouterName,
    0, NULL, 0, NULL, NULL, NULL, n.SortOrder, 1, 1,
    NULL, 'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM @NewMenus n
LEFT JOIN dbo.Menu srcm ON srcm.RouterName = n.SourceRouter
WHERE NOT EXISTS (SELECT 1 FROM dbo.Menu m WHERE m.RouterName = n.RouterName);

-- 2. Grant RoleMenuPermission by copying the matching "pending" list's grants to the new menu.
INSERT INTO dbo.RoleMenuPermission (
    RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
    CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate
)
SELECT
    src.RoleId, newm.Id, src.CanView, src.CanInsert, src.CanUpdate, src.CanDelete, 1,
    'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM @NewMenus n
JOIN dbo.Menu newm ON newm.RouterName = n.RouterName
JOIN dbo.Menu srcm ON srcm.RouterName = n.SourceRouter
JOIN dbo.RoleMenuPermission src ON src.MenuId = srcm.Id
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RoleMenuPermission rmp
    WHERE rmp.MenuId = newm.Id AND rmp.RoleId = src.RoleId
);

-- Verify
SELECT m.Id, m.MenuNameEn, m.RouterName, m.ParentMenuId, m.SortOrder,
       (SELECT COUNT(*) FROM dbo.RoleMenuPermission r WHERE r.MenuId = m.Id) AS RoleGrants
FROM dbo.Menu m
WHERE m.RouterName LIKE N'/notesheet-list/my-approval%'
ORDER BY m.ParentMenuId, m.SortOrder;
