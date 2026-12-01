-- ============================================================================
-- ROFIMS — Drop the Temporary Movement feature tables.
-- ----------------------------------------------------------------------------
-- Removes the TemporaryMovementHistory (on-movement tracker) and
-- TemporaryMovementReturn (return-recording screen) tables along with their
-- code. Run after deploying the build that removes the related functionality.
--
-- WARNING: This DROPS data in the affected tables. Make a backup first.
-- ============================================================================

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'TemporaryMovementHistory')
BEGIN
    PRINT 'Dropping TemporaryMovementHistory …';
    DROP TABLE dbo.TemporaryMovementHistory;
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'TemporaryMovementReturn')
BEGIN
    PRINT 'Dropping TemporaryMovementReturn …';
    DROP TABLE dbo.TemporaryMovementReturn;
END

COMMIT;
GO

PRINT '✓ Temporary Movement tables dropped';
GO
