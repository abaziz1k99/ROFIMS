-- PostingOrderMaster & PostingOrderDetail
-- Posting Order generated from approved NoteSheetInfo

-- 1. PostingOrderMaster
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostingOrderMaster')
BEGIN
    CREATE TABLE [dbo].[PostingOrderMaster] (
        [Id]                        INT IDENTITY(1,1) NOT NULL,
        [PostingOrderNo]            NVARCHAR(100) NOT NULL,
        [PostingOrderDate]          DATE NOT NULL,
        [PostingType]               NVARCHAR(50) NOT NULL,           -- New | Inter
        [NoteSheetId]               INT NOT NULL,
        [RefPostingOrderMasterId]   INT NULL,                        -- Reference to another PostingOrder
        [ReferenceNumber]           NVARCHAR(100) NULL,
        [Subject]                   NVARCHAR(500) NULL,
        [MainText]                  NVARCHAR(MAX) NULL,
        [TextType]                  NVARCHAR(10) NULL,               -- en | bn
        [FilesReferences]           NVARCHAR(MAX) NULL,              -- JSON
        [Status]                    NVARCHAR(20) NOT NULL,           -- Draft | Published | Cancelled
        [Remarks]                   NVARCHAR(500) NULL,
        [IsDeleted]                 BIT NOT NULL DEFAULT (0),
        [CreatedBy]                 NVARCHAR(100) NOT NULL,
        [CreatedDate]               DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]             NVARCHAR(100) NULL,
        [Lastupdate]                DATETIMEOFFSET NULL,
        CONSTRAINT [PK_PostingOrderMaster] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_PostingOrderMaster_NoteSheetInfo] FOREIGN KEY ([NoteSheetId])
            REFERENCES [dbo].[NoteSheetInfo]([NoteSheetId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PostingOrderMaster_RefPostingOrder] FOREIGN KEY ([RefPostingOrderMasterId])
            REFERENCES [dbo].[PostingOrderMaster]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_PostingOrderMaster_PostingType] ON [dbo].[PostingOrderMaster]([PostingType]);
    CREATE INDEX [IX_PostingOrderMaster_Status] ON [dbo].[PostingOrderMaster]([Status]);
    CREATE INDEX [IX_PostingOrderMaster_NoteSheetId] ON [dbo].[PostingOrderMaster]([NoteSheetId]);
    CREATE INDEX [IX_PostingOrderMaster_RefPostingOrderMasterId] ON [dbo].[PostingOrderMaster]([RefPostingOrderMasterId]);
END
GO

-- 2. PostingOrderDetail
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostingOrderDetail')
BEGIN
    CREATE TABLE [dbo].[PostingOrderDetail] (
        [Id]                    INT IDENTITY(1,1) NOT NULL,
        [PostingOrderMasterId]  INT NOT NULL,
        [EmployeeId]            INT NOT NULL,
        [Remarks]               NVARCHAR(500) NULL,
        [JoinStatus]            NVARCHAR(30) NULL,  -- Pending | Received | Cancel
        [CancelReason]          NVARCHAR(500) NULL,         -- reason when JoinStatus = Cancel
        [CancelledBy]           NVARCHAR(100) NULL,
        [CancelledDate]         DATETIMEOFFSET NULL,
        [IsDeleted]             BIT NOT NULL DEFAULT (0),
        [AddedBy]               NVARCHAR(100) NULL,
        [InsertDate]            DATETIMEOFFSET NULL DEFAULT SYSDATETIMEOFFSET(),
        [UpdatedDate]           DATETIMEOFFSET NULL,
        CONSTRAINT [PK_PostingOrderDetail] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_PostingOrderDetail_Master] FOREIGN KEY ([PostingOrderMasterId])
            REFERENCES [dbo].[PostingOrderMaster]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_PostingOrderDetail_PostingOrderMasterId] ON [dbo].[PostingOrderDetail]([PostingOrderMasterId]);
    CREATE INDEX [IX_PostingOrderDetail_EmployeeId] ON [dbo].[PostingOrderDetail]([EmployeeId]);
END
GO
