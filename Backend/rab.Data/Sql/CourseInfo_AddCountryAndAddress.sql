-- Add Country (CommonCode CodeId of CodeType 'Country') and Address (free text)
-- columns to CourseInfo. Both are editable in the form, with values pre-filled
-- from the selected Training Institute as a convenience.

IF COL_LENGTH('dbo.CourseInfo', 'Country') IS NULL
BEGIN
    ALTER TABLE [dbo].[CourseInfo] ADD [Country] INT NULL;
END
GO

IF COL_LENGTH('dbo.CourseInfo', 'Address') IS NULL
BEGIN
    ALTER TABLE [dbo].[CourseInfo] ADD [Address] NVARCHAR(255) NULL;
END
GO
