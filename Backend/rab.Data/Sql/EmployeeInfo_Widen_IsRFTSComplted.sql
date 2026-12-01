-- =============================================================================
-- Widen EmployeeInfo.IsRFTSComplted from BIT to INT (RAB Orientation Training)
--
-- The column started life as a two-state flag (see EmployeeInfo_Add_IsRFTSComplted.sql)
-- but the field now carries three answers: No / Yes / Not Applicable. BIT cannot
-- hold 2, so the column has to widen.
--
-- BIT -> INT is an implicit widening in SQL Server: existing 1 stays 1, 0 stays 0,
-- NULL stays NULL. No backfill, no UPDATE, no reinterpretation of existing rows.
--
--     NULL = never set (legacy rows; behaves as No)
--     0    = No
--     1    = Yes
--     2    = Not Applicable
--
-- Matches the RftsStatus enum in rab.Model/Models/RftsStatus.cs.
-- Idempotent: safe to re-run.
-- =============================================================================

SET XACT_ABORT ON;

-- An index or a default constraint on the column blocks ALTER COLUMN. Neither
-- should exist (the column was added by a bare ALTER TABLE ADD), but report it
-- rather than failing with a bare engine error.
IF EXISTS (
    SELECT 1
      FROM sys.index_columns ic
      JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
     WHERE ic.object_id = OBJECT_ID('dbo.EmployeeInfo') AND c.name = 'IsRFTSComplted'
)
BEGIN
    RAISERROR('IsRFTSComplted is part of an index. Drop the index, re-run this script, then recreate it.', 16, 1);
    RETURN;
END

IF EXISTS (
    SELECT 1
      FROM sys.default_constraints dc
      JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
     WHERE dc.parent_object_id = OBJECT_ID('dbo.EmployeeInfo') AND c.name = 'IsRFTSComplted'
)
BEGIN
    RAISERROR('IsRFTSComplted has a DEFAULT constraint. Drop it, re-run this script, then recreate it.', 16, 1);
    RETURN;
END

IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
     WHERE TABLE_NAME = 'EmployeeInfo'
       AND COLUMN_NAME = 'IsRFTSComplted'
       AND DATA_TYPE = 'bit'
)
BEGIN
    ALTER TABLE dbo.EmployeeInfo ALTER COLUMN IsRFTSComplted INT NULL;
    PRINT 'IsRFTSComplted widened from BIT to INT NULL';
END
ELSE
BEGIN
    PRINT 'IsRFTSComplted is not BIT — nothing to do';
END
