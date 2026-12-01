/* ============================================================================
   DELETE specific duplicate New Posting Person rows.

   THIS DELETES DATA. There is NO automatic rule here on purpose — you name the
   exact JoineeIds to remove. Run Find_NewPosting_Duplicates.sql first, and read
   the two warnings below before choosing.

   ---------------------------------------------------------------------------
   WARNING 1 — the "KEEP (suggested)" column in the Find script is NOT reliable
   when PostingRecordId differs. It ranks by Entry status, then EmployeeInfo
   link, then age. It does NOT look at PostingRecordId. So it can suggest
   keeping an ORPHAN row (PostingRecordId = NULL) over the row that is properly
   attached to a posting record. Always prefer the row WITH a PostingRecordId.

   WARNING 2 — two rows under different PostingRecordIds may not be a duplicate
   at all. They can be two genuine posting records, each with its own joinee
   detail, that happen to name the same incoming person. Deleting one orphans
   that posting record's reliever. Use SECTION 0 to inspect before deciding.
   ---------------------------------------------------------------------------

   WHAT IT DOES
     1. Snapshots the complete rows into a backup table (full restore possible).
     2. Deletes the rows you listed.

   No audit-log row is written - deliberately, per request. The backup table is
   kept because it is the only way to undo this; see RESTORE at the bottom.

   HOW TO RUN
     a) Put the JoineeIds in @ToDelete below.
     b) Run with @Apply = 0  -> shows what would go, saves nothing.
     c) Set  @Apply = 1      -> performs the delete.

     sqlcmd -S <server> -d <database> -E -I -i Delete_NewPosting_DuplicateRows.sql
     or open in SSMS and Execute.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* ----------------------------------------------------------------------------
   SECTION 0 — INSPECT FIRST. Shows each candidate together with its parent
   posting record and the posted-out member it belongs to. This is what tells
   you whether a row is a stray copy or a real second posting.
   Edit the id list to match the rows you are considering.
   ---------------------------------------------------------------------------- */
PRINT '=== 0. Inspection ===';

SELECT
    j.[Id]                          AS JoineeId,
    j.[PermanentPostingMORecordId]  AS PostingRecordId,
    j.[ServiceId]                   AS JoineeServiceId,
    j.[NameBangla]                  AS JoineeName,
    j.[IsAddedInNewJoineeDataEntry] AS EntryFlag,
    j.[JoiningOrderNo],
    j.[JoiningOrderDate],
    CASE WHEN j.[JoiningOrderFilesReferences] IS NULL THEN 'no files' ELSE 'HAS FILES' END AS Files,
    j.[CreatedDate],
    r.[Id]                          AS ParentRecordId,
    r.[PostingOrderNo]              AS ParentPostingOrderNo,
    r.[PostingUnitId]               AS ParentPostingUnitId,
    po.[ServiceId]                  AS PostedOutServiceId,
    po.[FullNameEN]                 AS PostedOutMember
FROM [dbo].[PermanentPostingJoineeDetail] j
LEFT JOIN [dbo].[PermanentPostingMORecord] r ON r.[Id] = j.[PermanentPostingMORecordId]
LEFT JOIN [dbo].[EmployeeInfo] po            ON po.[EmployeeID] = r.[PostedOutEmployeeId]
WHERE j.[Id] IN (
    /* <<< the ids you are looking at — candidates AND the rows you plan to keep */
    4247, 4249, 4170, 4172
)
ORDER BY j.[ServiceId], j.[Id];
GO

/* ----------------------------------------------------------------------------
   Backup table — full row copy, created once, appended to on each run.

   [Id] is written as an EXPRESSION (CAST) rather than selected straight through.
   SELECT INTO copies the IDENTITY property with the column, and an identity
   column rejects the explicit Id we need to store. Wrapping it in CAST strips
   that property and leaves a plain INT.

   An earlier version of this script got that wrong, so if a backup table from
   that version is already present it is repaired here: empty -> dropped and
   recreated; non-empty -> renamed aside so nothing is lost.
   ---------------------------------------------------------------------------- */
IF OBJECT_ID(N'[dbo].[PermanentPostingJoineeDetail_DeletedBackup]') IS NOT NULL
   AND EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingJoineeDetail_DeletedBackup]')
                 AND name = 'Id' AND is_identity = 1)
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[PermanentPostingJoineeDetail_DeletedBackup])
    BEGIN
        DECLARE @aside SYSNAME = CONCAT('PermanentPostingJoineeDetail_DeletedBackup_old_',
                                        FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmmss'));
        EXEC sp_rename 'dbo.PermanentPostingJoineeDetail_DeletedBackup', @aside;
        PRINT CONCAT('Old backup table had an identity Id and held rows - renamed to ', @aside, '.');
    END
    ELSE
    BEGIN
        DROP TABLE [dbo].[PermanentPostingJoineeDetail_DeletedBackup];
        PRINT 'Dropped empty backup table that had an identity Id (created by an earlier version).';
    END
END
GO

IF OBJECT_ID(N'[dbo].[PermanentPostingJoineeDetail_DeletedBackup]') IS NULL
BEGIN
    SELECT TOP 0
           CAST(NULL AS DATETIMEOFFSET) AS [DeletedOn],
           CAST(NULL AS NVARCHAR(128))  AS [DeletedBy],
           CAST([Id] AS INT)            AS [Id],      -- CAST strips IDENTITY
           [PermanentPostingMORecordId], [IsAddedInNewJoineeDataEntry], [EmployeeId], [PrefixId], [MotherOrgId], [MotherOrgUnitId], [MemberType], [Rank], [Corps], [Trade], [ServiceId], [PreviousRabId], [NameBangla], [JoiningOrderNo], [JoiningOrderDate], [PossibleJoiningDate], [JoiningOrderFilesReferences], [CreatedBy], [CreatedDate], [LastUpdatedBy], [Lastupdate]
    INTO   [dbo].[PermanentPostingJoineeDetail_DeletedBackup]
    FROM   [dbo].[PermanentPostingJoineeDetail];
    PRINT 'Created backup table PermanentPostingJoineeDetail_DeletedBackup.';
END
ELSE
BEGIN
    PRINT 'Backup table already exists - this run will append to it.';
END
GO

/* ============================================================================
   >>>>>>  THE TWO THINGS YOU SET  <<<<<<
   ============================================================================ */
DECLARE @Apply BIT = 0;      -- 0 = dry run (nothing saved), 1 = delete for real

DECLARE @ToDelete TABLE (JoineeId INT PRIMARY KEY);
INSERT INTO @ToDelete (JoineeId) VALUES
    /* <<< ONLY the surplus rows you have decided to remove. One per line. */
    (0);                     -- replace 0 with real ids, e.g. (4247),(4172)

DELETE FROM @ToDelete WHERE JoineeId = 0;   -- ignore the placeholder

BEGIN TRAN;

PRINT '';
PRINT '=== Rows that will be deleted ===';
SELECT j.[Id] AS JoineeId, j.[PermanentPostingMORecordId] AS PostingRecordId,
       j.[ServiceId], j.[NameBangla], j.[IsAddedInNewJoineeDataEntry] AS EntryFlag
FROM [dbo].[PermanentPostingJoineeDetail] j
JOIN @ToDelete d ON d.JoineeId = j.[Id];

DECLARE @found INT = (SELECT COUNT(*) FROM [dbo].[PermanentPostingJoineeDetail] j JOIN @ToDelete d ON d.JoineeId = j.[Id]);
DECLARE @asked INT = (SELECT COUNT(*) FROM @ToDelete);
PRINT CONCAT('Ids listed: ', @asked, '   Rows matched: ', @found);
IF @asked <> @found
    PRINT '!! Some ids do not exist (already deleted?). Check the list before applying.';

/* ── 1. Full-row backup ──────────────────────────────────────────────────── */
INSERT INTO [dbo].[PermanentPostingJoineeDetail_DeletedBackup]
        ([DeletedOn], [DeletedBy], [Id], [PermanentPostingMORecordId], [IsAddedInNewJoineeDataEntry], [EmployeeId], [PrefixId], [MotherOrgId], [MotherOrgUnitId], [MemberType], [Rank], [Corps], [Trade], [ServiceId], [PreviousRabId], [NameBangla], [JoiningOrderNo], [JoiningOrderDate], [PossibleJoiningDate], [JoiningOrderFilesReferences], [CreatedBy], [CreatedDate], [LastUpdatedBy], [Lastupdate])
SELECT SYSDATETIMEOFFSET(), SUSER_SNAME(), j.[Id], j.[PermanentPostingMORecordId], j.[IsAddedInNewJoineeDataEntry], j.[EmployeeId], j.[PrefixId], j.[MotherOrgId], j.[MotherOrgUnitId], j.[MemberType], j.[Rank], j.[Corps], j.[Trade], j.[ServiceId], j.[PreviousRabId], j.[NameBangla], j.[JoiningOrderNo], j.[JoiningOrderDate], j.[PossibleJoiningDate], j.[JoiningOrderFilesReferences], j.[CreatedBy], j.[CreatedDate], j.[LastUpdatedBy], j.[Lastupdate]
FROM [dbo].[PermanentPostingJoineeDetail] j
JOIN @ToDelete d ON d.JoineeId = j.[Id];

PRINT CONCAT('Backed up ', @@ROWCOUNT, ' full row(s).');

/* ── 2. The delete ───────────────────────────────────────────────────────── */
DELETE j
FROM [dbo].[PermanentPostingJoineeDetail] j
JOIN @ToDelete d ON d.JoineeId = j.[Id];

PRINT CONCAT('Deleted ', @@ROWCOUNT, ' row(s).');

/* ── Close according to @Apply ───────────────────────────────────────────── */
PRINT '';
IF @Apply = 1
BEGIN
    COMMIT TRAN;
    PRINT '*** COMMITTED - rows deleted. Restore data is in PermanentPostingJoineeDetail_DeletedBackup. ***';
END
ELSE
BEGIN
    ROLLBACK TRAN;
    PRINT '*** DRY RUN (@Apply = 0) - nothing was deleted. Set @Apply = 1 to apply. ***';
END
GO

/* ============================================================================
   RESTORE a deleted row (identity insert, so the original Id comes back).
   Replace <JoineeId> with the row you want back.
   ============================================================================ */
-- SET IDENTITY_INSERT [dbo].[PermanentPostingJoineeDetail] ON;
-- INSERT INTO [dbo].[PermanentPostingJoineeDetail]
--     ([Id],[PermanentPostingMORecordId],[IsAddedInNewJoineeDataEntry],[EmployeeId],[PrefixId],
--      [MotherOrgId],[MotherOrgUnitId],[MemberType],[Rank],[Corps],[Trade],[ServiceId],
--      [PreviousRabId],[NameBangla],[JoiningOrderNo],[JoiningOrderDate],[PossibleJoiningDate],
--      [JoiningOrderFilesReferences],[CreatedBy],[CreatedDate],[LastUpdatedBy],[Lastupdate])
-- SELECT [Id],[PermanentPostingMORecordId],[IsAddedInNewJoineeDataEntry],[EmployeeId],[PrefixId],
--        [MotherOrgId],[MotherOrgUnitId],[MemberType],[Rank],[Corps],[Trade],[ServiceId],
--        [PreviousRabId],[NameBangla],[JoiningOrderNo],[JoiningOrderDate],[PossibleJoiningDate],
--        [JoiningOrderFilesReferences],[CreatedBy],[CreatedDate],[LastUpdatedBy],[Lastupdate]
-- FROM [dbo].[PermanentPostingJoineeDetail_DeletedBackup]
-- WHERE [Id] = <JoineeId>;
-- SET IDENTITY_INSERT [dbo].[PermanentPostingJoineeDetail] OFF;
