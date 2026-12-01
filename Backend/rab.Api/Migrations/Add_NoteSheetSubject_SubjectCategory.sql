-- NoteSheetSubject : replace IsClearanceSubject BIT with SubjectCategory NVARCHAR(30) NULL
-- Values: 'Clearance' | 'RTU' | 'Promotion' | NULL (none). Only General subjects may carry one.
-- Supersedes Add_NoteSheetSubject_IsClearanceSubject.sql (kept as history for fresh installs).
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetSubject')
      AND name = 'SubjectCategory'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetSubject]
        ADD [SubjectCategory] NVARCHAR(30) NULL;

    -- Backfill: the old clearance flag becomes the 'Clearance' category. The flag may
    -- not exist at all (Add_NoteSheetSubject_IsClearanceSubject.sql never run), so the
    -- update is dynamic to avoid a compile-time reference to a missing column.
    IF EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID('dbo.NoteSheetSubject')
          AND name = 'IsClearanceSubject'
    )
        EXEC (N'UPDATE [dbo].[NoteSheetSubject]
                   SET [SubjectCategory] = N''Clearance''
                 WHERE [IsClearanceSubject] = 1;');
END
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetSubject')
      AND name = 'IsClearanceSubject'
)
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.default_constraints
        WHERE name = 'DF_NoteSheetSubject_IsClearanceSubject'
    )
        ALTER TABLE [dbo].[NoteSheetSubject]
            DROP CONSTRAINT [DF_NoteSheetSubject_IsClearanceSubject];

    ALTER TABLE [dbo].[NoteSheetSubject]
        DROP COLUMN [IsClearanceSubject];
END
GO
