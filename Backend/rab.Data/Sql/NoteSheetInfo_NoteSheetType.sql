-- Add NoteSheetType column to NoteSheetInfo (type name: General, ExBDLeave, NewPosting, InterPosting)
-- NoteSheetTypeId: 1=General, 3=ExBDLeave, 4=NewPosting, 5=InterPosting
-- Run this script against your database before using the application.

-- Step 1: Add column if not exists
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'NoteSheetType'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [NoteSheetType] [nvarchar](50) NULL;
    PRINT 'Column NoteSheetInfo.NoteSheetType added.';
END
GO

-- Step 2: Backfill from NoteSheetTypeId (run only after column exists)
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'NoteSheetType'
)
BEGIN
    UPDATE [dbo].[NoteSheetInfo] SET [NoteSheetType] = 'General' WHERE [NoteSheetTypeId] = 1;
    UPDATE [dbo].[NoteSheetInfo] SET [NoteSheetType] = 'ExBDLeave' WHERE [NoteSheetTypeId] = 3;
    UPDATE [dbo].[NoteSheetInfo] SET [NoteSheetType] = 'NewPosting' WHERE [NoteSheetTypeId] = 4;
    UPDATE [dbo].[NoteSheetInfo] SET [NoteSheetType] = 'InterPosting' WHERE [NoteSheetTypeId] = 5;
    PRINT 'NoteSheetType backfilled.';
END
GO
