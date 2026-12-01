-- Add Batch and SpecialQualifications columns to EmployeeInfo.
-- Batch: CommonCode codeId (Batch type - Course/BCS/Dept/Other). Captured now at basic-info entry (moved from EmployeePersonalInfo).
-- SpecialQualifications: comma-separated CommonCode ids of SpecialQualification type, e.g. "12,45,78".

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'Batch')
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [Batch] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'SpecialQualifications')
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [SpecialQualifications] VARCHAR(200) NULL;
END
GO
