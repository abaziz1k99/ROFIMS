-- MotherOrgRankVacancy: total vacancy per (Mother Org, Mother Org Rank)
IF OBJECT_ID('dbo.MotherOrgRankVacancy', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MotherOrgRankVacancy (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrgId INT NOT NULL,
        MotherOrgRankId INT NOT NULL,
        TotalVacancy INT NOT NULL,
        Status BIT NOT NULL CONSTRAINT DF_MotherOrgRankVacancy_Status DEFAULT 1,
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgRankVacancy_CreatedDate DEFAULT SYSDATETIMEOFFSET(),
        LastUpdatedBy NVARCHAR(100) NOT NULL,
        Lastupdate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgRankVacancy_Lastupdate DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT UQ_MotherOrgRankVacancy_OrgId_MotherOrgRankId UNIQUE (OrgId, MotherOrgRankId)
    );
END
GO

-- MotherOrgRankVacancyDistribution: distribution of vacancy to RAB Unit/Wing/Branch
IF OBJECT_ID('dbo.MotherOrgRankVacancyDistribution', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MotherOrgRankVacancyDistribution (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrgId INT NOT NULL,
        MotherOrgRankId INT NOT NULL,
        RABCodeId INT NOT NULL,
        Quantity INT NOT NULL,
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgRankVacancyDist_CreatedDate DEFAULT SYSDATETIMEOFFSET(),
        LastUpdatedBy NVARCHAR(100) NOT NULL,
        Lastupdate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgRankVacancyDist_Lastupdate DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT UQ_MotherOrgRankVacancyDistribution_OrgId_MotherOrgRankId_RABCodeId UNIQUE (OrgId, MotherOrgRankId, RABCodeId)
    );
END
GO

-- MotherOrgVacancyLock: per-office entry lock for the distribution-summary grid
IF OBJECT_ID('dbo.MotherOrgVacancyLock', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MotherOrgVacancyLock (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrgId INT NOT NULL,
        RABCodeId INT NOT NULL,
        IsLocked BIT NOT NULL CONSTRAINT DF_MotherOrgVacancyLock_IsLocked DEFAULT 0,
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgVacancyLock_CreatedDate DEFAULT SYSDATETIMEOFFSET(),
        LastUpdatedBy NVARCHAR(100) NOT NULL,
        Lastupdate DATETIMEOFFSET NOT NULL CONSTRAINT DF_MotherOrgVacancyLock_Lastupdate DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT UQ_MotherOrgVacancyLock_OrgId_RABCodeId UNIQUE (OrgId, RABCodeId)
    );
END
GO
