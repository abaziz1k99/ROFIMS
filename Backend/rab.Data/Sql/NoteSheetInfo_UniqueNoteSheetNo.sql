-- Add unique filtered index on NoteSheetNo (excluding NULLs) to prevent duplicate notesheet numbers
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_NoteSheetInfo_NoteSheetNo'
      AND object_id = OBJECT_ID('dbo.NoteSheetInfo')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_NoteSheetInfo_NoteSheetNo]
    ON [dbo].[NoteSheetInfo] ([NoteSheetNo])
    WHERE [NoteSheetNo] IS NOT NULL;
END
GO
