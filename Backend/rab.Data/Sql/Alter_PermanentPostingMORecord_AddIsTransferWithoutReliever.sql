-- Add IsTransferWithoutReliever to PermanentPostingMORecord (+ its audit log).
--
-- When "Is Reliever Assigned? = No", the entry form offers a checkbox for the one
-- standard reason: N'বিমোচক ব্যতীত বদলি' (transfer without a reliever). The free-text
-- RelieverNotGivenReason still holds the wording, but reports must not string-match
-- on it — this BIT is the flag they filter on (Stand Release group 2).
--
-- Idempotent: safe to run repeatedly.
--
-- NOTE: the backfill at the bottom contains a Bangla literal. Run this from SSMS, or
-- with `sqlcmd -f 65001`, so the literal is not mangled by the console codepage. A
-- mangled literal silently matches nothing rather than corrupting data.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecord]') AND name = 'IsTransferWithoutReliever'
)
BEGIN
    ALTER TABLE [dbo].[PermanentPostingMORecord]
    ADD [IsTransferWithoutReliever] BIT NULL;
    PRINT 'PermanentPostingMORecord.IsTransferWithoutReliever column added.';
END
ELSE
BEGIN
    PRINT 'PermanentPostingMORecord.IsTransferWithoutReliever already exists — no change needed.';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecordLog]') AND name = 'IsTransferWithoutReliever'
)
BEGIN
    ALTER TABLE [dbo].[PermanentPostingMORecordLog]
    ADD [IsTransferWithoutReliever] BIT NULL;
    PRINT 'PermanentPostingMORecordLog.IsTransferWithoutReliever column added.';
END
ELSE
BEGIN
    PRINT 'PermanentPostingMORecordLog.IsTransferWithoutReliever already exists — no change needed.';
END
GO

-- Backfill: rows already carrying the standard reason as free text are flagged, so
-- historical records classify into the right Stand Release group. Only NULL flags
-- are touched — an explicit 0 set by a user is left alone.
UPDATE [dbo].[PermanentPostingMORecord]
SET    [IsTransferWithoutReliever] = 1
WHERE  [IsTransferWithoutReliever] IS NULL
  AND  [IsReliever] = 0
  AND  LTRIM(RTRIM([RelieverNotGivenReason])) = N'বিমোচক ব্যতীত বদলি';

PRINT CONCAT('Backfilled IsTransferWithoutReliever on ', @@ROWCOUNT, ' PermanentPostingMORecord row(s).');
GO
