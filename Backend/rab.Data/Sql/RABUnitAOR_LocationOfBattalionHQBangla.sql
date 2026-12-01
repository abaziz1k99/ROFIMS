-- RAB Unit AOR: Add LocationOfBattalionHQBangla column for the Bangla translation
-- of the Battalion HQ location. Mirrors the existing LocationOfBattalionHQ column.
-- Run once.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'LocationOfBattalionHQBangla')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [LocationOfBattalionHQBangla] NVARCHAR(200) NULL;
GO
