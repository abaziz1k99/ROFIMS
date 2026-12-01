-- Add FilesReferences column to NoteSheetInfo (stores JSON array of { FileId, fileName } from FileInformation)
-- Same pattern as MedicalInfo - no separate table for supporting documents
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
