IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NoteSheetReferenceEmployee') AND name = 'InformationJson')
BEGIN
    ALTER TABLE [dbo].[NoteSheetReferenceEmployee] ADD [InformationJson] NVARCHAR(MAX) NULL;
END
GO
