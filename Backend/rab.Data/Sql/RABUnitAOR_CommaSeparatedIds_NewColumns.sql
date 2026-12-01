-- RAB Unit AOR: Add comma-separated DivisionIds, DistrictIds, UpazilaIds and 3 new columns.
-- Run once. DivisionIds, DistrictIds, UpazilaIds store comma-separated IDs (e.g. "1,2,3"). NULL/empty = none.
-- New: LocationOfBattalionHQ (number), NumberOfCamp (number), NameOfCamps (text).

-- 1. Add new columns
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DivisionIds')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [DivisionIds] NVARCHAR(500) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DistrictIds')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [DistrictIds] NVARCHAR(500) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'UpazilaIds')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [UpazilaIds] NVARCHAR(1000) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'LocationOfBattalionHQ')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [LocationOfBattalionHQ] INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'NumberOfCamp')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [NumberOfCamp] INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'NameOfCamps')
    ALTER TABLE [dbo].[RABUnitAOR] ADD [NameOfCamps] NVARCHAR(1000) NULL;
GO

-- 2. Migrate existing DivisionId, DistrictId, UpazilaId into comma-separated columns (if columns exist)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DivisionId')
BEGIN
    UPDATE [dbo].[RABUnitAOR]
    SET DivisionIds = CAST(DivisionId AS NVARCHAR(20))
    WHERE DivisionIds IS NULL AND DivisionId IS NOT NULL;
END
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DistrictId')
BEGIN
    UPDATE [dbo].[RABUnitAOR]
    SET DistrictIds = CAST(DistrictId AS NVARCHAR(20))
    WHERE DistrictIds IS NULL AND DistrictId IS NOT NULL;
END
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'UpazilaId')
BEGIN
    UPDATE [dbo].[RABUnitAOR]
    SET UpazilaIds = CAST(UpazilaId AS NVARCHAR(20))
    WHERE UpazilaIds IS NULL AND UpazilaId IS NOT NULL;
END
GO

-- 3. Drop unique index on UpazilaId (no longer applicable)
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RABUnitAOR_UpazilaId_Unique' AND object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]'))
    DROP INDEX [IX_RABUnitAOR_UpazilaId_Unique] ON [dbo].[RABUnitAOR];
GO

-- 4. Drop foreign key constraints on old columns (required before dropping columns)
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RABUnitAOR_Division' AND parent_object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]'))
    ALTER TABLE [dbo].[RABUnitAOR] DROP CONSTRAINT [FK_RABUnitAOR_Division];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RABUnitAOR_District' AND parent_object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]'))
    ALTER TABLE [dbo].[RABUnitAOR] DROP CONSTRAINT [FK_RABUnitAOR_District];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RABUnitAOR_Upazila' AND parent_object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]'))
    ALTER TABLE [dbo].[RABUnitAOR] DROP CONSTRAINT [FK_RABUnitAOR_Upazila];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RABUnitAOR_UpazilaId' AND parent_object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]'))
    ALTER TABLE [dbo].[RABUnitAOR] DROP CONSTRAINT [FK_RABUnitAOR_UpazilaId];
GO

-- 5. Drop old columns
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DivisionId')
    ALTER TABLE [dbo].[RABUnitAOR] DROP COLUMN [DivisionId];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'DistrictId')
    ALTER TABLE [dbo].[RABUnitAOR] DROP COLUMN [DistrictId];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]') AND name = N'UpazilaId')
    ALTER TABLE [dbo].[RABUnitAOR] DROP COLUMN [UpazilaId];
GO
