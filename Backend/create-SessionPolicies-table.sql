-- Creates the SessionPolicies singleton table and seeds the default row.
-- Holds global session-management rules:
--   IdleTimeoutMinutes    : auto-logout after N minutes of mouse/keyboard idle (1-1440).
--   LogoutOnBrowserClose  : when 1, frontend uses sessionStorage so closing the tab logs the user out.
--
-- Apply once. Idempotent: skips if table already exists.

IF NOT EXISTS (
    SELECT 1
    FROM   sys.tables
    WHERE  name = N'SessionPolicies'
    AND    SCHEMA_NAME(schema_id) = N'dbo'
)
BEGIN
    CREATE TABLE [dbo].[SessionPolicies]
    (
        [Id]                    INT NOT NULL,
        [IdleTimeoutMinutes]    INT NOT NULL CONSTRAINT [DF_SessionPolicies_IdleTimeoutMinutes]   DEFAULT 10,
        [LogoutOnBrowserClose]  BIT NOT NULL CONSTRAINT [DF_SessionPolicies_LogoutOnBrowserClose] DEFAULT 0,
        CONSTRAINT [PK_SessionPolicies]        PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SessionPolicies_Single] CHECK ([Id] = 1)
    );

    INSERT INTO [dbo].[SessionPolicies] ([Id], [IdleTimeoutMinutes], [LogoutOnBrowserClose])
    VALUES (1, 10, 0);
END
GO
