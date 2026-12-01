-- NoteSheetReferenceEmployee : add PostedOutId
-- Stores the member's Permanent Posting (MO Change) record id (the posted-out
-- record's primary key, dbo.PermanentPostingMORecord.Id) directly on the
-- note-sheet member row. Nullable — not every member has a posted-out record.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetReferenceEmployee')
      AND name = 'PostedOutId'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetReferenceEmployee]
        ADD [PostedOutId] INT NULL;
END
GO
