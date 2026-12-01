-- Add GradePoint column to EducationInfo (run once)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[EducationInfo]') AND name = 'GradePoint'
)
BEGIN
    ALTER TABLE [dbo].[EducationInfo]
    ADD [GradePoint] NVARCHAR(50) NULL;
END
GO
