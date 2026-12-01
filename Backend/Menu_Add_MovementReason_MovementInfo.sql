-- ============================================================================
-- Add Menu rows for Movement Reason (basic setup) + Create Movement,
-- and grant all existing roles full permissions on them.
-- Safe to re-run: existing rows are skipped.
-- ============================================================================

BEGIN TRANSACTION;

DECLARE @movementReasonId INT;
DECLARE @movementInfoId   INT;

-- ── Movement Reason ─────────────────────────────────────────────────────────
SELECT @movementReasonId = Id FROM dbo.Menu WHERE RouterName = N'/basic-setup/movement-reason';

IF @movementReasonId IS NULL
BEGIN
    DECLARE @nextId1 INT = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menu);
    DECLARE @nextSort1 INT = (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.Menu WHERE ParentMenuId = 8);

    SET IDENTITY_INSERT dbo.Menu ON;
    INSERT INTO dbo.Menu
        (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES
        (@nextId1, N'Movement Reason', N'মুভমেন্টের কারণ', 8, N'pi-fw pi-arrows-h', 'pi', NULL,
         1, N'/basic-setup/movement-reason', 0, NULL, 0, NULL, NULL,
         NULL, @nextSort1, 1, 1, N'MovementReason', 'system', 'system');
    SET IDENTITY_INSERT dbo.Menu OFF;

    SET @movementReasonId = @nextId1;
END

-- ── Create Movement (parent: Permanent Posting = 4) ────────────────────────
SELECT @movementInfoId = Id FROM dbo.Menu WHERE RouterName = N'/movement-info';

IF @movementInfoId IS NULL
BEGIN
    DECLARE @nextId2 INT = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menu);
    DECLARE @nextSort2 INT = (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.Menu WHERE ParentMenuId = 4);

    SET IDENTITY_INSERT dbo.Menu ON;
    INSERT INTO dbo.Menu
        (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES
        (@nextId2, N'Create Movement', N'মুভমেন্ট তৈরি', 4, N'pi-fw pi-send', 'pi', NULL,
         1, N'/movement-info', 0, NULL, 0, NULL, NULL,
         NULL, @nextSort2, 1, 1, N'MovementInfo', 'system', 'system');
    SET IDENTITY_INSERT dbo.Menu OFF;

    SET @movementInfoId = @nextId2;
END

-- ── Grant full perms to every existing role for both menus ─────────────────
INSERT INTO dbo.RoleMenuPermission
    (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
     CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
SELECT r.Id, @movementReasonId, 1, 1, 1, 1, 1,
       'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM dbo.AspNetRoles r
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RoleMenuPermission p
    WHERE p.RoleId = r.Id AND p.MenuId = @movementReasonId
);

INSERT INTO dbo.RoleMenuPermission
    (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
     CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
SELECT r.Id, @movementInfoId, 1, 1, 1, 1, 1,
       'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM dbo.AspNetRoles r
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RoleMenuPermission p
    WHERE p.RoleId = r.Id AND p.MenuId = @movementInfoId
);

COMMIT;

-- Verify
SELECT Id, MenuNameEn, RouterName, ParentMenuId, SortOrder
FROM dbo.Menu
WHERE RouterName IN (N'/basic-setup/movement-reason', N'/movement-info');

SELECT p.MenuId, m.MenuNameEn, p.RoleId, p.CanView, p.CanInsert, p.CanUpdate, p.CanDelete
FROM dbo.RoleMenuPermission p
JOIN dbo.Menu m ON m.Id = p.MenuId
WHERE m.RouterName IN (N'/basic-setup/movement-reason', N'/movement-info')
ORDER BY m.MenuNameEn, p.RoleId;
