-- ============================================================================
-- Add DateTo to PresentStatusInfo:
--   DateTo DATE NULL  -- end date of an absence ("Date To"). Dated remains the
--                        start date ("Date From"). Used only for Absent.
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'DateTo' AND Object_ID = Object_ID(N'dbo.PresentStatusInfo')
)
BEGIN
    ALTER TABLE dbo.PresentStatusInfo
        ADD DateTo DATE NULL;
END
GO

PRINT 'PresentStatusInfo.DateTo column ready';
GO