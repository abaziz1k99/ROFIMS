-- ============================================================================
-- Normalize MovementInfo.EmployeeIds (JSON array) -> MovementEmployee junction.
--
-- One row per (movement x employee). Replaces the non-sargable JSON array for
-- query/explode paths (vw_DynamicReportMovement, vw_DynamicReportJoiningLeave,
-- "movements for employee" lookup, membership side-effects).
--
-- Idempotent: safe to re-run. Creates the table + indexes if missing, then
-- backfills any (movement, employee) pairs not already present. The JSON
-- EmployeeIds column is intentionally LEFT IN PLACE (dual-write during the
-- transition); it is dropped in a later migration once all reads are switched.
--
-- Return-state (IsReturned / ReturnDate) stays movement-level on MovementInfo
-- and is NOT duplicated here.
-- ============================================================================

IF OBJECT_ID(N'dbo.MovementEmployee', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovementEmployee
    (
        MovementId INT NOT NULL,
        EmployeeId INT NOT NULL,
        CONSTRAINT PK_MovementEmployee PRIMARY KEY CLUSTERED (MovementId, EmployeeId),
        CONSTRAINT FK_MovementEmployee_Movement FOREIGN KEY (MovementId)
            REFERENCES dbo.MovementInfo (MovementId) ON DELETE CASCADE,
        CONSTRAINT FK_MovementEmployee_Employee FOREIGN KEY (EmployeeId)
            REFERENCES dbo.EmployeeInfo (EmployeeID)
    );
END
GO

-- The application now treats MovementInfo.EmployeeIds as [NotMapped], so EF's
-- generated INSERT omits the column. The legacy column is NOT NULL, which would
-- make every movement insert fail (cannot insert NULL). Relax it to NULL so the
-- column can linger as a dual-write safety net (holding pre-migration JSON) while
-- new rows simply leave it NULL. Dropped later by Drop_MovementInfo_EmployeeIds.sql.
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.MovementInfo')
             AND name = N'EmployeeIds'
             AND is_nullable = 0)
BEGIN
    ALTER TABLE dbo.MovementInfo ALTER COLUMN EmployeeIds NVARCHAR(MAX) NULL;
END
GO

-- Reverse-lookup index: "which movements is this employee in?"
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_MovementEmployee_EmployeeId'
                 AND object_id = OBJECT_ID(N'dbo.MovementEmployee'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_MovementEmployee_EmployeeId
        ON dbo.MovementEmployee (EmployeeId) INCLUDE (MovementId);
END
GO

-- Backfill from the existing JSON arrays. WITH (... INT '$') types each array
-- element as INT; non-convertible / null elements are dropped. NOT EXISTS keeps
-- the script idempotent.
INSERT INTO dbo.MovementEmployee (MovementId, EmployeeId)
SELECT m.MovementId, je.EmployeeId
FROM dbo.MovementInfo m
CROSS APPLY OPENJSON(m.EmployeeIds) WITH (EmployeeId INT N'$') je
WHERE je.EmployeeId IS NOT NULL
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = je.EmployeeId)
  AND NOT EXISTS (SELECT 1 FROM dbo.MovementEmployee me
                  WHERE me.MovementId = m.MovementId AND me.EmployeeId = je.EmployeeId);
GO
