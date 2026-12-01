-- Widen PersonalInfo.Height from tinyint (whole inches) to decimal(4,1)
-- so half-inch heights (e.g. 4ft 5.5in => 53.5 total inches) can be stored.
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.PersonalInfo')
      AND name = 'Height'
      AND system_type_id = TYPE_ID('tinyint')
)
BEGIN
    ALTER TABLE [dbo].[PersonalInfo] ALTER COLUMN [Height] [decimal](4, 1) NULL;
END
GO

-- Refresh dependent (non-schemabound) views so their metadata picks up the new type.
IF OBJECT_ID('dbo.vw_EmployeePersonalServiceOverview', 'V') IS NOT NULL
    EXEC sp_refreshview 'dbo.vw_EmployeePersonalServiceOverview';
GO

IF OBJECT_ID('dbo.vw_DynamicSearchEmployee', 'V') IS NOT NULL
    EXEC sp_refreshview 'dbo.vw_DynamicSearchEmployee';
GO
