-- ============================================================================
-- CorpsOffice + CorpsOfficeAssignedCorps + CorpsOfficeAssignedMemberType
-- (master with two detail tables)
--
-- Corps Office Setup: an office under a Mother Organization, with an authorized
-- strength (Authorization), bilingual office names, a set of assigned Corps, and
-- a set of assigned Member Types.
--   Each assigned corps       references CommonCode.CodeId, CodeType = 'Corps'.
--   Each assigned member type references CommonCode.CodeId, CodeType = 'EmployeeType'.
--
-- NOTE: "Authorization" is a T-SQL reserved keyword, so it is always bracketed.
-- Safe to re-run: drops the detail tables first, then the master.
-- ============================================================================

IF OBJECT_ID('dbo.CorpsOfficeAssignedMemberType', 'U') IS NOT NULL DROP TABLE dbo.CorpsOfficeAssignedMemberType;
IF OBJECT_ID('dbo.CorpsOfficeAssignedCorps', 'U') IS NOT NULL DROP TABLE dbo.CorpsOfficeAssignedCorps;
IF OBJECT_ID('dbo.CorpsOffice', 'U') IS NOT NULL DROP TABLE dbo.CorpsOffice;
GO

CREATE TABLE dbo.CorpsOffice
(
    CorpsOfficeId   INT IDENTITY(1,1) NOT NULL,
    OrgId           INT               NOT NULL,
    [Authorization] INT               NOT NULL,
    OfficeNameEN    NVARCHAR(200)     NOT NULL,
    OfficeNameBN    NVARCHAR(200)     NOT NULL,
    Status          BIT               NOT NULL CONSTRAINT DF_CorpsOffice_Status DEFAULT (1),
    CreatedBy       VARCHAR(100)      NOT NULL,
    CreatedDate     DATETIMEOFFSET    NOT NULL CONSTRAINT DF_CorpsOffice_CreatedDate DEFAULT (SYSDATETIMEOFFSET()),
    LastUpdatedBy   VARCHAR(100)      NOT NULL,
    Lastupdate      DATETIMEOFFSET    NOT NULL CONSTRAINT DF_CorpsOffice_Lastupdate DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT PK_CorpsOffice PRIMARY KEY CLUSTERED (CorpsOfficeId),
    CONSTRAINT FK_CorpsOffice_MotherOrg FOREIGN KEY (OrgId) REFERENCES dbo.MotherOrg (OrgId)
);
GO

CREATE INDEX IX_CorpsOffice_OrgId ON dbo.CorpsOffice (OrgId);
GO

CREATE TABLE dbo.CorpsOfficeAssignedCorps
(
    DetailId        INT IDENTITY(1,1) NOT NULL,
    CorpsOfficeId   INT               NOT NULL,
    CorpsCodeId     INT               NOT NULL,   -- CommonCode.CodeId, CodeType = 'Corps'
    CONSTRAINT PK_CorpsOfficeAssignedCorps PRIMARY KEY CLUSTERED (DetailId),
    CONSTRAINT FK_CorpsOfficeAssignedCorps_Office FOREIGN KEY (CorpsOfficeId)
        REFERENCES dbo.CorpsOffice (CorpsOfficeId) ON DELETE CASCADE
);
GO

CREATE INDEX IX_CorpsOfficeAssignedCorps_CorpsOfficeId ON dbo.CorpsOfficeAssignedCorps (CorpsOfficeId);
GO
CREATE UNIQUE INDEX UX_CorpsOfficeAssignedCorps ON dbo.CorpsOfficeAssignedCorps (CorpsOfficeId, CorpsCodeId);
GO

CREATE TABLE dbo.CorpsOfficeAssignedMemberType
(
    DetailId        INT IDENTITY(1,1) NOT NULL,
    CorpsOfficeId   INT               NOT NULL,
    MemberTypeId    INT               NOT NULL,   -- CommonCode.CodeId, CodeType = 'EmployeeType'
    CONSTRAINT PK_CorpsOfficeAssignedMemberType PRIMARY KEY CLUSTERED (DetailId),
    CONSTRAINT FK_CorpsOfficeAssignedMemberType_Office FOREIGN KEY (CorpsOfficeId)
        REFERENCES dbo.CorpsOffice (CorpsOfficeId) ON DELETE CASCADE
);
GO

CREATE INDEX IX_CorpsOfficeAssignedMemberType_CorpsOfficeId ON dbo.CorpsOfficeAssignedMemberType (CorpsOfficeId);
GO
CREATE UNIQUE INDEX UX_CorpsOfficeAssignedMemberType ON dbo.CorpsOfficeAssignedMemberType (CorpsOfficeId, MemberTypeId);
GO
