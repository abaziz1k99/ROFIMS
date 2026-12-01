-- ============================================================================
-- Add Menu row for Mother Organization Office Head (Basic Setup).
-- Parent: Basic Setup (Id = 8)   Route: /basic-setup/mother-org-office-head
--
-- Menu row ONLY. Role permissions (dbo.RoleMenuPermission: CanView / CanInsert /
-- CanUpdate / CanDelete) are assigned separately from the Role-Menu screen and
-- are read per-user by the frontend when the view loads.
--
-- CreatedBy / LastUpdatedBy resolve to a real Admin user (the UserName the app
-- itself records), falling back to 'system' if no user exists.
-- Safe to re-run: skips the insert when the route already exists.
-- ============================================================================

BEGIN TRANSACTION;

-- Attribute the row to a real user — prefer an Admin. This mirrors how the app
-- stores CreatedBy (the logged-in user's UserName). Swap u.UserName -> u.Id if
-- you'd rather store the identity id.
DECLARE @CreatedBy NVARCHAR(100) = (
    SELECT TOP (1) u.UserName
    FROM dbo.AspNetUsers u
    LEFT JOIN dbo.AspNetUserRoles ur ON ur.UserId = u.Id
    LEFT JOIN dbo.AspNetRoles r ON r.Id = ur.RoleId
    ORDER BY CASE WHEN r.Name = N'Admin' THEN 0 ELSE 1 END, u.UserName
);
IF @CreatedBy IS NULL SET @CreatedBy = N'system';

DECLARE @Now DATETIMEOFFSET(7) = SYSDATETIMEOFFSET();

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/basic-setup/mother-org-office-head')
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
        (@nextId,
         N'Mother Organization Office Head',              -- MenuNameEn
         N'মাতৃ সংস্থা অফিস প্রধান',                      -- MenuNameBangla
         8,                                               -- ParentMenuId: Basic Setup
         N'pi-fw pi-user-edit',                           -- IconName
         'pi',                                            -- IconType
         NULL,                                            -- CssClass
         1,                                               -- MenuType: AngularRoute
         N'/basic-setup/mother-org-office-head',          -- RouterName
         0,                                               -- ExactMatch
         NULL,                                            -- RouterOutlet
         0,                                               -- IsExternal
         NULL,                                            -- Url
         NULL,                                            -- Target
         NULL,                                            -- RouteParamsJson
         @nextSort,                                       -- SortOrder (append in Basic Setup)
         1,                                               -- IsVisible
         1,                                               -- IsActive
         N'MotherOrgOfficeHead',                          -- PermissionKey
         @CreatedBy, @Now, @CreatedBy, @Now);             -- CreatedBy/Date, LastUpdatedBy/Lastupdate
    SET IDENTITY_INSERT dbo.Menu OFF;
END

COMMIT;

-- Verify
SELECT Id, MenuNameEn, MenuNameBangla, RouterName, ParentMenuId, SortOrder, IconName,
       CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate
FROM dbo.Menu
WHERE RouterName = N'/basic-setup/mother-org-office-head';
