-- Add FilesReferences column to PromotionInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PromotionInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[PromotionInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
