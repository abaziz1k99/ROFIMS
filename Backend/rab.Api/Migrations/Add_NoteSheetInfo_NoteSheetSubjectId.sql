-- Add NoteSheetInfo.NoteSheetSubjectId (nullable FK → NoteSheetSubject).
-- Used by General note-sheets: the subject is picked from the General subject master
-- and stored by id; the preview resolves BN/EN via this relation.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'NoteSheetSubjectId' AND Object_ID = Object_ID(N'dbo.NoteSheetInfo')
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [NoteSheetSubjectId] INT NULL;
END
GO

-- Optional FK (only if the NoteSheetSubject table exists and the FK isn't already there).
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = N'NoteSheetSubject')
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_NoteSheetInfo_NoteSheetSubject')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] WITH NOCHECK
        ADD CONSTRAINT [FK_NoteSheetInfo_NoteSheetSubject]
        FOREIGN KEY ([NoteSheetSubjectId]) REFERENCES [dbo].[NoteSheetSubject]([Id]);
END
GO
