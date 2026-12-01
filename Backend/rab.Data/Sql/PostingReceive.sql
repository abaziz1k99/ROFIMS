-- Table: PostingReceive
-- Tracks the "receive" of employees at their new (transfer) unit
-- after a posting notesheet has been approved.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostingReceive')
BEGIN
    CREATE TABLE [dbo].[PostingReceive] (
        [Id]                      INT IDENTITY(1,1) NOT NULL,
        [DraftPostingMasterId]    INT NOT NULL,
        [DraftPostingDetailId]    INT NOT NULL,
        [NoteSheetId]             INT NULL,
        [EmployeeId]              INT NOT NULL,
        [TransferRabUnitId]       INT NULL,
        [JoiningDate]             DATE NULL,
        [ReceiveStatus]           VARCHAR(30) NOT NULL DEFAULT 'Pending',
        [ReceivedBy]              VARCHAR(100) NULL,
        [ReceivedDate]            DATETIMEOFFSET NULL,
        [Remarks]                 NVARCHAR(500) NULL,
        [CreatedBy]               VARCHAR(100) NOT NULL,
        [CreatedDate]             DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]           VARCHAR(100) NULL,
        [Lastupdate]              DATETIMEOFFSET NULL,
        CONSTRAINT [PK_PostingReceive] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_PostingReceive_DraftPostingMaster] FOREIGN KEY ([DraftPostingMasterId])
            REFERENCES [dbo].[DraftPostingMaster]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PostingReceive_DraftPostingDetail] FOREIGN KEY ([DraftPostingDetailId])
            REFERENCES [dbo].[DraftPostingDetail]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_PostingReceive_DraftPostingMasterId] ON [dbo].[PostingReceive]([DraftPostingMasterId]);
    CREATE INDEX [IX_PostingReceive_EmployeeId] ON [dbo].[PostingReceive]([EmployeeId]);
    CREATE INDEX [IX_PostingReceive_ReceiveStatus] ON [dbo].[PostingReceive]([ReceiveStatus]);
    PRINT 'Table PostingReceive created.';
END
ELSE
    PRINT 'Table PostingReceive already exists.';
GO

-- View: vw_PostingReceiveWithEmployees
-- Returns PostingReceive rows whose employee has been included in a generated Posting Order.
-- Supports both NewPosting (DraftPostingMaster) and InterPosting (DraftInterPostingMaster).
CREATE OR ALTER VIEW [dbo].[vw_PostingReceiveWithEmployees] AS
SELECT
    pr.[Id]                     AS PostingReceiveId,
    pr.[DraftPostingMasterId],
    pr.[DraftPostingDetailId],
    pr.[NoteSheetId],
    pr.[EmployeeId],
    pr.[TransferRabUnitId],
    cc_tu.[CodeValueEN]         AS TransferRabUnitName,
    pr.[JoiningDate],
    pr.[ReceiveStatus],
    pr.[ReceivedBy],
    pr.[ReceivedDate],
    pr.[Remarks]                AS ReceiveRemarks,

    COALESCE(dm.[DraftPostingNo], dim.[DraftInterPostingNo])
                                AS DraftPostingNo,
    COALESCE(dm.[DraftPostingDate], dim.[DraftInterPostingDate])
                                AS DraftPostingDate,

    ns.[NoteSheetNo],
    ns.[NoteSheetDate],
    ns.[FinalApprovalApprovedDate] AS ApprovalDate,

    pom.[Id]                    AS PostingOrderMasterId,
    pom.[PostingOrderNo],
    pom.[PostingOrderDate],

    el.[ServiceId],
    el.[PrefixName],
    el.[FullNameEN],
    el.[FullNameBN],
    el.[RABID]                  AS RabID,
    el.[RankName],
    el.[RankNameBN],
    el.[CorpsName],
    el.[CorpsNameBN],
    el.[TradeName],
    el.[TradeNameBN],
    el.[MotherUnitName],
    el.[MotherUnitNameBN],
    el.[JoiningDateInRAB],
    el.[RankSortOrder]
FROM [dbo].[PostingReceive] pr
-- Join to NoteSheetInfo via the shared DraftPostingMasterId column
INNER JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[DraftPostingMasterId] = pr.[DraftPostingMasterId]
   AND ns.[NoteSheetType] IN (N'NewPosting', N'InterPosting')
   AND ns.[FinalApprovalStatus] = N'approve'
-- NewPosting: join DraftPostingMaster for draft info
LEFT JOIN [dbo].[DraftPostingMaster] dm
    ON dm.[Id] = pr.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'NewPosting'
-- InterPosting: join DraftInterPostingMaster for draft info
LEFT JOIN [dbo].[DraftInterPostingMaster] dim
    ON dim.[Id] = pr.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'InterPosting'
-- Require that this employee was actually included in a generated Posting Order.
INNER JOIN [dbo].[PostingOrderMaster] pom
    ON pom.[NoteSheetId] = ns.[NoteSheetId]
   AND pom.[IsDeleted] = 0
INNER JOIN [dbo].[PostingOrderDetail] pod
    ON pod.[PostingOrderMasterId] = pom.[Id]
   AND pod.[EmployeeId] = pr.[EmployeeId]
   AND pod.[IsDeleted] = 0
INNER JOIN [dbo].[vw_EmployeeList] el
    ON el.[EmployeeID] = pr.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = pr.[TransferRabUnitId]
   AND cc_tu.[CodeType] = N'RabUnit';
GO
