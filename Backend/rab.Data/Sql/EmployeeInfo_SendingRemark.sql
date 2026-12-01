-- Alter EmployeeInfo: add SendingRemark column
-- Stores the remark entered when sending an employee from Supernumerary List to new posting list.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[EmployeeInfo]') AND name = 'SendingRemark'
)
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [SendingRemark] NVARCHAR(500) NULL;
END
GO
