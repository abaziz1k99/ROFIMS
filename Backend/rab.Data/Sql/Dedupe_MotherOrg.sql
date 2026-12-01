-- ============================================================================
-- De-duplicate dbo.MotherOrg after seeding.
--
-- SCENARIO: a user had already entered some units by hand, then the seed
-- scripts (Seed_MotherOrg_*.sql) inserted their own copy -> duplicates.
--
-- The seed scripts are idempotent on (OrgNameEN, ParentOrg), so an EXACT
-- re-run never duplicates. Duplicates only appear when the same unit exists
-- under a slightly different name/parent. This script collapses each group of
-- duplicates down to ONE surviving row and re-points every foreign-key
-- reference (postings, movement, vacancy, rab-id serials, the ParentOrg
-- self-link, ...) to the survivor BEFORE deleting the extras — so no
-- employee/posting row is orphaned.
--
-- WHICH ROW SURVIVES:  the one with the SMALLEST OrgId in each group, i.e.
-- the row inserted EARLIEST. That keeps the user's original manual entry and
-- deletes the later seed-inserted copy. (Flip MIN->MAX in the CTE below to
-- keep the latest instead.)
--
-- DUPLICATE KEY:  TRIM(OrgNameEN) + ISNULL(ParentOrg,-1).
-- Adjust the key if your duplicates differ by spelling/casing (see notes).
--
-- SAFE TO INSPECT FIRST: run with @WhatIf = 1 to only print what it WOULD do.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @WhatIf bit = 0;        -- 1 = preview only (no changes); 0 = apply

BEGIN TRY
BEGIN TRAN;

-- 1) Map every duplicate row -> the survivor (smallest OrgId in its group).
IF OBJECT_ID('tempdb..#Map') IS NOT NULL DROP TABLE #Map;
;WITH grp AS (
    SELECT OrgId,
           KeepId = MIN(OrgId) OVER (
               PARTITION BY LTRIM(RTRIM(OrgNameEN)), ISNULL(ParentOrg,-1)
           )
    FROM dbo.MotherOrg
)
SELECT OrgId AS DupId, KeepId
INTO #Map
FROM grp
WHERE OrgId <> KeepId;          -- only the extras (survivor maps to itself, excluded)

DECLARE @DupCount int = (SELECT COUNT(*) FROM #Map);
PRINT 'Duplicate rows to be merged/removed: ' + CAST(@DupCount AS varchar(10));

IF @WhatIf = 1
BEGIN
    SELECT m.DupId, d.OrgNameEN AS DupName, d.ParentOrg AS DupParent,
           m.KeepId, k.OrgNameEN AS KeepName
    FROM #Map m
    JOIN dbo.MotherOrg d ON d.OrgId = m.DupId
    JOIN dbo.MotherOrg k ON k.OrgId = m.KeepId
    ORDER BY m.KeepId, m.DupId;
END

-- 2) Re-point EVERY foreign key that references dbo.MotherOrg(OrgId) to the
--    survivor, using FK metadata so no referencing column is missed.
DECLARE @sql nvarchar(max) = N'';
SELECT @sql = @sql + N'
UPDATE t SET t.' + QUOTENAME(fkc_col.name) + N' = m.KeepId
FROM ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name) + N' t
JOIN #Map m ON t.' + QUOTENAME(fkc_col.name) + N' = m.DupId;'
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
JOIN sys.tables t            ON t.object_id  = fk.parent_object_id
JOIN sys.columns fkc_col     ON fkc_col.object_id = fkc.parent_object_id
                            AND fkc_col.column_id = fkc.parent_column_id
JOIN sys.columns ref_col     ON ref_col.object_id = fkc.referenced_object_id
                            AND ref_col.column_id = fkc.referenced_column_id
WHERE fk.referenced_object_id = OBJECT_ID('dbo.MotherOrg')
  AND ref_col.name = 'OrgId';

-- Self-reference (ParentOrg) is usually NOT declared as a real FK, so handle it explicitly:
SET @sql = @sql + N'
UPDATE p SET p.ParentOrg = m.KeepId
FROM dbo.MotherOrg p JOIN #Map m ON p.ParentOrg = m.DupId;';

IF @WhatIf = 1
    PRINT @sql;             -- preview the generated UPDATEs
ELSE
    EXEC sp_executesql @sql;

-- 3) Delete the duplicate rows (now unreferenced).
IF @WhatIf = 0
    DELETE d FROM dbo.MotherOrg d JOIN #Map m ON d.OrgId = m.DupId;

IF @WhatIf = 1
BEGIN
    PRINT 'WhatIf mode: no changes applied. Set @WhatIf = 0 to run for real.';
    ROLLBACK TRAN;
END
ELSE
BEGIN
    COMMIT TRAN;
    PRINT 'Dedupe completed.';
END
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH;
