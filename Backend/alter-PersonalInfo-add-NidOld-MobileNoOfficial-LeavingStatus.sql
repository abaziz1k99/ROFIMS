-- Add NidOld, MobileNoOfficial, and LeavingStatus columns to [dbo].[PersonalInfo]
-- Run against database: ROFIMS
-- Safe to run multiple times: each ALTER is guarded by an existence check.

USE [ROFIMS]
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PersonalInfo]') AND name = 'NidOld'
)
BEGIN
    ALTER TABLE [dbo].[PersonalInfo] ADD [NidOld] NVARCHAR(17) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PersonalInfo]') AND name = 'MobileNoOfficial'
)
BEGIN
    ALTER TABLE [dbo].[PersonalInfo] ADD [MobileNoOfficial] VARCHAR(50) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PersonalInfo]') AND name = 'LeavingStatus'
)
BEGIN
    ALTER TABLE [dbo].[PersonalInfo] ADD [LeavingStatus] BIT NULL;
END
GO
