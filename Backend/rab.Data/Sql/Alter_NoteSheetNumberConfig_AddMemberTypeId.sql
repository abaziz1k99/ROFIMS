-- Add MemberTypeId column if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('NoteSheetNumberConfig') AND name = 'MemberTypeId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetNumberConfig]
    ADD [MemberTypeId] [int] NOT NULL DEFAULT (0);
END
GO

-- Drop old unique constraint on NoteSheetType alone
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_NoteSheetNumberConfig_Type' AND object_id = OBJECT_ID('NoteSheetNumberConfig'))
BEGIN
    ALTER TABLE [dbo].[NoteSheetNumberConfig] DROP CONSTRAINT [UQ_NoteSheetNumberConfig_Type];
END
GO

-- New unique constraint on (NoteSheetType, MemberTypeId)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_NoteSheetNumberConfig_Type_Member' AND object_id = OBJECT_ID('NoteSheetNumberConfig'))
BEGIN
    ALTER TABLE [dbo].[NoteSheetNumberConfig]
    ADD CONSTRAINT [UQ_NoteSheetNumberConfig_Type_Member] UNIQUE ([NoteSheetType], [MemberTypeId]);
END
GO
