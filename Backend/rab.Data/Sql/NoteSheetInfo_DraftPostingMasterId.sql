-- Add DraftPostingMasterId FK to NoteSheetInfo (links New Posting note sheet to DraftPostingMaster)
-- Run this script against your database.

-- Step 1: Add column if not exists
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'DraftPostingMasterId'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [DraftPostingMasterId] [int] NULL;
    PRINT 'Column NoteSheetInfo.DraftPostingMasterId added.';
END
GO

-- Step 2: Add FK constraint if column exists and constraint not present
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'DraftPostingMasterId'
)
   AND NOT EXISTS (
       SELECT 1 FROM sys.foreign_keys
       WHERE name = 'FK_NoteSheetInfo_DraftPostingMaster'
   )
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
    ADD CONSTRAINT [FK_NoteSheetInfo_DraftPostingMaster]
    FOREIGN KEY ([DraftPostingMasterId]) REFERENCES [dbo].[DraftPostingMaster]([Id]) ON DELETE NO ACTION;
    PRINT 'FK_NoteSheetInfo_DraftPostingMaster created.';
END
GO
