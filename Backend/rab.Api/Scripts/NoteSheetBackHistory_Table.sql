-- ============================================================
-- NoteSheet Back History Feature
-- Run this script to apply the required schema changes.
-- ============================================================

-- 1. New table: NoteSheetBackHistory
-- Stores a row for every "back" action on a note sheet.
-- ============================================================
CREATE TABLE [dbo].[NoteSheetBackHistory]
(
    [Id]                 INT              IDENTITY(1,1) NOT NULL,
    [NoteSheetId]        INT              NOT NULL,
    [BackedByEmployeeId] INT              NOT NULL,
    [BackedFromStatus]   NVARCHAR(50)     NOT NULL,   -- status BEFORE back (e.g. final_approval)
    [BackedToStatus]     NVARCHAR(50)     NOT NULL,   -- status AFTER  back (e.g. recommender)
    [BackReason]         NVARCHAR(MAX)    NULL,
    [BackedDate]         DATETIMEOFFSET(7) NOT NULL
        CONSTRAINT [DF_NoteSheetBackHistory_BackedDate] DEFAULT (sysdatetimeoffset()),
    [CreatedBy]          VARCHAR(100)     NOT NULL,

    CONSTRAINT [PK_NoteSheetBackHistory] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_NoteSheetBackHistory_NoteSheetInfo]
        FOREIGN KEY ([NoteSheetId]) REFERENCES [dbo].[NoteSheetInfo] ([NoteSheetId])
);
GO

-- 2. Add two new columns to NoteSheetInfo
--    IsCurrentlyBacked : quick flag; set 1 on back, reset 0 on approve/submit
--    LastBackRemark    : the most recent back reason for fast display in list view
-- ============================================================
ALTER TABLE [dbo].[NoteSheetInfo]
    ADD [IsCurrentlyBacked] BIT           NOT NULL
        CONSTRAINT [DF_NoteSheetInfo_IsCurrentlyBacked] DEFAULT (0),
        [LastBackRemark]    NVARCHAR(MAX) NULL;
GO
