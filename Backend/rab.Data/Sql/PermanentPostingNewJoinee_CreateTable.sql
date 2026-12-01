-- ============================================================
-- Table: PermanentPostingMORecord
-- Feature: Permanent Posting (Mother Organization) Change
-- Holds: Posted-Out person details + transaction header
-- Created: 2026-04-24
-- ============================================================

CREATE TABLE PermanentPostingMORecord (
    Id                          INT IDENTITY(1,1) PRIMARY KEY,
    RecordNo                    NVARCHAR(50)      NULL,

    -- Posted Out Person (nullable — New Joinee can be saved independently)
    PostedOutEmployeeId         INT               NULL,
    PostingUnitId               INT               NULL,
    PostingOrderNo              NVARCHAR(100)     NULL,
    PostingOrderDate            DATE              NULL,
    PossibleReleaseDate         DATE              NULL,
    IsReliever                  BIT               NULL,
    RelieverNotGivenReason      NVARCHAR(500)     NULL,
    RelieverEmployeeId          INT               NULL,

    -- Officer Only
    NoteSheetClearance          BIT               NULL,
    NSClearanceDate             DATE              NULL,
    ClearanceGiven              BIT               NULL,
    ClearanceGivenDate          DATE              NULL,

    PostingOrderFilesReferences NVARCHAR(MAX)     NULL,

    -- Status & Audit
    Status                      NVARCHAR(30)      NOT NULL DEFAULT 'Draft',
    CreatedBy                   NVARCHAR(100)     NOT NULL,
    CreatedDate                 DATETIMEOFFSET    NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    LastUpdatedBy               NVARCHAR(100)     NOT NULL,
    Lastupdate                  DATETIMEOFFSET    NULL
);

-- ── Migration: make posted-out columns nullable ────────────────
-- Run once on existing DB (columns were originally NOT NULL)
ALTER TABLE PermanentPostingMORecord ALTER COLUMN PostedOutEmployeeId INT NULL;
ALTER TABLE PermanentPostingMORecord ALTER COLUMN PostingOrderDate     DATE NULL;
ALTER TABLE PermanentPostingMORecord ALTER COLUMN IsReliever           BIT NULL;

-- ── Migration: add IsFinalPostedOut column ─────────────────────
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'PermanentPostingMORecord') AND name = 'IsFinalPostedOut')
BEGIN
    ALTER TABLE PermanentPostingMORecord ADD IsFinalPostedOut BIT NOT NULL DEFAULT 0;
END
