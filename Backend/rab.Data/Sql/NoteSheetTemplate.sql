-- Table: NoteSheetTemplate (Basic Setup - templates for NoteSheet Generate)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NoteSheetTemplate]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[NoteSheetTemplate](
        [NoteSheetTemplateId] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](200) NOT NULL,
        [MainTextEn] [nvarchar](max) NULL,
        [MainTextBn] [nvarchar](max) NULL,
        [Remarks] [nvarchar](1000) NULL,
        [Status] [bit] NOT NULL DEFAULT ((1)),
        [IsRelatedToEmployee] [bit] NOT NULL DEFAULT ((0)),
        [SelectedEmployeeJson] [nvarchar](max) NULL,
        [ApproverChainJson] [nvarchar](max) NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_NoteSheetTemplate] PRIMARY KEY CLUSTERED ([NoteSheetTemplateId] ASC)
    ) ON [PRIMARY];
    ALTER TABLE [dbo].[NoteSheetTemplate] ADD CONSTRAINT [DF_NoteSheetTemplate_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];
    ALTER TABLE [dbo].[NoteSheetTemplate] ADD CONSTRAINT [DF_NoteSheetTemplate_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];
END
GO
