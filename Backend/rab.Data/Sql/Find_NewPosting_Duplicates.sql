/* ============================================================================
   Find DUPLICATE New Posting Person rows — the same member entered twice.

   WHY THIS MATTERS
     The API now rejects a joinee save when that member already has a record
     ("This member already has a New Posting Person record. A member cannot have
     two."). That guard is correct for new entries, but if the table ALREADY
     contains duplicates from before the guard existed, then EDITING either of
     those rows will be refused too — the guard sees the sibling row and blocks.
     So any duplicates found here should be cleaned up before users hit them.

   HOW TWO ROWS ARE JUDGED "THE SAME MEMBER"  (identical to the save handler)
     Each row is resolved to a member key:
       E:<EmployeeID>  when the row links to EmployeeInfo — either directly via
                       j.EmployeeId, or by matching ServiceId + PrefixId +
                       MotherOrgId against EmployeeInfo.
       T:<ServiceId|PrefixId|MotherOrgId>  when it resolves to nobody.
     Resolving FIRST is what catches the mixed case: one row linked by
     EmployeeId and its twin typed by hand still collapse to the same key.

   READ-ONLY. Nothing here modifies data.

   HOW TO RUN
     sqlcmd -S <server> -d <database> -E -I -i Find_NewPosting_Duplicates.sql
     or open in SSMS and Execute.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* Shared resolution: one row per joinee detail, tagged with its member key. */
IF OBJECT_ID('tempdb..#Keyed') IS NOT NULL DROP TABLE #Keyed;

SELECT
    j.[Id]                              AS JoineeId,
    j.[PermanentPostingMORecordId]      AS PostingRecordId,
    j.[ServiceId],
    j.[PrefixId],
    j.[MotherOrgId],
    j.[NameBangla],
    j.[EmployeeId]                      AS LinkedEmployeeId,
    j.[IsAddedInNewJoineeDataEntry]     AS EntryFlag,
    j.[CreatedDate],
    m.[EmployeeID]                      AS ResolvedEmployeeId,
    m.[FullNameEN]                      AS ResolvedEmployeeName,
    m.[PostingStatus]                   AS ResolvedPostingStatus,
    CASE
        WHEN m.[EmployeeID] IS NOT NULL THEN CONCAT(N'E:', m.[EmployeeID])
        ELSE CONCAT(N'T:', ISNULL(j.[ServiceId], N''), N'|',
                    ISNULL(CAST(j.[PrefixId]    AS NVARCHAR(20)), N''), N'|',
                    ISNULL(CAST(j.[MotherOrgId] AS NVARCHAR(20)), N''))
    END                                 AS MemberKey
INTO #Keyed
FROM [dbo].[PermanentPostingJoineeDetail] j
OUTER APPLY (
    SELECT TOP 1 e.[EmployeeID], e.[FullNameEN], e.[PostingStatus]
    FROM [dbo].[EmployeeInfo] e
    WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
       OR (j.[EmployeeId] IS NULL
           AND j.[ServiceId] IS NOT NULL
           AND e.[ServiceId] = j.[ServiceId]
           AND e.[Prefix]    = j.[PrefixId]
           AND e.[OrgId]     = j.[MotherOrgId])
    ORDER BY e.[EmployeeID]
) m;
GO

/* ----------------------------------------------------------------------------
   SECTION 1 — Summary. Any non-zero here means users will hit the save guard.
   ---------------------------------------------------------------------------- */
PRINT '=== 1. Summary ===';

SELECT 'Total New Posting Person rows'                     AS metric, COUNT(*) AS n FROM #Keyed
UNION ALL SELECT 'Distinct members',                       COUNT(DISTINCT MemberKey) FROM #Keyed
UNION ALL SELECT 'Members appearing MORE THAN ONCE',       COUNT(*) FROM (SELECT MemberKey FROM #Keyed GROUP BY MemberKey HAVING COUNT(*) > 1) d
UNION ALL SELECT 'Surplus rows (rows that would be removed)',
                 ISNULL(SUM(c - 1), 0) FROM (SELECT COUNT(*) AS c FROM #Keyed GROUP BY MemberKey HAVING COUNT(*) > 1) d2
UNION ALL SELECT 'Duplicate rows sitting in the PENDING list',
                 COUNT(*) FROM #Keyed k
                 WHERE k.EntryFlag = 0
                   AND k.MemberKey IN (SELECT MemberKey FROM #Keyed GROUP BY MemberKey HAVING COUNT(*) > 1);
GO

/* ----------------------------------------------------------------------------
   SECTION 2 — Every duplicated member, all their rows side by side.
   KeepSuggestion marks the row to keep: prefer an already-Completed row, then
   the one explicitly linked to EmployeeInfo, then the oldest. Advisory only.
   ---------------------------------------------------------------------------- */
PRINT '';
PRINT '=== 2. Duplicate rows in full (grouped by member) ===';

SELECT
    k.MemberKey,
    k.JoineeId,
    k.PostingRecordId,
    k.ServiceId,
    k.NameBangla,
    k.LinkedEmployeeId,
    k.ResolvedEmployeeId,
    k.ResolvedEmployeeName,
    k.ResolvedPostingStatus,
    CASE WHEN k.EntryFlag = 1 THEN 'Entry Completed' ELSE 'Entry Pending' END AS EntryStatus,
    k.CreatedDate,
    CASE WHEN ROW_NUMBER() OVER (
             PARTITION BY k.MemberKey
             ORDER BY k.EntryFlag DESC,                                  -- Completed first
                      CASE WHEN k.LinkedEmployeeId IS NOT NULL THEN 0 ELSE 1 END,  -- linked first
                      k.CreatedDate, k.JoineeId                          -- then oldest
         ) = 1 THEN '<= KEEP (suggested)' ELSE 'duplicate' END AS KeepSuggestion
FROM #Keyed k
WHERE k.MemberKey IN (SELECT MemberKey FROM #Keyed GROUP BY MemberKey HAVING COUNT(*) > 1)
ORDER BY k.MemberKey, KeepSuggestion, k.JoineeId;
GO

/* ----------------------------------------------------------------------------
   SECTION 3 — The surplus rows only, i.e. candidates for deletion.
   REVIEW EVERY ROW. Deleting posting data is not reversible from here.
   ---------------------------------------------------------------------------- */
PRINT '';
PRINT '=== 3. Surplus rows only (delete candidates) ===';

WITH Ranked AS (
    SELECT k.*,
           ROW_NUMBER() OVER (
               PARTITION BY k.MemberKey
               ORDER BY k.EntryFlag DESC,
                        CASE WHEN k.LinkedEmployeeId IS NOT NULL THEN 0 ELSE 1 END,
                        k.CreatedDate, k.JoineeId
           ) AS rn
    FROM #Keyed k
)
SELECT MemberKey, JoineeId, PostingRecordId, ServiceId, NameBangla,
       ResolvedEmployeeId, ResolvedEmployeeName,
       CASE WHEN EntryFlag = 1 THEN 'Entry Completed' ELSE 'Entry Pending' END AS EntryStatus
FROM Ranked
WHERE rn > 1
ORDER BY MemberKey, JoineeId;
GO

/* ============================================================================
   NO DELETE STATEMENT IS PROVIDED ON PURPOSE.

   A duplicate is not always junk — the two rows may belong to two different
   posting records (check PostingRecordId), or one may carry a joining order and
   files the other lacks. Removing the wrong one loses real data, and unlike the
   entry-status fix there is no safe automatic rule.

   Review section 2, decide per member, then delete through the application
   (New Posting Person List -> delete) so the app writes its own audit log.
   ============================================================================ */

IF OBJECT_ID('tempdb..#Keyed') IS NOT NULL DROP TABLE #Keyed;
GO
