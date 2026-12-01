-- ============================================================================
-- Phase 4 (FINAL, DESTRUCTIVE) — drop the legacy MovementInfo.EmployeeIds JSON
-- column once membership has fully moved to the MovementEmployee junction.
--
-- DO NOT RUN until ALL of the following hold:
--   1. Create_MovementEmployee.sql has run (table created + backfilled).
--   2. The app build that makes EmployeeIds [NotMapped] + hydrates reads from
--      the junction is deployed in production.
--   3. The verification query below returns ZERO rows (junction matches JSON).
--   4. The new behavior has been observed healthy for a release cycle.
--
-- The application no longer reads or writes this column (EF ignores it via
-- [NotMapped]); it remains only as a dual-write safety net. This script removes
-- that net and is NOT idempotent-safe to reverse — take a backup first.
--
-- ----------------------------------------------------------------------------
-- VERIFICATION (run first; expect 0 rows). Reports any movement whose JSON
-- membership set differs from its junction membership set.
-- ----------------------------------------------------------------------------
-- ;WITH json_pairs AS (
--     SELECT m.MovementId, je.EmployeeId
--     FROM dbo.MovementInfo m
--     CROSS APPLY OPENJSON(m.EmployeeIds) WITH (EmployeeId INT N'$') je
--     WHERE je.EmployeeId IS NOT NULL
-- )
-- SELECT m.MovementId,
--        (SELECT COUNT(*) FROM json_pairs jp WHERE jp.MovementId = m.MovementId) AS JsonCount,
--        (SELECT COUNT(*) FROM dbo.MovementEmployee me WHERE me.MovementId = m.MovementId) AS TableCount
-- FROM dbo.MovementInfo m
-- WHERE EXISTS (SELECT EmployeeId FROM json_pairs jp WHERE jp.MovementId = m.MovementId
--               EXCEPT SELECT EmployeeId FROM dbo.MovementEmployee me WHERE me.MovementId = m.MovementId)
--    OR EXISTS (SELECT EmployeeId FROM dbo.MovementEmployee me WHERE me.MovementId = m.MovementId
--               EXCEPT SELECT EmployeeId FROM json_pairs jp WHERE jp.MovementId = m.MovementId);
-- ----------------------------------------------------------------------------

IF COL_LENGTH(N'dbo.MovementInfo', N'EmployeeIds') IS NOT NULL
BEGIN
    ALTER TABLE dbo.MovementInfo DROP COLUMN EmployeeIds;
END
GO
