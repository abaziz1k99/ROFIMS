-- Add FilesReferences column to RankConfirmationInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.RankConfirmationInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[RankConfirmationInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
