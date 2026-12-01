-- Table: NoteSheetInfo (System Generated Note-Sheet / template-based generation)
-- Run this script if the table is missing (fixes "not found NoteSheetInfo").
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetInfo')
BEGIN
    CREATE TABLE [dbo].[NoteSheetInfo](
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
        [Remark] [nvarchar](450) NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_NoteSheetInfo] PRIMARY KEY CLUSTERED ([NoteSheetId] ASC)
    );
    ALTER TABLE [dbo].[NoteSheetInfo] ADD CONSTRAINT [DF_NoteSheetInfo_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];
    ALTER TABLE [dbo].[NoteSheetInfo] ADD CONSTRAINT [DF_NoteSheetInfo_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];
    PRINT 'Table NoteSheetInfo created.';
END
ELSE
    PRINT 'Table NoteSheetInfo already exists.';
GO

-- Add FamilyInfoJson if table existed without it (multiple family stored as JSON)
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetInfo')
   AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NoteSheetInfo') AND name = 'FamilyInfoJson')
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [FamilyInfoJson] [nvarchar](max) NULL;
    PRINT 'Column NoteSheetInfo.FamilyInfoJson added.';
END
GO
