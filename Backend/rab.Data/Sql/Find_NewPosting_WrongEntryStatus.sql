/* ============================================================================
   Find New Posting Person rows whose Entry Status is WRONG.

   "Already entered" means the joinee also exists in dbo.EmployeeInfo and has NOT
   left (PostingStatus <> 'ExMember'). Such a person needs no new-joinee data
   entry, so PermanentPostingJoineeDetail.IsAddedInNewJoineeDataEntry must be 1
   ("Entry Completed"). Anything else is a wrong entry.

   HOW A JOINEE IS MATCHED TO EmployeeInfo  (same cascade the save handler uses)
     1. j.EmployeeId            — set when the user picked the member via Search.
     2. ServiceId + PrefixId + MotherOrgId — when the Service ID was typed by hand
        and never linked. The TRIPLE is required: ServiceId alone is NOT unique
        across mother orgs (NO-4567 Army vs O-4567 Navy share "4567").

   An ex-member match does NOT count as entered — they have left, so the incoming
   joinee still needs entering.

   HOW TO RUN
     sqlcmd -S <server> -d <database> -E -I -i Find_NewPosting_WrongEntryStatus.sql
     or just open in SSMS and Execute.

   READ-ONLY by default. Section 3 is a commented-out fix — read section 1 first.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* ----------------------------------------------------------------------------
   SECTION 1 — Every joinee row with its verdict.
   ---------------------------------------------------------------------------- */
PRINT '=== 1. All New Posting Person rows, with verdict ===';

SELECT
    j.[Id]                              AS JoineeId,
    j.[ServiceId],
    j.[NameBangla],
    j.[EmployeeId]                      AS LinkedEmployeeId,
    j.[IsAddedInNewJoineeDataEntry]     AS EntryFlag,
    CASE WHEN j.[IsAddedInNewJoineeDataEntry] = 1 THEN 'Entry Completed'
         ELSE 'Entry Pending' END       AS EntryStatusShown,
    m.[EmployeeID]                      AS FoundInEmployeeInfo,
    m.[PostingStatus]                   AS FoundPostingStatus,
    CASE
        WHEN m.[EmployeeID] IS NOT NULL AND m.[PostingStatus] <> N'ExMember'
             AND j.[IsAddedInNewJoineeDataEntry] = 0
            THEN '*** WRONG - already in EmployeeInfo, should be Entry Completed'
        WHEN m.[EmployeeID] IS NULL AND j.[IsAddedInNewJoineeDataEntry] = 1
            THEN '*** WRONG (inverse) - marked Completed but not in EmployeeInfo'
        WHEN m.[EmployeeID] IS NOT NULL AND m.[PostingStatus] <> N'ExMember'
            THEN 'OK - entered, flagged Completed'
        WHEN m.[PostingStatus] = N'ExMember'
            THEN 'OK - match is an ex-member, so still Pending'
        ELSE 'OK - not yet in EmployeeInfo, still Pending'
    END                                 AS Verdict
FROM [dbo].[PermanentPostingJoineeDetail] j
OUTER APPLY (
    SELECT TOP 1 e.[EmployeeID], e.[PostingStatus]
    FROM [dbo].[EmployeeInfo] e
    WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
       OR (j.[EmployeeId] IS NULL
           AND j.[ServiceId]   IS NOT NULL
           AND e.[ServiceId]   = j.[ServiceId]
           AND e.[Prefix]      = j.[PrefixId]
           AND e.[OrgId]       = j.[MotherOrgId])
    ORDER BY e.[EmployeeID]
) m
ORDER BY
    CASE WHEN m.[EmployeeID] IS NOT NULL AND m.[PostingStatus] <> N'ExMember'
              AND j.[IsAddedInNewJoineeDataEntry] = 0 THEN 0
         WHEN m.[EmployeeID] IS NULL AND j.[IsAddedInNewJoineeDataEntry] = 1 THEN 1
         ELSE 2 END,                    -- wrong rows first
    j.[Id];
GO

/* ----------------------------------------------------------------------------
   SECTION 1B — ONLY the wrong rows: already in EmployeeInfo (not an ex-member)
   but still sitting at "Entry Pending". These are the rows section 3 would fix.

   MatchedBy tells you HOW each row was matched, and that matters before you fix
   119 of them in one go:
     "EmployeeId link" — the user picked the member via Search. Certain.
     "typed ServiceId+Prefix+MotherOrg" — nobody linked it; matched on the triple.
                                          Worth eyeballing a few of these.
   ---------------------------------------------------------------------------- */
PRINT '';
PRINT '=== 1B. WRONG rows only (in EmployeeInfo, not ex-member, still Pending) ===';

SELECT
    j.[Id]                          AS JoineeId,
    j.[PermanentPostingMORecordId]  AS PostingRecordId,
    j.[ServiceId]                   AS JoineeServiceId,
    j.[NameBangla]                  AS JoineeName,
    j.[PrefixId],
    j.[MotherOrgId],
    CASE WHEN j.[EmployeeId] IS NOT NULL
         THEN 'EmployeeId link'
         ELSE 'typed ServiceId+Prefix+MotherOrg' END AS MatchedBy,
    m.[EmployeeID]                  AS EmployeeInfoId,
    m.[RABID]                       AS EmployeeRabId,
    m.[ServiceId]                   AS EmployeeServiceId,
    m.[FullNameEN]                  AS EmployeeName,
    m.[PostingStatus]               AS EmployeePostingStatus
FROM [dbo].[PermanentPostingJoineeDetail] j
CROSS APPLY (
    SELECT TOP 1 e.[EmployeeID], e.[RABID], e.[ServiceId], e.[FullNameEN], e.[PostingStatus]
    FROM [dbo].[EmployeeInfo] e
    WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
       OR (j.[EmployeeId] IS NULL
           AND j.[ServiceId] IS NOT NULL
           AND e.[ServiceId] = j.[ServiceId]
           AND e.[Prefix]    = j.[PrefixId]
           AND e.[OrgId]     = j.[MotherOrgId])
    ORDER BY e.[EmployeeID]
) m
WHERE j.[IsAddedInNewJoineeDataEntry] = 0
  AND m.[PostingStatus] <> N'ExMember'
ORDER BY MatchedBy, j.[Id];
GO

/* How the wrong rows split by match method — check this before running the fix. */
SELECT
    CASE WHEN j.[EmployeeId] IS NOT NULL
         THEN 'EmployeeId link (certain)'
         ELSE 'typed ServiceId+Prefix+MotherOrg (review a sample)' END AS MatchedBy,
    COUNT(*) AS n
FROM [dbo].[PermanentPostingJoineeDetail] j
CROSS APPLY (
    SELECT TOP 1 e.[EmployeeID], e.[PostingStatus]
    FROM [dbo].[EmployeeInfo] e
    WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
       OR (j.[EmployeeId] IS NULL
           AND j.[ServiceId] IS NOT NULL
           AND e.[ServiceId] = j.[ServiceId]
           AND e.[Prefix]    = j.[PrefixId]
           AND e.[OrgId]     = j.[MotherOrgId])
    ORDER BY e.[EmployeeID]
) m
WHERE j.[IsAddedInNewJoineeDataEntry] = 0
  AND m.[PostingStatus] <> N'ExMember'
GROUP BY CASE WHEN j.[EmployeeId] IS NOT NULL
              THEN 'EmployeeId link (certain)'
              ELSE 'typed ServiceId+Prefix+MotherOrg (review a sample)' END;
GO

/* ----------------------------------------------------------------------------
   SECTION 2 — Summary count. All "WRONG" rows should be 0.
   ---------------------------------------------------------------------------- */
PRINT '';
PRINT '=== 2. Summary ===';

WITH Matched AS (
    SELECT j.[Id],
           j.[IsAddedInNewJoineeDataEntry] AS EntryFlag,
           m.[EmployeeID]                  AS FoundEmpId,
           m.[PostingStatus]               AS FoundStatus
    FROM [dbo].[PermanentPostingJoineeDetail] j
    OUTER APPLY (
        SELECT TOP 1 e.[EmployeeID], e.[PostingStatus]
        FROM [dbo].[EmployeeInfo] e
        WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
           OR (j.[EmployeeId] IS NULL
               AND j.[ServiceId] IS NOT NULL
               AND e.[ServiceId] = j.[ServiceId]
               AND e.[Prefix]    = j.[PrefixId]
               AND e.[OrgId]     = j.[MotherOrgId])
        ORDER BY e.[EmployeeID]
    ) m
)
SELECT 'WRONG - in EmployeeInfo (not ex-member) but still Entry Pending' AS issue, COUNT(*) AS n
FROM Matched WHERE FoundEmpId IS NOT NULL AND FoundStatus <> N'ExMember' AND EntryFlag = 0
UNION ALL SELECT 'WRONG (inverse) - Entry Completed but NOT in EmployeeInfo', COUNT(*)
FROM Matched WHERE FoundEmpId IS NULL AND EntryFlag = 1
UNION ALL SELECT 'OK - correctly Entry Completed', COUNT(*)
FROM Matched WHERE FoundEmpId IS NOT NULL AND FoundStatus <> N'ExMember' AND EntryFlag = 1
UNION ALL SELECT 'OK - correctly Entry Pending', COUNT(*)
FROM Matched WHERE EntryFlag = 0 AND (FoundEmpId IS NULL OR FoundStatus = N'ExMember');
GO

/* ----------------------------------------------------------------------------
   SECTION 3 — FIX (commented out on purpose).

   Promotes the rows section 1 flags as "*** WRONG — already in EmployeeInfo".
   Review section 1 output BEFORE running this — it writes to your data.

   Promote-only: it never sets the flag back to 0. Nothing here touches the
   inverse case (Completed but not in EmployeeInfo); that one usually means the
   employee record was deleted, so investigate it rather than auto-flipping.

   The API applies this same rule on every joinee save, so this backfill is only
   needed for rows written BEFORE that build was deployed.
   ---------------------------------------------------------------------------- */

-- BEGIN TRAN;   -- uncomment this and the ROLLBACK/COMMIT below to dry-run first
--
-- UPDATE j
-- SET    j.[IsAddedInNewJoineeDataEntry] = 1
-- FROM   [dbo].[PermanentPostingJoineeDetail] j
-- CROSS APPLY (
--     SELECT TOP 1 e.[EmployeeID], e.[PostingStatus]
--     FROM [dbo].[EmployeeInfo] e
--     WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
--        OR (j.[EmployeeId] IS NULL
--            AND j.[ServiceId] IS NOT NULL
--            AND e.[ServiceId] = j.[ServiceId]
--            AND e.[Prefix]    = j.[PrefixId]
--            AND e.[OrgId]     = j.[MotherOrgId])
--     ORDER BY e.[EmployeeID]
-- ) m
-- WHERE  j.[IsAddedInNewJoineeDataEntry] = 0
--   AND  m.[PostingStatus] <> N'ExMember';
--
-- PRINT CONCAT('Promoted ', @@ROWCOUNT, ' row(s) to Entry Completed.');
--
-- ROLLBACK TRAN;   -- swap for COMMIT TRAN once the count looks right
GO
