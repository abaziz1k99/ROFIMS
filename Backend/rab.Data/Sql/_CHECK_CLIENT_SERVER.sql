-- ============================================================================
-- PRE-FLIGHT CHECK — run this FIRST on the client server.
-- Read-only. Changes nothing. Tells you exactly which scripts you still need.
--
-- Run against the ROFIMS database, e.g.
--   sqlcmd -S <server> -d <db> -U <user> -P <pw> -C -i _CHECK_CLIENT_SERVER.sql
-- or just open in SSMS with the ROFIMS database selected and hit Execute.
-- ============================================================================
SET NOCOUNT ON;
PRINT '=== ROFIMS client-server schema check on DB: ' + DB_NAME() + ' ===';
PRINT '';

DECLARE @todo TABLE (Step INT, Script SYSNAME, Reason NVARCHAR(200));

-- ── Prerequisite: EmployeeInfo.ProfileImages column ──────────────────────
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'ProfileImages')
    INSERT @todo VALUES (1, 'EmployeeInfo_ProfileImages.sql',
                            'EmployeeInfo.ProfileImages column is MISSING');

-- ── Step 2: vw_DynamicSearchEmployee must expose ProfileImages ───────────
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'vw_DynamicSearchEmployee' AND COLUMN_NAME = 'ProfileImages')
    INSERT @todo VALUES (2, 'vw_DynamicSearchEmployee.sql',
                            'view missing ProfileImages -> dynamic-search fails');

-- ── Step 3: base view must expose Awards + RAB hierarchy columns ─────────
IF (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'vw_DynamicReportEmployeeBase'
      AND COLUMN_NAME IN ('Awards','AwardsBN','RABBranchId','RABSectionId',
                          'RABSubBranchId','RABSubSectionId',
                          'RABUnitHierarchy','RABUnitHierarchyBN')) < 8
    INSERT @todo VALUES (3, 'vw_DynamicReportEmployeeBase.sql',
                            'base view missing Awards / RAB hierarchy columns');

-- ── Step 4: dependent "SELECT b.*" views must be re-bound ────────────────
IF (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'vw_DynamicReportLongStay'
      AND COLUMN_NAME IN ('Awards','AwardsBN','RABBranchId','RABSectionId',
                          'RABSubBranchId','RABSubSectionId',
                          'RABUnitHierarchy','RABUnitHierarchyBN')) < 8
    INSERT @todo VALUES (4, 'Refresh_DynamicReportViews_AddAwardsHierarchy.sql',
                            'dependent b.* views stale -> long-stay report fails');

IF EXISTS (SELECT 1 FROM @todo)
BEGIN
    PRINT '>>> SCRIPTS YOU STILL NEED TO RUN (in this exact order):';
    SELECT Step, Script, Reason FROM @todo ORDER BY Step;
END
ELSE
    PRINT '>>> Nothing to do. This database is already up to date.';
GO
