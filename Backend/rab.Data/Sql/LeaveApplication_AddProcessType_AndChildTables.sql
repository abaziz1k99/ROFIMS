-- Adds ProcessType column on LeaveApplication, relaxes LeaveTypeId/FromDate/ToDate to NULL,
-- and creates the 3 child tables: LeaveApplicationDetail, LeaveApplicationRecommender,
-- LeaveApplicationAttachment.

-- 1) Add ProcessType column to LeaveApplication (default 'automatic' for existing rows, then drop default).
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'ProcessType'
)
BEGIN
    ALTER TABLE [dbo].[LeaveApplication]
        ADD [ProcessType] NVARCHAR(20) NOT NULL
            CONSTRAINT [DF_LeaveApplication_ProcessType] DEFAULT ('automatic');

    ALTER TABLE [dbo].[LeaveApplication]
        DROP CONSTRAINT [DF_LeaveApplication_ProcessType];

    PRINT 'Column LeaveApplication.ProcessType added.';
END
ELSE
    PRINT 'Column LeaveApplication.ProcessType already exists.';
GO

-- 2) Relax LeaveTypeId / FromDate / ToDate on LeaveApplication so the parent row can summarize
--    a multi-row application. (The detail table now holds the per-row source of truth.)
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'LeaveTypeId' AND is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ALTER COLUMN [LeaveTypeId] INT NULL;
    PRINT 'Column LeaveApplication.LeaveTypeId is now nullable.';
END
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'FromDate' AND is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ALTER COLUMN [FromDate] DATE NULL;
    PRINT 'Column LeaveApplication.FromDate is now nullable.';
END
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'ToDate' AND is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ALTER COLUMN [ToDate] DATE NULL;
    PRINT 'Column LeaveApplication.ToDate is now nullable.';
END
GO

-- 3) LeaveApplicationDetail (per-row leave entries).
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LeaveApplicationDetail')
BEGIN
    CREATE TABLE [dbo].[LeaveApplicationDetail](
        [LeaveApplicationDetailId] [int] IDENTITY(1,1) NOT NULL,
        [LeaveApplicationId]       [int] NOT NULL,
        [LeaveTypeId]              [int] NOT NULL,
        [FromDate]                 [date] NOT NULL,
        [ToDate]                   [date] NOT NULL,
        [Days]                     [int] NOT NULL,
        [SequenceNo]               [int] NOT NULL,
        CONSTRAINT [PK_LeaveApplicationDetail] PRIMARY KEY CLUSTERED ([LeaveApplicationDetailId] ASC),
        CONSTRAINT [FK_LeaveApplicationDetail_LeaveApplication]
            FOREIGN KEY ([LeaveApplicationId])
            REFERENCES [dbo].[LeaveApplication]([LeaveApplicationId])
            ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_LeaveApplicationDetail_LeaveApplicationId]
        ON [dbo].[LeaveApplicationDetail]([LeaveApplicationId]);

    PRINT 'Table LeaveApplicationDetail created.';
END
ELSE
    PRINT 'Table LeaveApplicationDetail already exists.';
GO

-- 4) LeaveApplicationRecommender (recommender chain).
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LeaveApplicationRecommender')
BEGIN
    CREATE TABLE [dbo].[LeaveApplicationRecommender](
        [LeaveApplicationRecommenderId] [int] IDENTITY(1,1) NOT NULL,
        [LeaveApplicationId]            [int] NOT NULL,
        [EmployeeId]                    [int] NOT NULL,
        [SequenceNo]                    [int] NOT NULL,
        [Status]                        [int] NOT NULL,  -- 1=Pending, 2=Approved, 3=Declined
        [RemarkText]                    [nvarchar](450) NULL,
        [ActionedDate]                  [datetimeoffset](7) NULL,
        CONSTRAINT [PK_LeaveApplicationRecommender] PRIMARY KEY CLUSTERED ([LeaveApplicationRecommenderId] ASC),
        CONSTRAINT [FK_LeaveApplicationRecommender_LeaveApplication]
            FOREIGN KEY ([LeaveApplicationId])
            REFERENCES [dbo].[LeaveApplication]([LeaveApplicationId])
            ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_LeaveApplicationRecommender_LeaveApplicationId]
        ON [dbo].[LeaveApplicationRecommender]([LeaveApplicationId]);

    CREATE NONCLUSTERED INDEX [IX_LeaveApplicationRecommender_Employee_Status]
        ON [dbo].[LeaveApplicationRecommender]([EmployeeId], [Status]);

    PRINT 'Table LeaveApplicationRecommender created.';
END
ELSE
    PRINT 'Table LeaveApplicationRecommender already exists.';
GO

-- 5) LeaveApplicationAttachment (file uploads).
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LeaveApplicationAttachment')
BEGIN
    CREATE TABLE [dbo].[LeaveApplicationAttachment](
        [LeaveApplicationAttachmentId] [int] IDENTITY(1,1) NOT NULL,
        [LeaveApplicationId]           [int] NOT NULL,
        [FileId]                       [int] NOT NULL,
        CONSTRAINT [PK_LeaveApplicationAttachment] PRIMARY KEY CLUSTERED ([LeaveApplicationAttachmentId] ASC),
        CONSTRAINT [FK_LeaveApplicationAttachment_LeaveApplication]
            FOREIGN KEY ([LeaveApplicationId])
            REFERENCES [dbo].[LeaveApplication]([LeaveApplicationId])
            ON DELETE CASCADE,
        CONSTRAINT [FK_LeaveApplicationAttachment_FileInformation]
            FOREIGN KEY ([FileId])
            REFERENCES [dbo].[FileInformation]([FileID])
    );

    CREATE NONCLUSTERED INDEX [IX_LeaveApplicationAttachment_LeaveApplicationId]
        ON [dbo].[LeaveApplicationAttachment]([LeaveApplicationId]);

    PRINT 'Table LeaveApplicationAttachment created.';
END
ELSE
    PRINT 'Table LeaveApplicationAttachment already exists.';
GO
