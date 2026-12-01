-- NoteSheetSupportingDocument removed: NoteSheetInfo uses FilesReferences column (same pattern as MedicalInfo)
-- Run NoteSheetInfo_FilesReferences.sql to add the FilesReferences column

-- Optional: add columns to NoteSheetInfo for template-based generation (if not already present)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'NoteSheetTemplateId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [NoteSheetTemplateId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'TextType')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [TextType] [int] NULL; -- 0=English, 1=Bangla
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'UnitId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [UnitId] [int] NULL; -- RAB Unit (Wing depends on Unit)
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'WingBattalionId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [WingBattalionId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'BranchId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [BranchId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'ReferenceNumber')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [ReferenceNumber] [nvarchar](100) NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'PreparedByEmployeeId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [PreparedByEmployeeId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'RecommenderIdsJson')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [RecommenderIdsJson] [nvarchar](max) NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'FinalApproverId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [FinalApproverId] [int] NULL;
END
GO

-- Workflow: 1=Draft, 2=PendingApproval, 3=Approved, 4=Declined. CurrentApprovalStep: 1=Initiator, 2=Recommender, 3=Final.
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'NoteSheetStatusId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [NoteSheetStatusId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'CurrentApprovalStep')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [CurrentApprovalStep] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'ApprovedByEmployeeId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [ApprovedByEmployeeId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'ApprovedDate')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [ApprovedDate] [date] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'DeclinedByEmployeeId')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [DeclinedByEmployeeId] [int] NULL;
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'DeclinedDate')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [DeclinedDate] [date] NULL;
END;
GO
