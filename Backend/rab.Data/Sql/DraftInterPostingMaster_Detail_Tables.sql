-- Create DraftInterPostingMaster and DraftInterPostingDetail (Inter Posting)
-- Run against the same database used by ROFIMS

-- 1. Create DraftInterPostingMaster
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftInterPostingMaster')
BEGIN
    CREATE TABLE [dbo].[DraftInterPostingMaster] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [DraftInterPostingNo] NVARCHAR(50) NOT NULL,
        [DraftInterPostingDate] DATE NOT NULL,
        [DraftInterPostingStatus] NVARCHAR(30) NULL,
        [CreatedBy] NVARCHAR(100) NOT NULL,
        [CreatedDate] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy] NVARCHAR(100) NULL,
        [Lastupdate] DATETIMEOFFSET NULL,
        CONSTRAINT [PK_DraftInterPostingMaster] PRIMARY KEY CLUSTERED ([Id])
    );
END
GO

-- 2. Create DraftInterPostingDetail
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftInterPostingDetail')
BEGIN
    CREATE TABLE [dbo].[DraftInterPostingDetail] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [DraftInterPostingMasterId] INT NOT NULL,
        [EmployeeId] INT NOT NULL,
        [TransferRabUnitId] INT NULL,
        [Remarks] NVARCHAR(500) NULL,
        [IsSendingNotesheetStatus] NVARCHAR(30) NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [CreatedDate] DATETIMEOFFSET NULL DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT [PK_DraftInterPostingDetail] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_DraftInterPostingDetail_DraftInterPostingMaster] FOREIGN KEY ([DraftInterPostingMasterId])
            REFERENCES [dbo].[DraftInterPostingMaster]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_DraftInterPostingDetail_DraftInterPostingMasterId] ON [dbo].[DraftInterPostingDetail]([DraftInterPostingMasterId]);
    CREATE INDEX [IX_DraftInterPostingDetail_EmployeeId] ON [dbo].[DraftInterPostingDetail]([EmployeeId]);
END
GO
