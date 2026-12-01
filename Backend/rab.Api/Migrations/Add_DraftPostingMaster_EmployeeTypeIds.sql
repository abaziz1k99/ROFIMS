-- Add EmployeeTypeIds (comma-separated CommonCode ids, CodeType = 'EmployeeType' / Member Type)
-- to the Add-Draft posting masters. Used to record which member types a draft posting list targets;
-- the list view resolves the ids to names (BN/EN) via CommonCode.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'EmployeeTypeIds' AND Object_ID = Object_ID(N'dbo.DraftPostingMaster')
)
BEGIN
    ALTER TABLE [dbo].[DraftPostingMaster] ADD [EmployeeTypeIds] NVARCHAR(200) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'EmployeeTypeIds' AND Object_ID = Object_ID(N'dbo.DraftInterPostingMaster')
)
BEGIN
    ALTER TABLE [dbo].[DraftInterPostingMaster] ADD [EmployeeTypeIds] NVARCHAR(200) NULL;
END
GO
