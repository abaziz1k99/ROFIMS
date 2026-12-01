-- Add optional org-tree columns to PreviousRABServiceInfo
-- Unit/Battalion remains in RABUnitCodeId; other levels are nullable.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'RABWingCodeId')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [RABWingCodeId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'RABBranchCodeId')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [RABBranchCodeId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'RABSubBranchCodeId')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [RABSubBranchCodeId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'RABSectionCodeId')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [RABSectionCodeId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'RABSubSectionCodeId')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [RABSubSectionCodeId] INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_CommonCode_RABWing')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABWing]
        FOREIGN KEY ([RABWingCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_CommonCode_RABBranch')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABBranch]
        FOREIGN KEY ([RABBranchCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_CommonCode_RABSubBranch')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSubBranch]
        FOREIGN KEY ([RABSubBranchCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_CommonCode_RABSection')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSection]
        FOREIGN KEY ([RABSectionCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_CommonCode_RABSubSection')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSubSection]
        FOREIGN KEY ([RABSubSectionCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
END
GO
