-- Add FilesReferences column to NomineeInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NomineeInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[NomineeInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
