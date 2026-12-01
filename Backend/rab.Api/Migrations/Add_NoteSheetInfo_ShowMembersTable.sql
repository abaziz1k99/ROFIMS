-- NoteSheetInfo : add ShowMembersTable flag
-- Controls whether the members table is printed in a General note sheet (preview screen,
-- Print / PDF, Word). Members are ALWAYS saved in NoteSheetReferenceEmployee, so the note
-- sheet stays linked to each employee even when the table is hidden.
-- Default 1 keeps every existing note sheet unchanged.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo')
      AND name = 'ShowMembersTable'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
        ADD [ShowMembersTable] BIT NOT NULL
            CONSTRAINT [DF_NoteSheetInfo_ShowMembersTable] DEFAULT (1);
END
GO
