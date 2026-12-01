/* =============================================================================
   Fix-OrgTree-Levels.sql
   -----------------------------------------------------------------------------
   Recomputes CommonCode.Level and CommonCode.CodeType for the RAB organizational
   hierarchy from each node's ACTUAL depth in the tree (walked via ParentCodeId),
   correcting rows that were saved at the wrong level (e.g. a Wing created under
   another Wing instead of a Branch).

   Depth -> CodeType / Level mapping:
       0 = RabUnit
       1 = RabWing
       2 = RabBranch
       3 = RabSubBranch
       4 = RabSection
       5 = RabSubSection

   Roots = nodes whose CodeType is RabUnit (any casing) and that have no parent
   (ParentCodeId IS NULL or 0). The recursion then follows ParentCodeId down the
   whole subtree, regardless of each child's currently-stored (possibly wrong)
   CodeType, so the entire RAB org tree is corrected.

   SAFETY: Runs inside a transaction. STEP 1 previews every row that WOULD change
   (review it first). STEP 2 applies the fix. The COMMIT is left commented out —
   review the preview/rowcount, then uncomment COMMIT (or ROLLBACK to abort).
   ============================================================================= */

SET NOCOUNT ON;

BEGIN TRANSACTION;

;WITH Hierarchy AS (
    -- Anchor: RAB Unit roots
    SELECT c.CodeId, c.ParentCodeId, CAST(0 AS INT) AS Depth
    FROM dbo.CommonCode c
    WHERE (c.ParentCodeId IS NULL OR c.ParentCodeId = 0)
      AND UPPER(LTRIM(RTRIM(c.CodeType))) = 'RABUNIT'

    UNION ALL

    -- Recurse: every child by ParentCodeId, one level deeper
    SELECT c.CodeId, c.ParentCodeId, h.Depth + 1
    FROM dbo.CommonCode c
    INNER JOIN Hierarchy h ON c.ParentCodeId = h.CodeId
),
Corrected AS (
    SELECT
        h.CodeId,
        h.Depth,
        CAST(CASE
            WHEN h.Depth > 5 THEN 5      -- clamp anything deeper than Sub-Section
            ELSE h.Depth
        END AS INT) AS FixedDepth
    FROM Hierarchy h
),
Target AS (
    SELECT
        co.CodeId,
        co.FixedDepth,
        CASE co.FixedDepth
            WHEN 0 THEN 'RabUnit'
            WHEN 1 THEN 'RabWing'
            WHEN 2 THEN 'RabBranch'
            WHEN 3 THEN 'RabSubBranch'
            WHEN 4 THEN 'RabSection'
            WHEN 5 THEN 'RabSubSection'
        END AS FixedCodeType
    FROM Corrected co
)
-- ---------- STEP 1: PREVIEW (rows that will change) ----------
SELECT
    c.CodeId,
    c.CodeValueEN,
    c.ParentCodeId,
    c.CodeType   AS OldCodeType,
    t.FixedCodeType AS NewCodeType,
    c.[Level]    AS OldLevel,
    t.FixedDepth AS NewLevel
INTO #Preview
FROM dbo.CommonCode c
INNER JOIN Target t ON t.CodeId = c.CodeId
WHERE ISNULL(CAST(c.[Level] AS INT), -1) <> t.FixedDepth
   OR ISNULL(c.CodeType, '') <> t.FixedCodeType;

SELECT * FROM #Preview ORDER BY NewLevel, ParentCodeId, CodeId;

DECLARE @PreviewCount INT = (SELECT COUNT(*) FROM #Preview);
PRINT CONCAT('Rows to be corrected: ', @PreviewCount);

-- ---------- STEP 2: APPLY ----------
UPDATE c
SET
    c.[Level]        = p.NewLevel,
    c.CodeType       = p.NewCodeType,
    c.LastUpdatedBy  = 'DataFix-OrgTreeLevels',
    c.Lastupdate     = SYSDATETIMEOFFSET()
FROM dbo.CommonCode c
INNER JOIN #Preview p ON p.CodeId = c.CodeId;

PRINT CONCAT('Rows updated: ', @@ROWCOUNT);

DROP TABLE #Preview;

-- Review the preview output and rowcount above, then choose ONE:
-- COMMIT TRANSACTION;
-- ROLLBACK TRANSACTION;
