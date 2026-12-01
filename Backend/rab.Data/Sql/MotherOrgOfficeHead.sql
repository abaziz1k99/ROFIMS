-- ============================================================
-- Mother Organization Office Head Setup
-- Header:  MotherOrgOfficeHead     (one head per row, per Mother Org)
-- Detail:  MotherOrgOfficeHeadUnit (the units that head presides over)
-- ============================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MotherOrgOfficeHead')
BEGIN
    CREATE TABLE [dbo].[MotherOrgOfficeHead](
        [OrgHeadId]     [int] IDENTITY(1,1) NOT NULL,
        [MotherOrgId]   [int] NOT NULL,                                       -- MotherOrg row with ParentOrg = NULL
        [HeadNameEN]    [varchar](200) NOT NULL,
        [HeadNameBN]    [nvarchar](255) NULL,
        [Status]        [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]     [varchar](100) NOT NULL,
        [CreatedDate]   [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate]    [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_MotherOrgOfficeHead] PRIMARY KEY CLUSTERED ([OrgHeadId] ASC),
        CONSTRAINT [FK_MotherOrgOfficeHead_MotherOrg]
            FOREIGN KEY ([MotherOrgId]) REFERENCES [dbo].[MotherOrg]([OrgId])
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MotherOrgOfficeHeadUnit')
BEGIN
    CREATE TABLE [dbo].[MotherOrgOfficeHeadUnit](
        [Id]         [int] IDENTITY(1,1) NOT NULL,
        [OrgHeadId]  [int] NOT NULL,
        [UnitOrgId]  [int] NOT NULL,                                          -- MotherOrg row with ParentOrg != NULL
        CONSTRAINT [PK_MotherOrgOfficeHeadUnit] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_MotherOrgOfficeHeadUnit_Head]
            FOREIGN KEY ([OrgHeadId])
            REFERENCES [dbo].[MotherOrgOfficeHead]([OrgHeadId])
            ON DELETE CASCADE,
        -- FK to the unit is NO ACTION (default) to avoid multiple cascade paths on MotherOrg.
        CONSTRAINT [FK_MotherOrgOfficeHeadUnit_Unit]
            FOREIGN KEY ([UnitOrgId])
            REFERENCES [dbo].[MotherOrg]([OrgId])
    );

    CREATE NONCLUSTERED INDEX [IX_MotherOrgOfficeHeadUnit_OrgHeadId]
        ON [dbo].[MotherOrgOfficeHeadUnit]([OrgHeadId]);
END
GO
