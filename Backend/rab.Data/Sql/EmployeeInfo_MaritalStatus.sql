-- Add MaritalStatus column to EmployeeInfo (CommonCode codeId for MaritalStatus type: Single, Married, etc.)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'MaritalStatus')
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [MaritalStatus] INT NULL;
END
GO
