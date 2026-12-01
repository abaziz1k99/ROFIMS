-- ============================================================================
-- Add Menu row for Note Sheet Subject (Basic Setup) and grant all existing
-- roles full permissions on it.
-- Safe to re-run: existing rows are skipped.
-- ============================================================================

BEGIN TRANSACTION;

DECLARE @noteSheetSubjectId INT;

SELECT @noteSheetSubjectId = Id FROM dbo.Menu WHERE RouterName = N'/basic-setup/notesheet-subject';

IF @noteSheetSubjectId IS NULL
BEGIN
    DECLARE @nextId   INT = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menu);
    DECLARE @nextSort INT = (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.Menu WHERE ParentMenuId = 8);

    SET IDENTITY_INSERT dbo.Menu ON;
    INSERT INTO dbo.Menu
        (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES
        (@nextId, N'Note Sheet Subject', N'নোট শিট বিষয়', 8, N'pi-fw pi-file-edit', 'pi', NULL,
         1, N'/basic-setup/notesheet-subject', 0, NULL, 0, NULL, NULL,
         NULL, @nextSort, 1, 1, N'NoteSheetSubject', 'system', 'system');
    SET IDENTITY_INSERT dbo.Menu OFF;

    SET @noteSheetSubjectId = @nextId;
END

-- ── Grant full perms to every existing role ────────────────────────────────
INSERT INTO dbo.RoleMenuPermission
    (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
     CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
SELECT r.Id, @noteSheetSubjectId, 1, 1, 1, 1, 1,
       'system', SYSDATETIMEOFFSET(), 'system', SYSDATETIMEOFFSET()
FROM dbo.AspNetRoles r
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RoleMenuPermission p
    WHERE p.RoleId = r.Id AND p.MenuId = @noteSheetSubjectId
);

COMMIT;

-- Verify
SELECT Id, MenuNameEn, MenuNameBangla, RouterName, ParentMenuId, SortOrder, IconName
FROM dbo.Menu
WHERE RouterName = N'/basic-setup/notesheet-subject';

SELECT p.MenuId, m.MenuNameEn, p.RoleId, p.CanView, p.CanInsert, p.CanUpdate, p.CanDelete
FROM dbo.RoleMenuPermission p
JOIN dbo.Menu m ON m.Id = p.MenuId
WHERE m.RouterName = N'/basic-setup/notesheet-subject'
ORDER BY p.RoleId;
