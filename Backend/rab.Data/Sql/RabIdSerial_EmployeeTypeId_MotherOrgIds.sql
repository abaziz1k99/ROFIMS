-- RAB ID Serial: Replace OfficerTypeId with EmployeeTypeId, add MotherOrgIds for multi-select Mother Org.
-- Run once. MotherOrgIds stores comma-separated OrgIds (e.g. "1,2,3"). NULL/empty = applies to all.

-- 1. Rename OfficerTypeId to EmployeeTypeId (if column exists)
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[RABIdSerial]') AND name = N'OfficerTypeId'
)
BEGIN
    EXEC sp_rename 'dbo.RABIdSerial.OfficerTypeId', 'EmployeeTypeId', 'COLUMN';
END
GO

-- 2. Add MotherOrgIds column (comma-separated OrgIds)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[RABIdSerial]') AND name = N'MotherOrgIds'
)
BEGIN
    ALTER TABLE [dbo].[RABIdSerial]
    ADD [MotherOrgIds] NVARCHAR(500) NULL;
END
GO
