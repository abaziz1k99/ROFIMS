-- ============================================================
-- Table: PermanentPostingJoineeDetail
-- Feature: Permanent Posting (Mother Organization) Change
-- Holds: New Joinee person details (child of PermanentPostingMORecord)
-- Created: 2026-04-24
-- ============================================================

CREATE TABLE PermanentPostingJoineeDetail (
    Id                          INT IDENTITY(1,1) PRIMARY KEY,
    PermanentPostingMORecordId      INT               NULL,   -- nullable: joinee can be saved without a posted-out record
    IsAddedInNewJoineeDataEntry     BIT               NOT NULL DEFAULT 0,

    -- New Joinee Person (no FK constraints on lookup columns)
    EmployeeId                  INT               NULL,
    PrefixId                    INT               NULL,
    MotherOrgId                 INT               NULL,
    MotherOrgUnitId             INT               NULL,
    MemberType                  INT               NULL,
    Rank                        INT               NULL,
    Corps                       INT               NULL,
    Trade                       INT               NULL,
    ServiceId                   NVARCHAR(20)      NULL,
    PreviousRabId               NVARCHAR(20)      NULL,
    NameBangla                  NVARCHAR(255)     NULL,
    JoiningOrderNo              NVARCHAR(100)     NULL,
    JoiningOrderDate            DATE              NULL,
    PossibleJoiningDate         DATE              NULL,
    JoiningOrderFilesReferences NVARCHAR(MAX)     NULL,

    -- Audit
    CreatedBy                   NVARCHAR(100)     NOT NULL,
    CreatedDate                 DATETIMEOFFSET    NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    LastUpdatedBy               NVARCHAR(100)     NOT NULL,
    Lastupdate                  DATETIMEOFFSET    NULL,

);

-- ── Migration: drop FK constraint + make column nullable ───────
-- Run once on existing DB
ALTER TABLE PermanentPostingJoineeDetail DROP CONSTRAINT FK_PermanentPostingJoineeDetail_MORecord;
ALTER TABLE PermanentPostingJoineeDetail ALTER COLUMN PermanentPostingMORecordId INT NULL;
ALTER TABLE PermanentPostingJoineeDetail ADD IsAddedInNewJoineeDataEntry BIT NOT NULL DEFAULT 0;
