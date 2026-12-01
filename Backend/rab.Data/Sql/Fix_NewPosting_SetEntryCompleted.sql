/* ============================================================================
   FIX — mark New Posting Person rows as "Entry Completed" when the joinee is
   already in dbo.EmployeeInfo and has not left.

   THIS SCRIPT WRITES TO YOUR DATA. Run Find_NewPosting_WrongEntryStatus.sql
   first and review section 1B, especially the rows whose MatchedBy says
   "typed ServiceId+Prefix+MotherOrg" — those were matched by inference, not by
   an explicit link.

   WHAT IT DOES
     1. Snapshots the rows it is about to change into a backup table, so the
        change can be reverted exactly (see REVERT at the bottom).
     2. Writes an audit row into PermanentPostingJoineeDetailLog for each one —
        the API logs every joinee update, and a raw UPDATE would otherwise leave
        a silent gap in the trail.
     3. Sets IsAddedInNewJoineeDataEntry = 1.

   Promote-only: it never sets the flag back to 0, and it ignores the inverse
   problem (flagged Completed but not in EmployeeInfo) — that usually means an
   employee record was deleted and deserves investigation, not an auto-flip.

   HOW TO RUN
     Near the top of the transaction batch there is a single switch:

         DECLARE @Apply BIT = 0;    -- 0 = dry run, 1 = apply for real

     Run it once as-is (@Apply = 0) to see exactly what would change without
     saving anything. When the counts look right, set @Apply = 1 and run again.

     sqlcmd -S <server> -d <database> -E -I -i Fix_NewPosting_SetEntryCompleted.sql
     or open in SSMS and Execute.

   Safe to re-run: rows already at 1 are not selected, so a second run affects 0.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;   -- any error rolls the whole thing back
GO

/* Backup table — created once, appended to on every run so each fix is traceable. */
IF OBJECT_ID(N'[dbo].[PermanentPostingJoineeDetail_EntryStatusFixBackup]') IS NULL
BEGIN
    CREATE TABLE [dbo].[PermanentPostingJoineeDetail_EntryStatusFixBackup] (
        [BackupId]                    INT IDENTITY(1,1) PRIMARY KEY,
        [JoineeDetailId]              INT              NOT NULL,
        [OldIsAddedInNewJoineeDataEntry] BIT           NOT NULL,
        [MatchedEmployeeId]           INT              NULL,
        [MatchedBy]                   NVARCHAR(60)     NULL,
        [FixedOn]                     DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [FixedBy]                     NVARCHAR(128)    NOT NULL DEFAULT SUSER_SNAME()
    );
    PRINT 'Created backup table PermanentPostingJoineeDetail_EntryStatusFixBackup.';
END
ELSE
BEGIN
    PRINT 'Backup table already exists - this run will append to it.';
END
GO

/* ============================================================================
   >>>>>>  THE ONLY THING YOU NEED TO CHANGE  <<<<<<

       @Apply = 0  ->  DRY RUN. Shows what would change, saves nothing.
       @Apply = 1  ->  APPLIES the fix for real.

   Run once with 0, read the counts, then set it to 1 and run again.
   ============================================================================ */
DECLARE @Apply BIT = 0;

BEGIN TRAN;

/* ── The rows to fix, resolved once so every step below agrees ───────────── */
DECLARE @ToFix TABLE (
    JoineeDetailId    INT PRIMARY KEY,
    MatchedEmployeeId INT,
    MatchedBy         NVARCHAR(60)
);

INSERT INTO @ToFix (JoineeDetailId, MatchedEmployeeId, MatchedBy)
SELECT j.[Id],
       m.[EmployeeID],
       CASE WHEN j.[EmployeeId] IS NOT NULL
            THEN N'EmployeeId link'
            ELSE N'typed ServiceId+Prefix+MotherOrg' END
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
  AND m.[PostingStatus] <> N'ExMember';

PRINT '=== Rows selected for fix ===';
SELECT MatchedBy, COUNT(*) AS n FROM @ToFix GROUP BY MatchedBy;
SELECT COUNT(*) AS total_to_fix FROM @ToFix;

/* ── 1. Snapshot for revert ──────────────────────────────────────────────── */
INSERT INTO [dbo].[PermanentPostingJoineeDetail_EntryStatusFixBackup]
        ([JoineeDetailId], [OldIsAddedInNewJoineeDataEntry], [MatchedEmployeeId], [MatchedBy])
SELECT f.JoineeDetailId, j.[IsAddedInNewJoineeDataEntry], f.MatchedEmployeeId, f.MatchedBy
FROM @ToFix f
JOIN [dbo].[PermanentPostingJoineeDetail] j ON j.[Id] = f.JoineeDetailId;

PRINT CONCAT('Backed up ', @@ROWCOUNT, ' row(s).');

/* ── 2. Audit log — mirrors what the API writes on a joinee update ───────── */
INSERT INTO [dbo].[PermanentPostingJoineeDetailLog] (
    [OriginalDetailId], [Action], [PermanentPostingMORecordId], [IsAddedInNewJoineeDataEntry],
    [EmployeeId], [PrefixId], [MotherOrgId], [MotherOrgUnitId], [MemberType],
    [Rank], [Corps], [Trade], [ServiceId], [PreviousRabId], [NameBangla],
    [JoiningOrderNo], [JoiningOrderDate], [PossibleJoiningDate], [JoiningOrderFilesReferences],
    [OriginalCreatedBy], [OriginalCreatedDate], [OriginalLastUpdatedBy], [OriginalLastupdate],
    [ActionBy], [ActionDate]
)
SELECT
    j.[Id], N'Update', j.[PermanentPostingMORecordId], j.[IsAddedInNewJoineeDataEntry],
    j.[EmployeeId], j.[PrefixId], j.[MotherOrgId], j.[MotherOrgUnitId], j.[MemberType],
    j.[Rank], j.[Corps], j.[Trade], j.[ServiceId], j.[PreviousRabId], j.[NameBangla],
    j.[JoiningOrderNo], j.[JoiningOrderDate], j.[PossibleJoiningDate], j.[JoiningOrderFilesReferences],
    j.[CreatedBy], j.[CreatedDate], j.[LastUpdatedBy], j.[Lastupdate],
    SUSER_SNAME(), SYSDATETIMEOFFSET()
FROM @ToFix f
JOIN [dbo].[PermanentPostingJoineeDetail] j ON j.[Id] = f.JoineeDetailId;

PRINT CONCAT('Wrote ', @@ROWCOUNT, ' audit log row(s).');

/* ── 3. The actual fix ───────────────────────────────────────────────────── */
UPDATE j
SET    j.[IsAddedInNewJoineeDataEntry] = 1,
       j.[LastUpdatedBy]               = SUSER_SNAME(),
       j.[Lastupdate]                  = SYSDATETIMEOFFSET()
FROM   [dbo].[PermanentPostingJoineeDetail] j
JOIN   @ToFix f ON f.JoineeDetailId = j.[Id];

PRINT CONCAT('Updated ', @@ROWCOUNT, ' row(s) to Entry Completed.');

/* ── Post-check: all WRONG counters must now read 0 ──────────────────────── */
PRINT '';
PRINT '=== Post-check (inside the transaction) ===';
SELECT 'still WRONG - in EmployeeInfo but Entry Pending' AS check_name, COUNT(*) AS n
FROM [dbo].[PermanentPostingJoineeDetail] j
CROSS APPLY (
    SELECT TOP 1 e.[PostingStatus] FROM [dbo].[EmployeeInfo] e
    WHERE (j.[EmployeeId] IS NOT NULL AND e.[EmployeeID] = j.[EmployeeId])
       OR (j.[EmployeeId] IS NULL AND j.[ServiceId] IS NOT NULL
           AND e.[ServiceId] = j.[ServiceId] AND e.[Prefix] = j.[PrefixId] AND e.[OrgId] = j.[MotherOrgId])
    ORDER BY e.[EmployeeID]
) m
WHERE j.[IsAddedInNewJoineeDataEntry] = 0 AND m.[PostingStatus] <> N'ExMember'
UNION ALL
SELECT 'Entry Pending remaining (correctly - not entered, or ex-member)', COUNT(*)
FROM [dbo].[PermanentPostingJoineeDetail] WHERE [IsAddedInNewJoineeDataEntry] = 0;

/* ── Close the transaction according to @Apply ───────────────────────────── */
PRINT '';
IF @Apply = 1
BEGIN
    COMMIT TRAN;
    PRINT '*** COMMITTED - the fix has been applied. ***';
END
ELSE
BEGIN
    ROLLBACK TRAN;
    PRINT '*** DRY RUN (@Apply = 0) - nothing was saved. Set @Apply = 1 above and re-run to apply. ***';
END
GO


/* ============================================================================
   REVERT (only after a COMMIT, and only for the most recent fix batch).
   Restores the flags this script changed, using the backup table.
   ============================================================================ */
-- BEGIN TRAN;
--
-- UPDATE j
-- SET    j.[IsAddedInNewJoineeDataEntry] = b.[OldIsAddedInNewJoineeDataEntry]
-- FROM   [dbo].[PermanentPostingJoineeDetail] j
-- JOIN   [dbo].[PermanentPostingJoineeDetail_EntryStatusFixBackup] b
--        ON b.[JoineeDetailId] = j.[Id]
-- WHERE  b.[FixedOn] = (SELECT MAX([FixedOn]) FROM [dbo].[PermanentPostingJoineeDetail_EntryStatusFixBackup]);
--
-- PRINT CONCAT('Reverted ', @@ROWCOUNT, ' row(s).');
-- ROLLBACK TRAN;   -- swap for COMMIT TRAN when you mean it
