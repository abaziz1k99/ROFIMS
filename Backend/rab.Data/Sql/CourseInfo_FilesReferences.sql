-- Add FilesReferences column to CourseInfo (stores JSON array of { FileId, fileName } from FileInformation)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.CourseInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[CourseInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO
