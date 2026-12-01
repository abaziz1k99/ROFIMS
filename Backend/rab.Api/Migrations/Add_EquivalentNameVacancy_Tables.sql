-- EquivalentNameVacancyDistribution / EquivalentNameVacancyLock
-- Backing tables for the "Equivalent Name Man Power Setup" grid
-- (basic-setup/equivalent-name-vacancy). Mirrors the MotherOrgRank vacancy
-- tables but keys the column axis on EquivalentNameId (a global CommonCode of
-- type 'EquivalentName') instead of MotherOrgRankId.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EquivalentNameVacancyDistribution')
BEGIN
    CREATE TABLE [dbo].[EquivalentNameVacancyDistribution] (
        [Id]                INT IDENTITY(1,1) NOT NULL,
        [OrgId]             INT NOT NULL,
        [EquivalentNameId]  INT NOT NULL,
        [RABCodeId]         INT NOT NULL,
        [Quantity]          INT NOT NULL DEFAULT (0),

        -- Audit
        [CreatedBy]         VARCHAR(100) NOT NULL DEFAULT ('System'),
        [CreatedDate]       DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]     VARCHAR(100) NOT NULL DEFAULT ('System'),
        [Lastupdate]        DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),

        CONSTRAINT [PK_EquivalentNameVacancyDistribution] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE UNIQUE INDEX [IX_EquivalentNameVacancyDistribution_Org_Eqv_Rab]
        ON [dbo].[EquivalentNameVacancyDistribution]([OrgId], [EquivalentNameId], [RABCodeId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EquivalentNameVacancyLock')
BEGIN
    CREATE TABLE [dbo].[EquivalentNameVacancyLock] (
        [Id]                INT IDENTITY(1,1) NOT NULL,
        [OrgId]             INT NOT NULL,
        [RABCodeId]         INT NOT NULL,
        [IsLocked]          BIT NOT NULL DEFAULT (0),

        -- Audit
        [CreatedBy]         VARCHAR(100) NOT NULL DEFAULT ('System'),
        [CreatedDate]       DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]     VARCHAR(100) NOT NULL DEFAULT ('System'),
        [Lastupdate]        DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),

        CONSTRAINT [PK_EquivalentNameVacancyLock] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE UNIQUE INDEX [IX_EquivalentNameVacancyLock_Org_Rab]
        ON [dbo].[EquivalentNameVacancyLock]([OrgId], [RABCodeId]);
END
GO
