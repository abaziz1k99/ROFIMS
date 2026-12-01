-- Adds CanResetRoleIds JSON-string column to AspNetRoles.
-- Stores an array of role IDs whose users this role may reset passwords for.
--   '["*"]'                 = may reset any role's users
--   '["<roleId>", ...]'     = may reset only those role IDs
--   NULL or '[]'            = may not reset anyone
--
-- Apply once. Idempotent: skips if column already exists.

IF NOT EXISTS (
    SELECT 1
    FROM   sys.columns
    WHERE  object_id = OBJECT_ID(N'[dbo].[AspNetRoles]')
    AND    name      = N'CanResetRoleIds'
)
BEGIN
    ALTER TABLE [dbo].[AspNetRoles]
    ADD [CanResetRoleIds] NVARCHAR(MAX) NULL;
END
GO

-- After applying, grant your top-tier role (e.g. "Master Admin") permission to reset everyone:
--
--   UPDATE [dbo].[AspNetRoles]
--   SET    [CanResetRoleIds] = N'["*"]'
--   WHERE  [Name] = N'Master Admin';
--
-- For an "Admin" role that may reset everyone except a specific role (e.g. "Super Admin"),
-- list the exact role IDs to allow (NOT names — IDs survive renames):
--
--   DECLARE @adminId      NVARCHAR(450) = (SELECT Id FROM AspNetRoles WHERE Name = N'Admin');
--   DECLARE @userId       NVARCHAR(450) = (SELECT Id FROM AspNetRoles WHERE Name = N'User');
--   -- ...add other allowed role IDs...
--   UPDATE AspNetRoles
--   SET    CanResetRoleIds = N'["' + @adminId + N'","' + @userId + N'"]'
--   WHERE  Name = N'Admin';
