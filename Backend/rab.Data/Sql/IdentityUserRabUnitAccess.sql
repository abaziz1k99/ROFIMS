-- Per-user RAB Unit access list. Empty set for a user = no RAB-Unit-scoped data.
-- Mirrors IdentityUserMemberTypeAccess. RabUnitId references CommonCode.CodeId rows where CodeType = 'RabUnit'.
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'IdentityUserRabUnitAccess')
BEGIN
    CREATE TABLE dbo.IdentityUserRabUnitAccess
    (
        Id              INT             IDENTITY(1,1) NOT NULL,
        IdentityUserId  NVARCHAR(450)   NOT NULL,
        RabUnitId       INT             NOT NULL,
        InsertBy        NVARCHAR(100)   NULL,
        UpdateBy        NVARCHAR(100)   NULL,
        DateAdded       DATETIMEOFFSET  NOT NULL CONSTRAINT DF_IURUA_DateAdded  DEFAULT (SYSDATETIMEOFFSET()),
        DateUpdate      DATETIMEOFFSET  NOT NULL CONSTRAINT DF_IURUA_DateUpdate DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT PK_IdentityUserRabUnitAccess PRIMARY KEY (Id),
        CONSTRAINT FK_IURUA_CommonCode FOREIGN KEY (RabUnitId) REFERENCES dbo.CommonCode(CodeId)
    );

    CREATE UNIQUE INDEX UX_IURUA_User_Unit ON dbo.IdentityUserRabUnitAccess (IdentityUserId, RabUnitId);
    CREATE INDEX IX_IURUA_User ON dbo.IdentityUserRabUnitAccess (IdentityUserId);
END;
GO
