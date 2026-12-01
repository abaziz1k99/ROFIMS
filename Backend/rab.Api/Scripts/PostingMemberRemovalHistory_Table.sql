-- ============================================================
-- Posting Member Removal History
-- Run ONCE on the database to create the audit table.
--
-- Tracks every member removal from a draft posting list.
-- NoteSheetStatusAtRemoval is computed by the backend from
-- NoteSheetInfo.CurrentStatus + FinalApprovalStatus, giving
-- an exact stage: Draft | Pending - Initiator |
-- Pending - Recommender | Pending - Final Approval |
-- Approved | Declined
-- ============================================================

CREATE TABLE [dbo].[PostingMemberRemovalHistory]
(
    [Id]                         INT               IDENTITY(1,1) NOT NULL,

    -- ── Posting context ───────────────────────────────────
    [DraftPostingMasterId]       INT               NOT NULL,
    [IsInterPosting]             BIT               NOT NULL
        CONSTRAINT [DF_PMRH_IsInterPosting] DEFAULT (0),

    -- DraftPostingMaster.DraftPostingNo or DraftInterPostingMaster.DraftInterPostingNo
    [DraftPostingNo]             NVARCHAR(50)      NULL,

    -- ── Employee reference ────────────────────────────────
    [EmployeeId]                 INT               NOT NULL,

    -- ── Original posting assignment ───────────────────────
    [OriginalTransferRabUnitId]  INT               NULL,
    [OriginalTransferRabUnitName] NVARCHAR(200)    NULL,
    [OriginalTransferWingName]   NVARCHAR(200)     NULL,
    [OriginalTransferBranchName] NVARCHAR(200)     NULL,
    [OriginalTransferSectionName] NVARCHAR(200)    NULL,
    [OriginalRemarks]            NVARCHAR(MAX)     NULL,

    -- ── Notesheet context ─────────────────────────────────
    [NoteSheetId]                INT               NULL,
    [NoteSheetNo]                NVARCHAR(100)     NULL,

    -- Computed by backend from NoteSheetInfo at time of removal:
    -- Draft | Pending - Initiator | Pending - Recommender |
    -- Pending - Final Approval | Approved | Declined
    [NoteSheetStatusAtRemoval]   NVARCHAR(60)      NULL,

    -- ── Standard audit columns ────────────────────────────────
    [CreatedBy]                  VARCHAR(100)      NOT NULL,
    [CreatedDate]                DATETIMEOFFSET(7) NOT NULL
        CONSTRAINT [DF_PMRH_CreatedDate] DEFAULT (sysdatetimeoffset()),
    [LastUpdatedBy]              VARCHAR(100)      NULL,
    [Lastupdate]                 DATETIMEOFFSET(7) NULL,

    CONSTRAINT [PK_PostingMemberRemovalHistory]
        PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Fast lookup by posting master + type
CREATE NONCLUSTERED INDEX [IX_PMRH_Master]
    ON [dbo].[PostingMemberRemovalHistory]
    ([DraftPostingMasterId], [IsInterPosting]);
GO

-- Fast lookup by notesheet (for cross-reference)
CREATE NONCLUSTERED INDEX [IX_PMRH_NoteSheet]
    ON [dbo].[PostingMemberRemovalHistory]
    ([NoteSheetId])
    WHERE [NoteSheetId] IS NOT NULL;
GO
