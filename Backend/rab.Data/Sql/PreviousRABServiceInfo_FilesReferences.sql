-- Add FilesReferences column to PreviousRABServiceInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
