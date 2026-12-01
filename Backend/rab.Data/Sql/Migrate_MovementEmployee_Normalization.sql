-- ############################################################################
-- COMBINED DEPLOY SCRIPT — MovementInfo.EmployeeIds (JSON) normalization.
--
-- Run this whole file (in order) against the database AFTER deploying the app
-- build that treats MovementInfo.EmployeeIds as [NotMapped]. It is the matched
-- DB half of that build — without it, every movement save fails (the NOT NULL
-- legacy column is no longer populated by EF).
--
-- Steps, in order:
--   1. Create the MovementEmployee junction table (+ FK cascade).
--   2. Relax the legacy MovementInfo.EmployeeIds column to NULL.
--   3. Create the reverse-lookup index.
--   4. Backfill the junction from the existing JSON arrays.
--   5. Re-create vw_DynamicReportMovement   to read the junction.
--   6. Re-create vw_DynamicReportJoiningLeave to read the junction.
--
-- Steps 1-4 are idempotent (safe to re-run). Steps 5-6 are CREATE OR ALTER.
--
-- The destructive Phase-4 column DROP is at the very bottom, COMMENTED OUT and
-- gated — running this file does NOT drop the column. See that section before
-- enabling it.
-- ############################################################################


-- ============================================================================
-- STEP 1 — MovementEmployee junction table (one row per movement x employee).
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

-- ============================================================================
-- STEP 2 — Relax the legacy column to NULL.
-- The app now treats MovementInfo.EmployeeIds as [NotMapped], so EF's generated
-- INSERT omits the column. The legacy column is NOT NULL, which would make every
-- movement insert fail (cannot insert NULL). Relax it so the column can linger
-- as a dual-write safety net (holding pre-migration JSON) while new rows simply
-- leave it NULL. Dropped later by the gated section at the bottom.
-- ============================================================================
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.MovementInfo')
             AND name = N'EmployeeIds'
             AND is_nullable = 0)
BEGIN
    ALTER TABLE dbo.MovementInfo ALTER COLUMN EmployeeIds NVARCHAR(MAX) NULL;
END
GO

-- ============================================================================
-- STEP 3 — Reverse-lookup index: "which movements is this employee in?"
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_MovementEmployee_EmployeeId'
                 AND object_id = OBJECT_ID(N'dbo.MovementEmployee'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_MovementEmployee_EmployeeId
        ON dbo.MovementEmployee (EmployeeId) INCLUDE (MovementId);
END
GO

-- ============================================================================
-- STEP 4 — Backfill the junction from the existing JSON arrays.
-- WITH (... INT '$') types each array element as INT; non-convertible / null
-- elements are dropped. NOT EXISTS keeps the step idempotent.
-- ============================================================================
INSERT INTO dbo.MovementEmployee (MovementId, EmployeeId)
SELECT m.MovementId, je.EmployeeId
FROM dbo.MovementInfo m
CROSS APPLY OPENJSON(m.EmployeeIds) WITH (EmployeeId INT N'$') je
WHERE je.EmployeeId IS NOT NULL
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = je.EmployeeId)
  AND NOT EXISTS (SELECT 1 FROM dbo.MovementEmployee me
                  WHERE me.MovementId = m.MovementId AND me.EmployeeId = je.EmployeeId);
GO


-- ============================================================================
-- STEP 5 — vw_DynamicReportMovement (Members on Movement) reads the junction.
-- Per-member view: ONE ROW PER (movement x member). RowKey keeps a member with
-- several movements distinct. IsReturned default + DateOfRelease window filter
-- are applied in the repo (RunMovementAsync).
-- ============================================================================
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportMovement] AS
SELECT
    b.*,

    -- Stable composite key (EmployeeID alone is not unique across movements).
    CONCAT(m.[MovementId], N'-', b.[EmployeeID]) AS RowKey,
    m.[MovementId]                      AS MovementId,

    m.[MovementType]                    AS MovementTypeId,
    CASE m.[MovementType]
         WHEN 1 THEN N'Permanent'
         WHEN 2 THEN N'Temporary'
         END                            AS MovementType,
    CASE m.[MovementType]
         WHEN 1 THEN N'স্থায়ী'
         WHEN 2 THEN N'অস্থায়ী'
         END                            AS MovementTypeBN,

    m.[MoveOrderType]                   AS MoveOrderTypeId,
    CASE m.[MoveOrderType]
         WHEN 1 THEN N'CC'
         WHEN 2 THEN N'MO'
         WHEN 3 THEN N'Article 47 (Handover)'
         WHEN 4 THEN N'Article 47 (Takeover)'
         END                            AS MoveOrderType,
    CASE m.[MoveOrderType]
         WHEN 1 THEN N'সিসি'
         WHEN 2 THEN N'এমও'
         WHEN 3 THEN N'৪৭ ধারা (হস্তান্তর)'
         WHEN 4 THEN N'৪৭ ধারা (গ্রহণ)'
         END                            AS MoveOrderTypeBN,

    m.[MovementReasonId]                AS MovementReasonId,
    cc_rsn.[CodeValueEN]                AS MovementReason,
    cc_rsn.[CodeValueBN]                AS MovementReasonBN,

    -- Present/current unit — unit being left (movement CurrentUnitId), else serving unit.
    COALESCE(cc_cur.[CodeValueEN], b.[RABUnit])   AS CurrentUnit,
    COALESCE(cc_cur.[CodeValueBN], b.[RABUnitBN]) AS CurrentUnitBN,

    -- Destined unit — RAB unit being joined, else destined mother unit.
    m.[DestinedRABUnitId]               AS DestinedRABUnitId,
    COALESCE(cc_dest.[CodeValueEN], mo_dest.[OrgNameEN]) AS DestinedUnit,
    COALESCE(cc_dest.[CodeValueBN], mo_dest.[OrgNameBN]) AS DestinedUnitBN,

    m.[DateOfRelease]                   AS DateOfRelease,
    m.[DateOfReduce]                    AS DateOfReduce,
    m.[TakeoverDate]                    AS TakeoverDate,
    m.[HandoverDate]                    AS HandoverDate,

    m.[IsReturned]                      AS IsReturned,
    m.[ReturnDate]                      AS ReturnDate,

    m.[Remarks]                         AS MovementRemarks
FROM [dbo].[MovementInfo] m
-- Members come from the normalized junction table (one indexed row per
-- movement x member) instead of exploding the JSON EmployeeIds array. The
-- PK (MovementId, EmployeeId) lets the optimizer seek per movement, and the
-- EmployeeID join into the base view stays sargable.
INNER JOIN [dbo].[MovementEmployee] me
    ON me.[MovementId] = m.[MovementId]
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = me.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rsn
    ON cc_rsn.[CodeId]   = m.[MovementReasonId]
   AND cc_rsn.[CodeType] = N'MovementReason'
LEFT JOIN [dbo].[CommonCode] cc_cur
    ON cc_cur.[CodeId]   = m.[CurrentUnitId]
   AND cc_cur.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[CommonCode] cc_dest
    ON cc_dest.[CodeId]   = m.[DestinedRABUnitId]
   AND cc_dest.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[MotherOrg] mo_dest
    ON mo_dest.[OrgId]    = m.[DestinedMotherUnitId]
WHERE m.[Status] = 1;
GO


-- ============================================================================
-- STEP 6 — vw_DynamicReportJoiningLeave (Members on Joining Leave) reads the
-- junction. Per-member view for movements flagged IsJoiningLeave. "Joining Date"
-- on the report = JoiningLeaveTo.
-- ============================================================================
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportJoiningLeave] AS
SELECT
    b.*,

    -- Stable composite key (EmployeeID alone is not unique across movements).
    CONCAT(m.[MovementId], N'-', b.[EmployeeID]) AS RowKey,
    m.[MovementId]                      AS MovementId,

    -- Present Bn/Wg — unit being left (movement CurrentUnitId), else serving unit.
    COALESCE(cc_cur.[CodeValueEN], b.[RABUnit])   AS PresentBnWg,
    COALESCE(cc_cur.[CodeValueBN], b.[RABUnitBN]) AS PresentBnWgBN,

    -- Posted Bn/Wg — unit being joined.
    cc_dest.[CodeValueEN]               AS PostedBnWg,
    cc_dest.[CodeValueBN]               AS PostedBnWgBN,

    m.[JoiningLeaveFrom]                AS JoiningLeaveFrom,
    m.[JoiningLeaveTo]                  AS JoiningLeaveTo,
    -- Inclusive leave length in days (NULL when either bound is missing).
    CASE WHEN m.[JoiningLeaveFrom] IS NOT NULL AND m.[JoiningLeaveTo] IS NOT NULL
         THEN DATEDIFF(DAY, m.[JoiningLeaveFrom], m.[JoiningLeaveTo]) + 1
         END                            AS LeaveDurationDays,
    m.[Remarks]                         AS MovementRemarks
FROM [dbo].[MovementInfo] m
-- Members come from the normalized junction table (indexed) rather than the
-- JSON EmployeeIds array — keeps the join into the base view sargable.
INNER JOIN [dbo].[MovementEmployee] me
    ON me.[MovementId] = m.[MovementId]
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = me.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_cur
    ON cc_cur.[CodeId]   = m.[CurrentUnitId]
   AND cc_cur.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[CommonCode] cc_dest
    ON cc_dest.[CodeId]   = m.[DestinedRABUnitId]
   AND cc_dest.[CodeType] = N'RABUNIT'
WHERE m.[IsJoiningLeave] = 1
  AND m.[Status] = 1;
GO


-- ############################################################################
-- STEP 7 (FINAL, DESTRUCTIVE) — drop the legacy MovementInfo.EmployeeIds column.
--
-- *** COMMENTED OUT ON PURPOSE — running this file does NOT execute it. ***
--
-- DO NOT enable until ALL of the following hold:
--   1. Steps 1-6 above have run (table created, backfilled, views switched).
--   2. The [NotMapped] app build has been live in production for a release cycle.
--   3. The verification query below returns ZERO rows (junction matches JSON).
--
-- Take a backup first — this is not reversible.
--
-- --- VERIFICATION (run first; expect 0 rows) -------------------------------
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
--
-- --- DROP (uncomment to enable) ---------------------------------------------
-- IF COL_LENGTH(N'dbo.MovementInfo', N'EmployeeIds') IS NOT NULL
-- BEGIN
--     ALTER TABLE dbo.MovementInfo DROP COLUMN EmployeeIds;
-- END
-- GO
-- ############################################################################
