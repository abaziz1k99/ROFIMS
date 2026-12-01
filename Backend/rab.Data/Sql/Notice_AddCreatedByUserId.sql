-- Adds CreatedByUserId (Identity GUID of the publisher) to Notice.
-- Used for: (1) creator can always see their own notice, (2) skip self when
-- notifying on publish, (3) resolve publisher rank + name for display.
-- Idempotent — safe to re-run.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'CreatedByUserId'
      AND Object_ID = Object_ID(N'[dbo].[Notice]')
)
BEGIN
    ALTER TABLE [dbo].[Notice] ADD [CreatedByUserId] NVARCHAR(450) NULL;
END
GO
