-- MovementInfo: source references for movements raised from the New-Posting flow
-- (pending-posting-joining redirect).
--   NoteSheetId   → the posting NoteSheetInfo the movement originated from
--   OfficeOrderId → the PostingOrderMaster ("office order") the movement originated from
-- Both nullable; movements created directly on the Movement form leave them NULL.

IF COL_LENGTH('dbo.MovementInfo', 'NoteSheetId') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [NoteSheetId] INT NULL;
END
GO

IF COL_LENGTH('dbo.MovementInfo', 'OfficeOrderId') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [OfficeOrderId] INT NULL;
END
GO
