-- ============================================================================
-- Menu row for "Corps Office" under Basic Setup (ParentMenuId = 8).
--
-- This script inserts ONLY the Menu row. Role permissions are handled
-- separately in dbo.RoleMenuPermission (inserted by you). The frontend reads
-- CanView / CanInsert / CanUpdate / CanDelete from RoleMenuPermission when the
-- view loads (getPermissionsByRoute) and shows/enables actions accordingly.
--
-- CreatedBy / LastUpdatedBy use the logged-in user's Id.
-- CreatedDate / Lastupdate use the current server time.
-- Safe to re-run: the row is skipped if the route already exists.
-- ============================================================================

-- Resolve the acting user's Id (dbo.AspNetUsers.Id) for CreatedBy / LastUpdatedBy.
DECLARE @UserId NVARCHAR(100);

-- Option A — pin a specific user: set the UserName (or Email) you log in with.
SELECT @UserId = Id FROM dbo.AspNetUsers WHERE UserName = N'admin';
-- SELECT @UserId = Id FROM dbo.AspNetUsers WHERE Email = N'admin@rab.gov.bd';

-- Option B — fallback to any existing user if Option A matched nothing.
IF @UserId IS NULL
    SELECT TOP (1) @UserId = Id FROM dbo.AspNetUsers ORDER BY UserName;

IF @UserId IS NULL
BEGIN
    RAISERROR('No users found in dbo.AspNetUsers - cannot set CreatedBy/LastUpdatedBy.', 16, 1);
    RETURN;
END

DECLARE @Now DATETIMEOFFSET = SYSDATETIMEOFFSET();

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/basic-setup/corps-office')
BEGIN
    DECLARE @nextId   INT = (SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Menu);
    DECLARE @nextSort INT = (SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.Menu WHERE ParentMenuId = 8);

    SET IDENTITY_INSERT dbo.Menu ON;
    INSERT INTO dbo.Menu
        (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
         MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
         RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (@nextId, N'Corps Office', N'কোর অফিস', 8, N'pi-fw pi-building', 'pi', NULL,
         1, N'/basic-setup/corps-office', 0, NULL, 0, NULL, NULL,
         NULL, @nextSort, 1, 1, N'CorpsOffice',
         @UserId, @Now, @UserId, @Now);
    SET IDENTITY_INSERT dbo.Menu OFF;
END

COMMIT;

-- Verify
SELECT Id, MenuNameEn, MenuNameBangla, RouterName, ParentMenuId, SortOrder, IconName,
       PermissionKey, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate
FROM dbo.Menu
WHERE RouterName = N'/basic-setup/corps-office';
