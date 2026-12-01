-- ExBdLeaveOfficeOrder
-- Office Order generated from approved Ex-BD Leave NoteSheetInfo

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExBdLeaveOfficeOrder')
BEGIN
    CREATE TABLE [dbo].[ExBdLeaveOfficeOrder] (
        [Id]                    INT IDENTITY(1,1) NOT NULL,
        [LetterNo]              NVARCHAR(100) NOT NULL,
        [LetterDate]            DATE NOT NULL,
        [NoteSheetId]           INT NOT NULL,
        [Subject]               NVARCHAR(500) NULL,
        [AddressTo]             NVARCHAR(MAX) NULL,              -- Rich text HTML
        [ReferenceNo]           NVARCHAR(MAX) NULL,              -- JSON array
        [Body]                  NVARCHAR(MAX) NULL,              -- Rich text HTML
        [Onulipi]               NVARCHAR(MAX) NULL,              -- JSON array (same as PostingOrder FooterText)
        [Attachments]           NVARCHAR(MAX) NULL,              -- JSON array of { text } — সংযুক্ত list, shown above Onulipi
        [TextType]              NVARCHAR(10) NULL,               -- en | bn
        [FilesReferences]       NVARCHAR(MAX) NULL,              -- JSON
        [Status]                NVARCHAR(20) NOT NULL DEFAULT 'Draft',  -- Draft | Published | Cancelled
        [Remarks]               NVARCHAR(MAX) NULL,

        -- Approval (single step)
        [ApprovalEmployeeId]    INT NULL,
        [ApprovalStatus]        NVARCHAR(20) NULL,               -- pending | approve | cancel
        [ApprovalNote]          NVARCHAR(MAX) NULL,
        [CancelReason]          NVARCHAR(MAX) NULL,
        [ApprovalDate]          DATETIMEOFFSET NULL,

        -- Audit
        [IsDeleted]             BIT NOT NULL DEFAULT (0),
        [CreatedBy]             NVARCHAR(100) NOT NULL,
        [CreatedDate]           DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]         NVARCHAR(100) NULL,
        [Lastupdate]            DATETIMEOFFSET NULL,

        CONSTRAINT [PK_ExBdLeaveOfficeOrder] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_ExBdLeaveOfficeOrder_NoteSheetInfo] FOREIGN KEY ([NoteSheetId])
            REFERENCES [dbo].[NoteSheetInfo]([NoteSheetId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_ExBdLeaveOfficeOrder_Status] ON [dbo].[ExBdLeaveOfficeOrder]([Status]);
    CREATE INDEX [IX_ExBdLeaveOfficeOrder_NoteSheetId] ON [dbo].[ExBdLeaveOfficeOrder]([NoteSheetId]);
END
GO
