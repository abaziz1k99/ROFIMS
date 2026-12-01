-- Drop and recreate [dbo].[MOServHistory]
-- Run against database: ROFIMS
-- WARNING: This deletes all data in MOServHistory.

USE [ROFIMS]
GO

-- Drop foreign key constraints first
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOServHistory_CommonCode')
BEGIN
    ALTER TABLE [dbo].[MOServHistory] DROP CONSTRAINT [FK_MOServHistory_CommonCode];
END
GO

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOServHistory_MotherOrg')
BEGIN
    ALTER TABLE [dbo].[MOServHistory] DROP CONSTRAINT [FK_MOServHistory_MotherOrg];
END
GO

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOServHistory_MotherOrg_OrgUnit')
BEGIN
    ALTER TABLE [dbo].[MOServHistory] DROP CONSTRAINT [FK_MOServHistory_MotherOrg_OrgUnit];
END
GO

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOServHistory_EmployeeInfo')
BEGIN
    ALTER TABLE [dbo].[MOServHistory] DROP CONSTRAINT [FK_MOServHistory_EmployeeInfo];
END
GO

-- Drop the table
IF OBJECT_ID(N'[dbo].[MOServHistory]', 'U') IS NOT NULL
    DROP TABLE [dbo].[MOServHistory];
GO

-- Create the table
-- PK: ServHisID. Required: EmployeeID, Remarks, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate. Nullable: OrgId, OrgUnitId, LocationName, ServiceFrom, ServiceTo, Auth, Appointment.
CREATE TABLE [dbo].[MOServHistory](
    [ServHisID]       [int] IDENTITY(1,1) NOT NULL,
    [EmployeeID]      [int] NOT NULL,
    [OrgId]          [int]  NULL,
    [OrgUnitId]      [int]  NULL,
    [LocationName]   [nvarchar](255) NULL,
    [ServiceFrom]    [date]  NULL,
    [ServiceTo]      [date] NULL,
    [ServiceFromPrecision] [char](1) NULL,
    [ServiceToPrecision]   [char](1) NULL,
    [Auth]           [varchar](100) NULL,
    [Appointment]    [int] NULL,
    [Remarks]        [nvarchar](450) NOT NULL,
    [CreatedBy]      [varchar](100) NOT NULL,
    [CreatedDate]    [datetimeoffset](7) NOT NULL,
    [LastUpdatedBy]  [varchar](100) NOT NULL,
    [Lastupdate]     [datetimeoffset](7) NOT NULL,
    
    CONSTRAINT [PK_MOServHistory] PRIMARY KEY CLUSTERED ([ServHisID] ASC)
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
    CONSTRAINT [CK_MOServHistory_ServiceFromPrecision] CHECK ([ServiceFromPrecision] IS NULL OR [ServiceFromPrecision] IN ('D','M','Y')),
    CONSTRAINT [CK_MOServHistory_ServiceToPrecision] CHECK ([ServiceToPrecision] IS NULL OR [ServiceToPrecision] IN ('D','M','Y'))
) ON [PRIMARY]
GO

-- Defaults
ALTER TABLE [dbo].[MOServHistory] ADD CONSTRAINT [DF_MOServHistory_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[MOServHistory] ADD CONSTRAINT [DF_MOServHistory_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

-- Foreign keys
ALTER TABLE [dbo].[MOServHistory] WITH CHECK ADD CONSTRAINT [FK_MOServHistory_EmployeeInfo] FOREIGN KEY([EmployeeID])
REFERENCES [dbo].[EmployeeInfo] ([EmployeeID])
GO

ALTER TABLE [dbo].[MOServHistory] CHECK CONSTRAINT [FK_MOServHistory_EmployeeInfo]
GO

ALTER TABLE [dbo].[MOServHistory] WITH CHECK ADD CONSTRAINT [FK_MOServHistory_CommonCode] FOREIGN KEY([Appointment])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[MOServHistory] CHECK CONSTRAINT [FK_MOServHistory_CommonCode]
GO

ALTER TABLE [dbo].[MOServHistory] WITH CHECK ADD CONSTRAINT [FK_MOServHistory_MotherOrg] FOREIGN KEY([OrgId])
REFERENCES [dbo].[MotherOrg] ([OrgId])
GO

ALTER TABLE [dbo].[MOServHistory] CHECK CONSTRAINT [FK_MOServHistory_MotherOrg]
GO

ALTER TABLE [dbo].[MOServHistory] WITH CHECK ADD CONSTRAINT [FK_MOServHistory_MotherOrg_OrgUnit] FOREIGN KEY([OrgUnitId])
REFERENCES [dbo].[MotherOrg] ([OrgId])
GO

ALTER TABLE [dbo].[MOServHistory] CHECK CONSTRAINT [FK_MOServHistory_MotherOrg_OrgUnit]
GO
