-- Creates RoleUserAccessRules: which roles' user accounts a role may see / manage, per action.
--   RoleId       = the role holding the rule
--   TargetRoleId = a role Id, or '*' for all roles (including roles created later)
--   Can*         = allowed actions. Every action implies CanView (the API normalises on save).
--
-- "Full access" = a '*' row with all six flags set (replaces CanResetRoleIds = '["*"]').
--
-- Apply once. Idempotent: table creation and backfill both skip work already done.
-- Replaces AspNetRoles.CanResetRoleIds, which is left in place (no longer read) for rollback.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- TargetRoleId is 400 (not 450) so the unique (RoleId, TargetRoleId) key stays under SQL Server's 1700-byte limit.
IF OBJECT_ID(N'[dbo].[RoleUserAccessRules]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[RoleUserAccessRules] (
        [Id]               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RoleUserAccessRules PRIMARY KEY,
        [RoleId]           NVARCHAR(450) NOT NULL,
        [TargetRoleId]     NVARCHAR(400) NOT NULL,
        [CanView]          BIT NOT NULL CONSTRAINT DF_RUAR_View    DEFAULT 0,
        [CanCreate]        BIT NOT NULL CONSTRAINT DF_RUAR_Create  DEFAULT 0,
        [CanEdit]          BIT NOT NULL CONSTRAINT DF_RUAR_Edit    DEFAULT 0,
        [CanDisable]       BIT NOT NULL CONSTRAINT DF_RUAR_Disable DEFAULT 0,
        [CanResetPassword] BIT NOT NULL CONSTRAINT DF_RUAR_Reset   DEFAULT 0,
        [CanForceLogout]   BIT NOT NULL CONSTRAINT DF_RUAR_Logout  DEFAULT 0,
        [UpdatedBy]        NVARCHAR(256) NULL,
        [UpdatedAt]        DATETIME2 NOT NULL CONSTRAINT DF_RUAR_UpdatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_RoleUserAccessRules_Role_Target UNIQUE ([RoleId], [TargetRoleId]),
        CONSTRAINT FK_RoleUserAccessRules_Role FOREIGN KEY ([RoleId])
            REFERENCES [dbo].[AspNetRoles]([Id]) ON DELETE CASCADE
    );
END
GO

-- Backfill from the old allowlist: every role ID it held becomes a rule with all six actions
-- (exactly what the old list allowed, plus View). Requires compatibility level 130+ (OPENJSON).
INSERT INTO [dbo].[RoleUserAccessRules]
       (RoleId, TargetRoleId, CanView, CanCreate, CanEdit, CanDisable, CanResetPassword, CanForceLogout, UpdatedBy)
SELECT r.Id, j.[value], 1, 1, 1, 1, 1, 1, N'migration:CanResetRoleIds'
FROM   [dbo].[AspNetRoles] r
CROSS APPLY OPENJSON(r.CanResetRoleIds) j
WHERE  ISJSON(r.CanResetRoleIds) = 1
  AND  (j.[value] = N'*' OR EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] t WHERE t.Id = j.[value]))
  AND  NOT EXISTS (SELECT 1 FROM [dbo].[RoleUserAccessRules] x
                   WHERE x.RoleId = r.Id AND x.TargetRoleId = j.[value]);
GO

-- Check: one row per role ID that was in CanResetRoleIds.
--   SELECT r.Name, x.TargetRoleId, t.Name AS TargetName
--   FROM RoleUserAccessRules x
--   JOIN AspNetRoles r ON r.Id = x.RoleId
--   LEFT JOIN AspNetRoles t ON t.Id = x.TargetRoleId
--   ORDER BY r.Name;
