-- Add FilesReferences column to PersonalInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PersonalInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[PersonalInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
