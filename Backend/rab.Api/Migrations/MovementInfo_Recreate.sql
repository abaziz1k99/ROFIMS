-- Drop and recreate MovementInfo to match the new model.
-- Execute against the same database used by ROFIMS.

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'MovementInfo')
BEGIN
    DROP TABLE MovementInfo;
END
GO

CREATE TABLE MovementInfo (
    MovementId            INT IDENTITY(1,1) NOT NULL,
    LetterNo              NVARCHAR(100)     NULL,       -- generated from MovementLetterNumberConfig (per MoveOrderType)
    PublicToken           VARCHAR(64)       NULL,       -- opaque URL token for QR (set on insert)
    LetterDate            DATE              NULL,
    EmployeeIds           NVARCHAR(MAX)     NOT NULL,   -- JSON array of EmployeeIds (one or many)
    FinalApproverIds      NVARCHAR(MAX)     NULL,       -- JSON array of Final Approver EmployeeIds (optional)
    LetterRecipients      NVARCHAR(MAX)     NULL,       -- JSON array of letter recipient enum ints (Article 47 only)
    MovementType          INT               NOT NULL,   -- enum: Permanent | Temporary
    MoveOrderType         INT               NOT NULL,   -- enum: CC | MO | Article 47
    MovementReasonId      INT               NULL,
    CurrentUnitId         INT               NULL,
    DestinedMotherUnitId  INT               NULL,
    DestinedRABUnitId     INT               NULL,
    DateOfRelease         DATE              NULL,
    DateOfReduce          DATE              NULL,
    TakeoverDate          DATE              NULL,
    HandoverDate          DATE              NULL,
    TakeoverPersonEmpId   INT               NULL,
    ReleaseTime           NVARCHAR(20)      NULL,                 -- CC only — e.g. '09:30'
    Vehicle               INT               NULL,                 -- CC only enum: 1=Govt, 2=Non-Govt
    IsJoiningLeave        BIT               NOT NULL CONSTRAINT DF_MovementInfo_IsJoiningLeave DEFAULT (0),
    JoiningLeaveFrom      DATE              NULL,
    JoiningLeaveTo        DATE              NULL,
    LastRationCertificate NVARCHAR(255)     NULL,                 -- MO only
    PayAndAllowance       NVARCHAR(255)     NULL,                 -- MO only
    RailwayWarrant        NVARCHAR(255)     NULL,                 -- MO only
    Auth                  NVARCHAR(MAX)     NULL,
    DetailsInformation    NVARCHAR(MAX)     NULL,
    Remarks               NVARCHAR(MAX)     NULL,
    FilesReferences       NVARCHAR(MAX)     NULL,                 -- JSON [{ fileId, fileName }]
    Status                BIT               NOT NULL CONSTRAINT DF_MovementInfo_Status DEFAULT (1),
    CreatedBy             VARCHAR(100)      NOT NULL,
    CreatedDate           DATETIMEOFFSET    NOT NULL CONSTRAINT DF_MovementInfo_CreatedDate DEFAULT SYSDATETIMEOFFSET(),
    LastUpdatedBy         VARCHAR(100)      NULL,
    Lastupdate            DATETIMEOFFSET    NULL     CONSTRAINT DF_MovementInfo_Lastupdate  DEFAULT SYSDATETIMEOFFSET(),
    CONSTRAINT PK_MovementInfo PRIMARY KEY (MovementId)
);
GO

CREATE UNIQUE INDEX UX_MovementInfo_PublicToken   ON MovementInfo(PublicToken) WHERE PublicToken IS NOT NULL;
CREATE INDEX IX_MovementInfo_CurrentUnitId        ON MovementInfo(CurrentUnitId);
CREATE INDEX IX_MovementInfo_DestinedMotherUnitId ON MovementInfo(DestinedMotherUnitId);
CREATE INDEX IX_MovementInfo_DestinedRABUnitId    ON MovementInfo(DestinedRABUnitId);
CREATE INDEX IX_MovementInfo_TakeoverPersonEmpId  ON MovementInfo(TakeoverPersonEmpId);
GO
