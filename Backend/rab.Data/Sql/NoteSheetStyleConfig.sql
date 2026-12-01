IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetStyleConfig')
BEGIN
    CREATE TABLE [dbo].[NoteSheetStyleConfig](
        [ConfigId]              [int] IDENTITY(1,1) NOT NULL,
        [NoteSheetType]         [nvarchar](50) NOT NULL,
        -- NULL = the type default; a value = the style saved for that one note sheet.
        [NoteSheetId]           [int] NULL,
        [FontDelta]             [decimal](4, 2) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_FontDelta] DEFAULT ((0)),
        [DefaultPageSize]       [nvarchar](20) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_DefaultPageSize] DEFAULT (N'Legal'),
        [ApproverGapPx]         [int] NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_ApproverGapPx] DEFAULT ((24)),
        [ApproverGapEm]         [decimal](5, 2) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_ApproverGapEm] DEFAULT ((6.25)),
        [SigDateGapEm]          [decimal](4, 2) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_SigDateGapEm] DEFAULT ((1)),
        [InitiatorTopMarginPx]  [int] NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_InitiatorTopMarginPx] DEFAULT ((25)),
        [ApproverMinHeightPx]   [int] NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_ApproverMinHeightPx] DEFAULT ((45)),
        [Status]                [bit] NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_Status] DEFAULT ((1)),
        [CreatedBy]             [varchar](100) NOT NULL,
        [CreatedDate]           [datetimeoffset](7) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_CreatedDate] DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]         [varchar](100) NOT NULL,
        [Lastupdate]            [datetimeoffset](7) NOT NULL CONSTRAINT [DF_NoteSheetStyleConfig_Lastupdate] DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_NoteSheetStyleConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC)
    );
END
GO

-- One type default per NoteSheetType and at most one row per note sheet. Databases
-- created with the older UNIQUE (NoteSheetType) constraint are upgraded by
-- rab.Api/Migrations/Add_NoteSheetStyleConfig_NoteSheetId.sql.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.NoteSheetStyleConfig') AND name = 'UQ_NoteSheetStyleConfig_Type')
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_NoteSheetStyleConfig_Type]
        ON [dbo].[NoteSheetStyleConfig] ([NoteSheetType])
        WHERE [NoteSheetId] IS NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.NoteSheetStyleConfig') AND name = 'UQ_NoteSheetStyleConfig_NoteSheet')
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_NoteSheetStyleConfig_NoteSheet]
        ON [dbo].[NoteSheetStyleConfig] ([NoteSheetId])
        WHERE [NoteSheetId] IS NOT NULL;
GO
