-- NoteSheetStyleConfig: style saved per note sheet, not only per note-sheet type.
--
--   NoteSheetId → INT NULL. NULL = the type default (every row before this script);
--                 a value = the style saved for that one note sheet. A preview
--                 resolves: the note sheet's own row → the type-default row → the
--                 built-in defaults. Existing rows stay type defaults, so every
--                 note sheet looks exactly as before until a style is saved for it.
--
-- The old UNIQUE (NoteSheetType) becomes two filtered unique indexes: one type
-- default per NoteSheetType, and at most one row per NoteSheetId.
--
-- Idempotent — safe to re-run.

IF COL_LENGTH('dbo.NoteSheetStyleConfig', 'NoteSheetId') IS NULL
BEGIN
    ALTER TABLE [dbo].[NoteSheetStyleConfig] ADD [NoteSheetId] INT NULL;
    PRINT 'Added NoteSheetStyleConfig.NoteSheetId';
END
GO

-- The unfiltered unique key on NoteSheetType would allow only one row per type.
-- It exists as a table constraint (rab.Data/Sql/NoteSheetStyleConfig.sql) or as a
-- plain unique index; the filtered replacement below reuses the same name.
IF EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.NoteSheetStyleConfig')
      AND name = 'UQ_NoteSheetStyleConfig_Type'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetStyleConfig] DROP CONSTRAINT [UQ_NoteSheetStyleConfig_Type];
    PRINT 'Dropped constraint UQ_NoteSheetStyleConfig_Type';
END
ELSE IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.NoteSheetStyleConfig')
      AND name = 'UQ_NoteSheetStyleConfig_Type'
      AND has_filter = 0
)
BEGIN
    DROP INDEX [UQ_NoteSheetStyleConfig_Type] ON [dbo].[NoteSheetStyleConfig];
    PRINT 'Dropped index UQ_NoteSheetStyleConfig_Type';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.NoteSheetStyleConfig')
      AND name = 'UQ_NoteSheetStyleConfig_Type'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_NoteSheetStyleConfig_Type]
        ON [dbo].[NoteSheetStyleConfig] ([NoteSheetType])
        WHERE [NoteSheetId] IS NULL;
    PRINT 'Added UQ_NoteSheetStyleConfig_Type (type defaults only)';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.NoteSheetStyleConfig')
      AND name = 'UQ_NoteSheetStyleConfig_NoteSheet'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_NoteSheetStyleConfig_NoteSheet]
        ON [dbo].[NoteSheetStyleConfig] ([NoteSheetId])
        WHERE [NoteSheetId] IS NOT NULL;
    PRINT 'Added UQ_NoteSheetStyleConfig_NoteSheet';
END
GO
