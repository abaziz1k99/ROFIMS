-- ============================================================
-- Add IsDeleted (soft-delete) flag to UserNotification.
-- When a user deletes a notification we set IsDeleted = 1; the
-- GET endpoint then hides it. IsRead stays a separate true/false flag.
-- Idempotent — safe to re-run.
-- Run in SSMS after UserNotification_Create.sql.
-- ============================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.UserNotification') AND name = 'IsDeleted'
)
BEGIN
    ALTER TABLE dbo.UserNotification
        ADD IsDeleted BIT NOT NULL CONSTRAINT DF_UserNotification_IsDeleted DEFAULT (0);
END
GO
