/* Run against the ROFIMS database before deploying the rebuilt API/frontend.
   Rerunnable. All roles default to denied; grant explicitly in Role Menu Permissions. */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.RoleMenuPermission', 'CanSpecialView') IS NULL
    ALTER TABLE dbo.RoleMenuPermission ADD CanSpecialView BIT NOT NULL
        CONSTRAINT DF_RoleMenuPermission_CanSpecialView DEFAULT (0) WITH VALUES;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE PermissionKey = N'MemberProfileSensitiveInfo')
BEGIN
    DECLARE @ParentId INT = (
        SELECT TOP (1) COALESCE(ParentMenuId, Id) FROM dbo.Menu
        WHERE RouterName IN (N'/presently-serving-members', N'presently-serving-members', N'/ex-members', N'ex-members')
        ORDER BY Id);
    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, MenuType,
         ExactMatch, IsExternal, SortOrder, IsVisible, IsActive, PermissionKey,
         CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES
        (N'Member Profile Sensitive Information', N'সদস্য প্রোফাইলের সংবেদনশীল তথ্য',
         @ParentId, N'pi-lock', 'pi', 3, 0, 0, 999, 0, 1, N'MemberProfileSensitiveInfo',
         'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
END;
GO
PRINT 'Special View installed. Enable Special View on Member Profile Sensitive Information for intended roles only.';
GO
