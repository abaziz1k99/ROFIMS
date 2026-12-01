-- ============================================================================
-- Add CC-only fields to MovementInfo:
--   ReleaseTime  NVARCHAR(20)  NULL  -- e.g. '09:30' (printed beside ঘটিকা)
--   Vehicle      INT           NULL  -- enum: 1 = সরকারী যানবাহন,
--                                              2 = বেসরকারী যানবাহন
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'ReleaseTime' AND Object_ID = Object_ID(N'dbo.MovementInfo')
)
BEGIN
    ALTER TABLE dbo.MovementInfo
        ADD ReleaseTime NVARCHAR(20) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'Vehicle' AND Object_ID = Object_ID(N'dbo.MovementInfo')
)
BEGIN
    ALTER TABLE dbo.MovementInfo
        ADD Vehicle INT NULL;
END
GO

PRINT '✓ MovementInfo CC fields (ReleaseTime, Vehicle) ready';
GO
