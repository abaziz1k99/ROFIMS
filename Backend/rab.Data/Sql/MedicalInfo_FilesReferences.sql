-- Add FilesReferences column to MedicalInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MedicalInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[MedicalInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
