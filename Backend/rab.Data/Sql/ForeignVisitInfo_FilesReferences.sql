-- Add FilesReferences column to ForeignVisitInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ForeignVisitInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[ForeignVisitInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
