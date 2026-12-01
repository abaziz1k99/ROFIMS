-- Prevents duplicate members when two operators enter the same person at the same time.
--
-- The UI (serving-member-entry / emp-basic-info) checks RAB ID and
-- (Mother Organization + Prefix + Service ID) while the operator types, but that check is
-- only a snapshot: if operator A and operator B both check before either one saves, both
-- checks come back clean and both inserts succeed. Only the database can settle that race,
-- so these unique filtered indexes are the real guard -- the application-level checks stay
-- as the friendly message.
--
-- Filtered so that blank / unassigned values are still allowed to repeat:
--   * RAB ID is NULL or '' until it is allocated (see AllocateRabIdHandler).
--   * Service ID is only unique WITHIN a Mother Organization + Prefix, and rows missing any
--     part of that triple are not constrained.
--
-- Safe to re-run. Aborts (without changing anything) if the table already holds duplicates.

SET NOCOUNT ON;
GO

-- ─────────────────────────────────────────────────────────────────────────────
-- 1. Pre-flight: report any existing duplicates. The CREATE INDEX below would
--    fail anyway; this makes the failure readable so the data can be cleaned first.
-- ─────────────────────────────────────────────────────────────────────────────
IF OBJECT_ID('tempdb..#DupRabId') IS NOT NULL DROP TABLE #DupRabId;
SELECT LTRIM(RTRIM([RABID])) AS RABID, COUNT(*) AS RowCnt
INTO   #DupRabId
FROM   [dbo].[EmployeeInfo]
WHERE  [RABID] IS NOT NULL AND LTRIM(RTRIM([RABID])) <> ''
GROUP  BY LTRIM(RTRIM([RABID]))
HAVING COUNT(*) > 1;

IF OBJECT_ID('tempdb..#DupService') IS NOT NULL DROP TABLE #DupService;
SELECT [OrgId], [Prefix], [ServiceId], COUNT(*) AS RowCnt
INTO   #DupService
FROM   [dbo].[EmployeeInfo]
WHERE  [OrgId] IS NOT NULL
  AND  [Prefix] IS NOT NULL
  AND  [ServiceId] IS NOT NULL AND LTRIM(RTRIM([ServiceId])) <> ''
GROUP  BY [OrgId], [Prefix], [ServiceId]
HAVING COUNT(*) > 1;

IF EXISTS (SELECT 1 FROM #DupRabId)
BEGIN
    PRINT '*** Duplicate RAB IDs found - resolve these rows before creating the index: ***';
    SELECT e.[EmployeeID], e.[RABID], e.[ServiceId], e.[OrgId], e.[Prefix], e.[FullNameEN], e.[PostingStatus]
    FROM   [dbo].[EmployeeInfo] e
    JOIN   #DupRabId d ON LTRIM(RTRIM(e.[RABID])) = d.[RABID]
    ORDER  BY e.[RABID], e.[EmployeeID];
END

IF EXISTS (SELECT 1 FROM #DupService)
BEGIN
    PRINT '*** Duplicate Mother Org + Prefix + Service ID found - resolve these rows before creating the index: ***';
    SELECT e.[EmployeeID], e.[RABID], e.[ServiceId], e.[OrgId], e.[Prefix], e.[FullNameEN], e.[PostingStatus]
    FROM   [dbo].[EmployeeInfo] e
    JOIN   #DupService d
      ON   e.[OrgId] = d.[OrgId] AND e.[Prefix] = d.[Prefix] AND e.[ServiceId] = d.[ServiceId]
    ORDER  BY e.[OrgId], e.[Prefix], e.[ServiceId], e.[EmployeeID];
END

IF EXISTS (SELECT 1 FROM #DupRabId) OR EXISTS (SELECT 1 FROM #DupService)
BEGIN
    DROP TABLE #DupRabId;
    DROP TABLE #DupService;
    RAISERROR ('EmployeeInfo still contains duplicate rows - no index was created. Clean up the rows listed above and re-run this script.', 16, 1);
    SET NOEXEC ON;
END

DROP TABLE #DupRabId;
DROP TABLE #DupService;
GO

-- ─────────────────────────────────────────────────────────────────────────────
-- 2. One member per RAB ID (blank / unallocated RAB IDs are exempt).
-- ─────────────────────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_EmployeeInfo_RABID'
      AND object_id = OBJECT_ID('dbo.EmployeeInfo')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_EmployeeInfo_RABID]
    ON [dbo].[EmployeeInfo] ([RABID])
    WHERE [RABID] IS NOT NULL AND [RABID] <> '';

    PRINT 'Created UX_EmployeeInfo_RABID.';
END
ELSE
    PRINT 'UX_EmployeeInfo_RABID already exists - skipped.';
GO

-- ─────────────────────────────────────────────────────────────────────────────
-- 3. One member per Mother Organization + Prefix + Service ID.
--    Same triple the UI checks in checkDuplicateCombo().
-- ─────────────────────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_EmployeeInfo_Org_Prefix_ServiceId'
      AND object_id = OBJECT_ID('dbo.EmployeeInfo')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_EmployeeInfo_Org_Prefix_ServiceId]
    ON [dbo].[EmployeeInfo] ([OrgId], [Prefix], [ServiceId])
    WHERE [OrgId] IS NOT NULL
      AND [Prefix] IS NOT NULL
      AND [ServiceId] IS NOT NULL AND [ServiceId] <> '';

    PRINT 'Created UX_EmployeeInfo_Org_Prefix_ServiceId.';
END
ELSE
    PRINT 'UX_EmployeeInfo_Org_Prefix_ServiceId already exists - skipped.';
GO

SET NOEXEC OFF;
GO
