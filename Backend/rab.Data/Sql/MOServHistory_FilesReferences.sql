-- Add FilesReferences column to MOServHistory (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MOServHistory') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[MOServHistory]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
