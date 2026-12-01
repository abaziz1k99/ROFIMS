-- Adds CanSelfResetPassword (bit) column to AspNetRoles.
-- When 0 (false), users in this role cannot use the "Forgot Password" self-service flow —
-- they must contact an admin who has reset permission for their role.
-- Defaults to 1 (true) so existing roles keep working unchanged.
--
-- Apply once. Idempotent: skips if column already exists.

IF NOT EXISTS (
    SELECT 1
    FROM   sys.columns
    WHERE  object_id = OBJECT_ID(N'[dbo].[AspNetRoles]')
    AND    name      = N'CanSelfResetPassword'
)
BEGIN
    ALTER TABLE [dbo].[AspNetRoles]
    ADD [CanSelfResetPassword] BIT NOT NULL CONSTRAINT [DF_AspNetRoles_CanSelfResetPassword] DEFAULT 1;
END
GO

-- To restrict a role from self-service reset (forces admin-assisted reset only):
--
--   UPDATE [dbo].[AspNetRoles]
--   SET    [CanSelfResetPassword] = 0
--   WHERE  [Name] = N'Master Admin';
