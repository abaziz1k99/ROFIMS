-- Fix NoteSheetId to use IDENTITY (fixes "Cannot insert NULL into column NoteSheetId")
-- Run this if is_identity = 0 for NoteSheetId. BACKUP your database first.

IF NOT EXISTS (
    SELECT 1 FROM sys.identity_columns
    WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'NoteSheetId'
)
BEGIN
    -- NoteSheetId does not have IDENTITY; recreate table with IDENTITY
    BEGIN TRANSACTION;

    -- Create new table with IDENTITY - includes all NoteSheetInfo columns
    CREATE TABLE [dbo].[NoteSheetInfo_New](
        [NoteSheetId] [int] IDENTITY(1,1) NOT NULL,
        [NoteSheetTypeId] [int] NOT NULL,
        [EmployeeId] [int] NOT NULL,
        [FileNumber] [bigint] NOT NULL,
        [NoteSheetNo] [nvarchar](50) NOT NULL,
        [NoteSheetDate] [date] NOT NULL,
        [PurposeId] [int] NULL,
        [DestinationCountryId] [int] NULL,
        [FromDate] [date] NULL,
        [ToDate] [date] NULL,
        [FamilyMemberId] [int] NULL,
        [FamilyInfoJson] [nvarchar](max) NULL,
        [CurrentUnitId] [int] NULL,
        [TransferUnitId] [int] NULL,
        [NoteSheetTemplateId] [int] NULL,
        [TextType] [int] NULL,
        [UnitId] [int] NULL,
        [WingBattalionId] [int] NULL,
        [BranchId] [int] NULL,
        [ReferenceNumber] [nvarchar](100) NULL,
        [PreparedByEmployeeId] [int] NULL,
        [RecommenderIdsJson] [nvarchar](max) NULL,
        [FinalApproverId] [int] NULL,
        [Subject] [nvarchar](450) NOT NULL,
        [MainText] [nvarchar](max) NOT NULL,
        [Note] [nvarchar](max) NULL,
        [InitiatorId] [int] NOT NULL,
        [InitiatorStatus] [bit] NOT NULL DEFAULT ((0)),
        [InitiatorComments] [nvarchar](450) NOT NULL DEFAULT (''),
        [Status] [bit] NOT NULL DEFAULT ((0)),
        [NoteSheetStatusId] [int] NULL,
        [CurrentApprovalStep] [int] NULL,
        [ApprovedByEmployeeId] [int] NULL,
        [ApprovedDate] [date] NULL,
        [DeclinedByEmployeeId] [int] NULL,
        [DeclinedDate] [date] NULL,
        [Remark] [nvarchar](450) NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        [FilesReferences] [nvarchar](max) NULL,
        [NoteSheetType] [nvarchar](50) NULL,
        [DraftPostingMasterId] [int] NULL,
        CONSTRAINT [PK_NoteSheetInfo_New] PRIMARY KEY CLUSTERED ([NoteSheetId] ASC),
        CONSTRAINT [FK_NoteSheetInfo_New_DraftPostingMaster] FOREIGN KEY ([DraftPostingMasterId])
            REFERENCES [dbo].[DraftPostingMaster]([Id]) ON DELETE NO ACTION
    );

    -- Copy data if any (remove columns from INSERT/SELECT if your source table doesn't have them)
    IF EXISTS (SELECT 1 FROM [dbo].[NoteSheetInfo])
    BEGIN
        SET IDENTITY_INSERT [dbo].[NoteSheetInfo_New] ON;
        INSERT INTO [dbo].[NoteSheetInfo_New] (
            NoteSheetId, NoteSheetTypeId, EmployeeId, FileNumber, NoteSheetNo, NoteSheetDate,
            PurposeId, DestinationCountryId, FromDate, ToDate, FamilyMemberId, FamilyInfoJson,
            CurrentUnitId, TransferUnitId, NoteSheetTemplateId, TextType, UnitId, WingBattalionId, BranchId,
            ReferenceNumber, PreparedByEmployeeId, RecommenderIdsJson, FinalApproverId,
            Subject, MainText, Note, InitiatorId, InitiatorStatus, InitiatorComments, Status,
            NoteSheetStatusId, CurrentApprovalStep, ApprovedByEmployeeId, ApprovedDate, DeclinedByEmployeeId, DeclinedDate,
            Remark, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate, FilesReferences, NoteSheetType, DraftPostingMasterId
        )
        SELECT
            NoteSheetId, NoteSheetTypeId, EmployeeId, FileNumber, NoteSheetNo, NoteSheetDate,
            PurposeId, DestinationCountryId, FromDate, ToDate, FamilyMemberId, FamilyInfoJson,
            CurrentUnitId, TransferUnitId, NoteSheetTemplateId, TextType, UnitId, WingBattalionId, BranchId,
            ReferenceNumber, PreparedByEmployeeId, RecommenderIdsJson, FinalApproverId,
            Subject, MainText, Note, InitiatorId, InitiatorStatus, InitiatorComments, Status,
            NoteSheetStatusId, CurrentApprovalStep, ApprovedByEmployeeId, ApprovedDate, DeclinedByEmployeeId, DeclinedDate,
            Remark, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate, FilesReferences,
            CASE NoteSheetTypeId WHEN 1 THEN 'General' WHEN 3 THEN 'ExBDLeave' WHEN 4 THEN 'NewPosting' WHEN 5 THEN 'InterPosting' ELSE 'General' END,
            NULL AS DraftPostingMasterId
        FROM [dbo].[NoteSheetInfo];
        SET IDENTITY_INSERT [dbo].[NoteSheetInfo_New] OFF;
    END;

    DROP TABLE [dbo].[NoteSheetInfo];
    EXEC sp_rename 'dbo.NoteSheetInfo_New', 'NoteSheetInfo';
    EXEC sp_rename 'PK_NoteSheetInfo_New', 'PK_NoteSheetInfo', 'OBJECT';

    COMMIT TRANSACTION;
    PRINT 'NoteSheetId fixed: IDENTITY(1,1) applied.';
END
ELSE
    PRINT 'NoteSheetId already has IDENTITY.';
GO
