-- Add SubBranchId, SectionId, SubSectionId columns to NoteSheetInfo table
-- These support the full unit hierarchy: Unit → Wing → Branch → Sub-Branch → Section → Sub-Section

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NoteSheetInfo') AND name = 'SubBranchId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [SubBranchId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NoteSheetInfo') AND name = 'SectionId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [SectionId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('NoteSheetInfo') AND name = 'SubSectionId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [SubSectionId] INT NULL;
END
GO
