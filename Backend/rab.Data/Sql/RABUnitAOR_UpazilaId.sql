-- Add UpazilaId column to RABUnitAOR for upazila-based Area of Responsibility
-- Run this script against the database before using the new feature

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.RABUnitAOR') AND name = 'UpazilaId'
)
BEGIN
    ALTER TABLE dbo.RABUnitAOR
    ADD UpazilaId INT NULL;
END
GO

-- Create unique index to enforce: one upazila only assign into one RAB unit
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_RABUnitAOR_UpazilaId_Unique' AND object_id = OBJECT_ID('dbo.RABUnitAOR')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_RABUnitAOR_UpazilaId_Unique
    ON dbo.RABUnitAOR (UpazilaId)
    WHERE UpazilaId IS NOT NULL;
END
GO
