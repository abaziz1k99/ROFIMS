-- ExBdLeaveClearance
-- Clearance generated from approved Ex-BD Leave NoteSheetInfo

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExBdLeaveClearance')
BEGIN
    CREATE TABLE [dbo].[ExBdLeaveClearance] (
        [Id]                    INT IDENTITY(1,1) NOT NULL,
        [LetterNo]              NVARCHAR(100) NOT NULL,
        [LetterDate]            DATE NOT NULL,
        [NoteSheetId]           INT NOT NULL,
        [Subject]               NVARCHAR(500) NULL,
        [AddressTo]             NVARCHAR(MAX) NULL,              -- Rich text HTML
        [ReferenceNo]           NVARCHAR(MAX) NULL,              -- JSON array
        [Body]                  NVARCHAR(MAX) NULL,              -- Rich text HTML
        [Onulipi]               NVARCHAR(MAX) NULL,              -- JSON array
        [Attachments]           NVARCHAR(MAX) NULL,              -- JSON array of { text } — Attachment list, shown above Onulipi
        [TextType]              NVARCHAR(10) NULL,               -- en
        [FilesReferences]       NVARCHAR(MAX) NULL,              -- JSON
        [Status]                NVARCHAR(20) NOT NULL DEFAULT 'Draft',
        [Remarks]               NVARCHAR(MAX) NULL,

        -- Approval
        [ApprovalEmployeeId]    INT NULL,
        [ApprovalStatus]        NVARCHAR(20) NULL,
        [ApprovalNote]          NVARCHAR(MAX) NULL,
        [CancelReason]          NVARCHAR(MAX) NULL,
        [ApprovalDate]          DATETIMEOFFSET NULL,

        -- Audit
        [IsDeleted]             BIT NOT NULL DEFAULT (0),
        [CreatedBy]             NVARCHAR(100) NOT NULL,
        [CreatedDate]           DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]         NVARCHAR(100) NULL,
        [Lastupdate]            DATETIMEOFFSET NULL,

        CONSTRAINT [PK_ExBdLeaveClearance] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_ExBdLeaveClearance_NoteSheetInfo] FOREIGN KEY ([NoteSheetId])
            REFERENCES [dbo].[NoteSheetInfo]([NoteSheetId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_ExBdLeaveClearance_Status] ON [dbo].[ExBdLeaveClearance]([Status]);
    CREATE INDEX [IX_ExBdLeaveClearance_NoteSheetId] ON [dbo].[ExBdLeaveClearance]([NoteSheetId]);
END
GO
