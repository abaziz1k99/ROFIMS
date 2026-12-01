-- Add FilesReferences column to BankAccInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.BankAccInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[BankAccInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
