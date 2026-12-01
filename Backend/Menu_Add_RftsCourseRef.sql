-- ============================================================================
-- Add the Menu rows for the RFTS Course / Reference pages and grant all
-- existing roles full permissions on them:
--
--   /emp-rfts-course-ref   — entry form (create / edit a course + its members)
--   /emp-rfts-course-list  — course list with expandable member panels
--
-- Both sit in the same menu group as /emp-send-to-course, so the parent and
-- sort position are derived from that row instead of hardcoded.
-- Safe to re-run: existing rows are skipped.
-- ============================================================================

BEGIN TRANSACTION;

-- Anchor to the existing RFTS entry point so the new items land in the same
-- group; fall back to the Employee group if /emp-send-to-course is not present.
DECLARE @parentId INT = (
    SELECT TOP (1) ParentMenuId FROM dbo.Menu WHERE RouterName = N'/emp-send-to-course'
);

IF @parentId IS NULL
    SET @parentId = (SELECT TOP (1) ParentMenuId FROM dbo.Menu WHERE RouterName = N'/emp-basic-info');

IF @parentId IS NULL
BEGIN
    ROLLBACK;
    RAISERROR (N'Could not resolve a parent menu: neither /emp-send-to-course nor /emp-basic-info exists in dbo.Menu.', 16, 1);
    RETURN;
END

-- ── The two pages, inserted in display order ───────────────────────────────
DECLARE @pages TABLE (
    RouterName   NVARCHAR(200),
    MenuNameEn   NVARCHAR(200),
    MenuNameBn   NVARCHAR(200),
    IconName     NVARCHAR(100),
    Ord          INT
);

INSERT INTO @pages (RouterName, MenuNameEn, MenuNameBn, IconName, Ord)
VALUES
    (N'/emp-rfts-course-ref',  N'RFTS Course / Reference',      N'আরএফটিএস কোর্স / রেফারেন্স',       N'pi-fw pi-book', 1),
    (N'/emp-rfts-course-list', N'RFTS Course / Reference List', N'আরএফটিএস কোর্স / রেফারেন্স তালিকা', N'pi-fw pi-list', 2);

DECLARE @routeName NVARCHAR(200), @nameEn NVARCHAR(200), @nameBn NVARCHAR(200), @icon NVARCHAR(100);
DECLARE @menuId INT, @nextId INT, @nextSort INT;

DECLARE page_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT RouterName, MenuNameEn, MenuNameBn, IconName FROM @pages ORDER BY Ord;

OPEN page_cursor;
FETCH NEXT FROM page_cursor INTO @routeName, @nameEn, @nameBn, @icon;

WHILE @@FETCH_STATUS = 0
BEGIN
    SELECT @menuId = Id FROM dbo.Menu WHERE RouterName = @routeName;

    IF @menuId IS NULL
    BEGIN
        SET @nextId   = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menu);
        SET @nextSort = (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.Menu WHERE ParentMenuId = @parentId);

        SET IDENTITY_INSERT dbo.Menu ON;
        INSERT INTO dbo.Menu
            (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
             MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
             RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
        VALUES
            (@nextId, @nameEn, @nameBn, @parentId, @icon, 'pi', NULL,
             1, @routeName, 0, NULL, 0, NULL, NULL,
             NULL, @nextSort, 1, 1, N'RftsCourseRef', 'system', 'system');
        SET IDENTITY_INSERT dbo.Menu OFF;

        SET @menuId = @nextId;
    END

    -- Grant full perms to every existing role
    INSERT INTO dbo.RoleMenuPermission
        (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
         CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
    SELECT r.Id, @menuId, 1, 1, 1, 1, 1,
           'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
    FROM dbo.AspNetRoles r
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.RoleMenuPermission p
        WHERE p.RoleId = r.Id AND p.MenuId = @menuId
    );

    SET @menuId = NULL;
    FETCH NEXT FROM page_cursor INTO @routeName, @nameEn, @nameBn, @icon;
END

CLOSE page_cursor;
DEALLOCATE page_cursor;

COMMIT;

-- Verify
SELECT Id, MenuNameEn, MenuNameBangla, RouterName, ParentMenuId, SortOrder, IconName, PermissionKey
FROM dbo.Menu
WHERE RouterName IN (N'/emp-rfts-course-ref', N'/emp-rfts-course-list')
ORDER BY SortOrder;

SELECT p.MenuId, m.MenuNameEn, p.RoleId, p.CanView, p.CanInsert, p.CanUpdate, p.CanDelete
FROM dbo.RoleMenuPermission p
JOIN dbo.Menu m ON m.Id = p.MenuId
WHERE m.RouterName IN (N'/emp-rfts-course-ref', N'/emp-rfts-course-list')
ORDER BY m.SortOrder, p.RoleId;
