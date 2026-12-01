-- Add FilesReferences column to EducationInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EducationInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[EducationInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
