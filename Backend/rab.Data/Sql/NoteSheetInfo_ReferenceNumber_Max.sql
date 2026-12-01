-- Change ReferenceNumber to nvarchar(max) for NoteSheetInfo
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'ReferenceNumber')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ALTER COLUMN [ReferenceNumber] [nvarchar](max) NULL;
    PRINT 'Column NoteSheetInfo.ReferenceNumber altered to nvarchar(max).';
END
ELSE
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [ReferenceNumber] [nvarchar](max) NULL;
    PRINT 'Column NoteSheetInfo.ReferenceNumber added as nvarchar(max).';
END
GO

-- Change ReferenceNumber to nvarchar(max) for DraftPostingNoteSheet (if table exists)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingNoteSheet')
   AND EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DraftPostingNoteSheet') AND name = 'ReferenceNumber')
BEGIN
    ALTER TABLE [dbo].[DraftPostingNoteSheet] ALTER COLUMN [ReferenceNumber] [nvarchar](max) NULL;
    PRINT 'Column DraftPostingNoteSheet.ReferenceNumber altered to nvarchar(max).';
END
GO
