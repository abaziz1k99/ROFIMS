-- NoteSheetSubject : add IsClearanceSubject flag
-- Marks a (General) note-sheet subject as a "clearance" subject so it can be
-- identified when preparing a General note sheet. Only meaningful for the
-- General note-sheet type; other types are always 0.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetSubject')
      AND name = 'IsClearanceSubject'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetSubject]
        ADD [IsClearanceSubject] BIT NOT NULL
            CONSTRAINT [DF_NoteSheetSubject_IsClearanceSubject] DEFAULT (0);
END
GO
