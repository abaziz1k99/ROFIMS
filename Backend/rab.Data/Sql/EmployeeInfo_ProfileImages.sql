-- Add ProfileImages column to EmployeeInfo (stores JSON array of profile image ref: [{"FileId":2,"fileName":"<file name>"}])
-- Same structure as FilesReferences; frontend currently allows one profile image.
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'ProfileImages')
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [ProfileImages] NVARCHAR(MAX) NULL;
END
GO
