-- Add ExBdLeaveApplicationId FK to NoteSheetInfo table
-- Links the notesheet to its corresponding ExBdLeaveApplication record

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo')
      AND name = 'ExBdLeaveApplicationId'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
    ADD [ExBdLeaveApplicationId] INT NULL;
END
GO

-- Add FK constraint
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_NoteSheetInfo_ExBdLeaveApplication'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
    ADD CONSTRAINT [FK_NoteSheetInfo_ExBdLeaveApplication]
    FOREIGN KEY ([ExBdLeaveApplicationId])
    REFERENCES [dbo].[ExBdLeaveApplication]([ExBdLeaveApplicationId]);
END
GO

ALTER TABLE [dbo].[NoteSheetInfo] DROP CONSTRAINT [FK_NoteSheetInfo_CommonCodePurposeId];
ALTER TABLE [dbo].[NoteSheetInfo] DROP CONSTRAINT [FK_NoteSheetInfo_CommonCodeDestinationCountryId];

-- Drop FK constraints on PurposeId and DestinationCountryId before dropping columns
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_NoteSheetInfo_CommonCodePurposeId')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP CONSTRAINT [FK_NoteSheetInfo_CommonCodePurposeId];
GO

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_NoteSheetInfo_CommonCodeDestinationCountryId')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP CONSTRAINT [FK_NoteSheetInfo_CommonCodeDestinationCountryId];
GO

-- Drop deprecated columns (data now managed in ExBdLeaveApplication table)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'FamilyInfoJson')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP COLUMN [FamilyInfoJson];
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'PurposeId')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP COLUMN [PurposeId];
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'DestinationCountryId')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP COLUMN [DestinationCountryId];
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'FromDate')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP COLUMN [FromDate];
GO

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'ToDate')
    ALTER TABLE [dbo].[NoteSheetInfo] DROP COLUMN [ToDate];
GO
