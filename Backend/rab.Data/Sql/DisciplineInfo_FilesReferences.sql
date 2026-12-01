-- Add FilesReferences column to DisciplineInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DisciplineInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[DisciplineInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
