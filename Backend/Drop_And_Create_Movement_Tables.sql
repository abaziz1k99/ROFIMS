-- ============================================================================
-- ROFIMS — Drop & create ALL Movement-related tables.
-- ----------------------------------------------------------------------------
-- STOP: fresh-install / rebuild script only. Do NOT run this on a database that
-- already has movement data — it DROPS the tables. On an existing database it
-- also fails part-way (MovementInfo is referenced by a FOREIGN KEY), leaving
-- the batch aborted.
--
-- To pick up a schema change on an existing database, run the matching delta in
-- rab.Api/Migrations/ instead. For the RAB-unit-wise letter numbering +
-- telephone number, that is:
--   rab.Api/Migrations/Add_MovementLetterNumberConfig_RABUnitId_TelephoneNo.sql
--
-- WARNING: This DROPS data in the affected tables. Make a backup first.
--
-- Tables in scope:
--   1. MovementInfo                 - the movement record (per letter)
--   2. MovementLetterNumberConfig   - per-(RAB unit, MoveOrderType) letter number sequence
--
-- Enums (stored as int):
--   MovementType       1 = Permanent, 2 = Temporary
--   MoveOrderType      1 = CC, 2 = MO, 3 = Article 47 (Handover),
--                      4 = Article 47 (Takeover)
-- ============================================================================

BEGIN TRANSACTION;

----------------------------------------------------------------------
-- 1. Drop existing tables (in dependency order)
----------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MovementInfo')
BEGIN
    PRINT 'Dropping MovementInfo …';
    DROP TABLE dbo.MovementInfo;
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MovementLetterNumberConfig')
BEGIN
    PRINT 'Dropping MovementLetterNumberConfig …';
    DROP TABLE dbo.MovementLetterNumberConfig;
END

COMMIT;
GO


----------------------------------------------------------------------
-- 2. Create MovementLetterNumberConfig
--    One row per (RAB unit, MoveOrderType) — drives auto-generated
--    LetterNo on MovementInfo insert. RABUnitId NULL = global fallback.
----------------------------------------------------------------------
CREATE TABLE dbo.MovementLetterNumberConfig
(
    ConfigId              INT IDENTITY(1,1)    NOT NULL,
    RABUnitId             INT                  NULL,                 -- CommonCode.CodeId (CodeType = 'RabUnit'); NULL = global fallback
    MoveOrderType         INT                  NOT NULL,             -- enum
    Prefix                NVARCHAR(50)         NULL,
    PrefixBN              NVARCHAR(100)        NULL,
    StartNumber           INT                  NOT NULL,
    NumberPadding         INT                  NOT NULL CONSTRAINT DF_MovementLetterNumberConfig_NumberPadding       DEFAULT (0), -- zero-pad width from how StartNumber was typed ("001" → 3)
    CurrentNumber         INT                  NOT NULL,
    CurrentYear           INT                  NOT NULL,
    CurrentMonth          INT                  NOT NULL,
    IncludeDateInNumber   BIT                  NOT NULL CONSTRAINT DF_MovementLetterNumberConfig_IncludeDateInNumber DEFAULT (0),
    TelephoneNo           NVARCHAR(50)         NULL,                 -- unit contact number printed on the letter
    [Status]              BIT                  NOT NULL CONSTRAINT DF_MovementLetterNumberConfig_Status              DEFAULT (1),
    CreatedBy             VARCHAR(100)         NOT NULL,
    CreatedDate           DATETIMEOFFSET(7)    NOT NULL CONSTRAINT DF_MovementLetterNumberConfig_CreatedDate         DEFAULT SYSDATETIMEOFFSET(),
    LastUpdatedBy         VARCHAR(100)         NOT NULL,
    Lastupdate            DATETIMEOFFSET(7)    NOT NULL CONSTRAINT DF_MovementLetterNumberConfig_Lastupdate          DEFAULT SYSDATETIMEOFFSET(),
    CONSTRAINT PK_MovementLetterNumberConfig                     PRIMARY KEY CLUSTERED (ConfigId ASC),
    -- NULLs compare equal in a SQL Server unique index, so at most one
    -- global (RABUnitId IS NULL) row can exist per MoveOrderType.
    CONSTRAINT UQ_MovementLetterNumberConfig_Unit_MoveOrderType   UNIQUE (RABUnitId, MoveOrderType)
);
GO


----------------------------------------------------------------------
-- 3. Create MovementInfo
----------------------------------------------------------------------
CREATE TABLE dbo.MovementInfo
(
    MovementId            INT IDENTITY(1,1)    NOT NULL,
    LetterNo              NVARCHAR(100)        NULL,                 -- auto-generated from MovementLetterNumberConfig
    PublicToken           VARCHAR(64)          NULL,                 -- opaque URL token for QR (set on insert)
    LetterDate            DATE                 NULL,
    EmployeeIds           NVARCHAR(MAX)        NOT NULL,             -- JSON array of EmployeeIds
    FinalApproverIds      NVARCHAR(MAX)        NULL,                 -- JSON array of Final Approver EmployeeIds (optional)
    LetterRecipients      NVARCHAR(MAX)        NULL,                 -- JSON array of recipient label strings (Article 47 / MO)
    MovementType          INT                  NOT NULL,             -- enum: Permanent | Temporary
    MoveOrderType         INT                  NOT NULL,             -- enum: CC | MO | Article 47 (Handover) | Article 47 (Takeover)
    MovementReasonId      INT                  NULL,                 -- FK → CommonCode (codeType='MovementReason')
    CurrentUnitId         INT                  NULL,
    DestinedMotherUnitId  INT                  NULL,
    DestinedRABUnitId     INT                  NULL,
    DateOfRelease         DATE                 NULL,
    DateOfReduce          DATE                 NULL,
    TakeoverDate          DATE                 NULL,
    HandoverDate          DATE                 NULL,
    TakeoverPersonEmpId   INT                  NULL,
    -- CC-only fields
    ReleaseTime           NVARCHAR(20)         NULL,                 -- free-form time (e.g. '09:30')
    Vehicle               INT                  NULL,                 -- enum: 1 = সরকারী যানবাহন, 2 = বেসরকারী যানবাহন
    IsJoiningLeave        BIT                  NOT NULL CONSTRAINT DF_MovementInfo_IsJoiningLeave DEFAULT (0),
    JoiningLeaveFrom      DATE                 NULL,
    JoiningLeaveTo        DATE                 NULL,
    -- MO-only sample fields
    LastRationCertificate NVARCHAR(255)        NULL,
    PayAndAllowance       NVARCHAR(255)        NULL,
    RailwayWarrant        NVARCHAR(255)        NULL,
    [Auth]                NVARCHAR(MAX)        NULL,                 -- rich text (Quill HTML)
    DetailsInformation    NVARCHAR(MAX)        NULL,                 -- rich text
    Remarks               NVARCHAR(MAX)        NULL,                 -- rich text
    FilesReferences       NVARCHAR(MAX)        NULL,                 -- JSON array of { fileId, fileName }
    [Status]              BIT                  NOT NULL CONSTRAINT DF_MovementInfo_Status      DEFAULT (1),
    CreatedBy             VARCHAR(100)         NOT NULL,
    CreatedDate           DATETIMEOFFSET(7)    NOT NULL CONSTRAINT DF_MovementInfo_CreatedDate DEFAULT SYSDATETIMEOFFSET(),
    LastUpdatedBy         VARCHAR(100)         NULL,
    Lastupdate            DATETIMEOFFSET(7)    NULL     CONSTRAINT DF_MovementInfo_Lastupdate  DEFAULT SYSDATETIMEOFFSET(),
    CONSTRAINT PK_MovementInfo PRIMARY KEY CLUSTERED (MovementId ASC)
);
GO


----------------------------------------------------------------------
-- 4. Indexes on lookup columns
----------------------------------------------------------------------
CREATE UNIQUE INDEX UX_MovementInfo_PublicToken    ON dbo.MovementInfo(PublicToken) WHERE PublicToken IS NOT NULL;
CREATE INDEX IX_MovementInfo_CurrentUnitId         ON dbo.MovementInfo(CurrentUnitId);
CREATE INDEX IX_MovementInfo_DestinedMotherUnitId  ON dbo.MovementInfo(DestinedMotherUnitId);
CREATE INDEX IX_MovementInfo_DestinedRABUnitId     ON dbo.MovementInfo(DestinedRABUnitId);
CREATE INDEX IX_MovementInfo_TakeoverPersonEmpId   ON dbo.MovementInfo(TakeoverPersonEmpId);
CREATE INDEX IX_MovementInfo_MoveOrderType         ON dbo.MovementInfo(MoveOrderType);
CREATE INDEX IX_MovementInfo_MovementType          ON dbo.MovementInfo(MovementType);
CREATE INDEX IX_MovementInfo_LetterDate            ON dbo.MovementInfo(LetterDate);
GO


----------------------------------------------------------------------
-- 5. Verify
----------------------------------------------------------------------
SELECT t.name        AS TableName,
       p.rows        AS [RowCount],
       o.create_date AS CreatedAt
FROM   sys.tables      t
JOIN   sys.partitions  p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
JOIN   sys.objects     o ON o.object_id = t.object_id
WHERE  t.name IN ('MovementInfo', 'MovementLetterNumberConfig')
ORDER BY t.name;

SELECT '✓ Movement tables ready' AS Status;
GO
