SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.IdentityUserOrganizationAccess', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IdentityUserOrganizationAccess (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IdentityUserOrganizationAccess PRIMARY KEY,
        IdentityUserId NVARCHAR(450) NOT NULL,
        OrganizationId INT NOT NULL,
        InsertBy NVARCHAR(100) NULL,
        UpdateBy NVARCHAR(100) NULL,
        DateAdded DATETIMEOFFSET NOT NULL,
        DateUpdate DATETIMEOFFSET NOT NULL,
        CONSTRAINT FK_IUOA_User FOREIGN KEY (IdentityUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT FK_IUOA_Organization FOREIGN KEY (OrganizationId) REFERENCES dbo.MotherOrg(OrgId),
        CONSTRAINT UX_IUOA_User_Organization UNIQUE (IdentityUserId, OrganizationId)
    );
END;
GO
