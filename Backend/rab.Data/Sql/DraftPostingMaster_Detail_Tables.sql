-- Alter EmployeeInfo: add IsSendingNotesheetStatus
-- Create DraftPostingMaster and DraftPostingDetail (Add Draft New Posting)
-- Run against the same database used by ROFIMS

-- 1. Alter EmployeeInfo
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[EmployeeInfo]') AND name = 'IsSendingNotesheetStatus'
)
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [IsSendingNotesheetStatus] NVARCHAR(30) NULL;
END
GO

-- 2. Create DraftPostingMaster
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingMaster')
BEGIN
    CREATE TABLE [dbo].[DraftPostingMaster] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [DraftPostingNo] NVARCHAR(50) NOT NULL,
        [DraftPostingDate] DATE NOT NULL,
        [DraftPostingStatus] NVARCHAR(30) NULL,
        [CreatedBy] NVARCHAR(100) NOT NULL,
        [CreatedDate] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy] NVARCHAR(100) NULL,
        [Lastupdate] DATETIMEOFFSET NULL,
        CONSTRAINT [PK_DraftPostingMaster] PRIMARY KEY CLUSTERED ([Id])
    );
END
GO

-- 3. Create DraftPostingDetail
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingDetail')
BEGIN
    CREATE TABLE [dbo].[DraftPostingDetail] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [DraftPostingMasterId] INT NOT NULL,
        [EmployeeId] INT NOT NULL,
        [MotherOrganization] NVARCHAR(200) NULL,
        [ServiceId] NVARCHAR(50) NULL,
        [Rank] NVARCHAR(100) NULL,
        [Corps] NVARCHAR(100) NULL,
        [Trade] NVARCHAR(100) NULL,
        [Name] NVARCHAR(200) NULL,
        [MotherUnit] NVARCHAR(200) NULL,
        [RabJoingdate] DATE NULL,
        [IsSendingNotesheetStatus] NVARCHAR(30) NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [CreatedDate] DATETIMEOFFSET NULL DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT [PK_DraftPostingDetail] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_DraftPostingDetail_DraftPostingMaster] FOREIGN KEY ([DraftPostingMasterId])
            REFERENCES [dbo].[DraftPostingMaster]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_DraftPostingDetail_DraftPostingMasterId] ON [dbo].[DraftPostingDetail]([DraftPostingMasterId]);
    CREATE INDEX [IX_DraftPostingDetail_EmployeeId] ON [dbo].[DraftPostingDetail]([EmployeeId]);
END
GO
