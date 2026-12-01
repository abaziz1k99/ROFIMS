-- Convert Professional/Personal Qualification and Gallantry Awards/Decoration to multi-select.
-- Storage follows the existing SpecialQualifications pattern: a comma-separated list of
-- CommonCode CodeIds (e.g. "12,45,78") in a VARCHAR column.
--   ProfessionalQualification : INT          -> VARCHAR(200)
--   PersonalQualification     : INT          -> VARCHAR(200)
--   Awards                    : VARCHAR(50)  -> VARCHAR(200)
-- Existing single values (e.g. "12") are already valid one-element CSV — no backfill needed.

IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.PersonalInfo')
             AND name = 'ProfessionalQualification'
             AND system_type_id = TYPE_ID('int'))
BEGIN
    ALTER TABLE [dbo].[PersonalInfo]
    ALTER COLUMN [ProfessionalQualification] VARCHAR(200) NULL;
END
GO

IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.PersonalInfo')
             AND name = 'PersonalQualification'
             AND system_type_id = TYPE_ID('int'))
BEGIN
    ALTER TABLE [dbo].[PersonalInfo]
    ALTER COLUMN [PersonalQualification] VARCHAR(200) NULL;
END
GO

ALTER TABLE [dbo].[PersonalInfo]
ALTER COLUMN [Awards] VARCHAR(200) NULL;
GO
