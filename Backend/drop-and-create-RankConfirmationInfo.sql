-- Drop and recreate [dbo].[RankConfirmationInfo] with RankConfirmId IDENTITY(1,1)
-- Run against database: ROFIMS
-- WARNING: This deletes all data in RankConfirmationInfo.

USE [ROFIMS]
GO

-- If the table has foreign keys, drop them first (e.g. FK from PresentRank to CommonCode).
-- Run: SELECT name FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'[dbo].[RankConfirmationInfo]');
-- Then: ALTER TABLE [dbo].[RankConfirmationInfo] DROP CONSTRAINT [FK_Name];

-- Drop the table
IF OBJECT_ID(N'[dbo].[RankConfirmationInfo]', 'U') IS NOT NULL
    DROP TABLE [dbo].[RankConfirmationInfo];
GO

-- Create the table with RankConfirmId IDENTITY
CREATE TABLE [dbo].[RankConfirmationInfo](
    [EmployeeId]         [int] NOT NULL,
    [RankConfirmId]      [int] IDENTITY(1,1) NOT NULL,
    [PresentRank]        [int] NULL,
    [StartDate]          [date] NULL,
    [EndDate]            [date] NULL,
    [RankConfirmDate]    [date] NULL,
    [Auth]               [varchar](50) NULL,
    [Remarks]            [nvarchar](450) NULL,
    [IsActive]           [bit] NOT NULL,
    [CreatedBy]          [varchar](100) NOT NULL,
    [CreatedDate]        [datetimeoffset](7) NOT NULL,
    [LastUpdatedBy]      [varchar](100) NOT NULL,
    [Lastupdate]         [datetimeoffset](7) NOT NULL,
    CONSTRAINT [PK_RankConfirmationInfo] PRIMARY KEY CLUSTERED ([EmployeeId] ASC, [RankConfirmId] ASC)
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Defaults
ALTER TABLE [dbo].[RankConfirmationInfo] ADD CONSTRAINT [DF_RankConfirmationInfo_IsActive] DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[RankConfirmationInfo] ADD CONSTRAINT [DF_RankConfirmationInfo_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[RankConfirmationInfo] ADD CONSTRAINT [DF_RankConfirmationInfo_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

-- Foreign key
ALTER TABLE [dbo].[RankConfirmationInfo] WITH CHECK ADD CONSTRAINT [FK_RankConfirmationInfo_CommonCode] FOREIGN KEY([PresentRank]) REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[RankConfirmationInfo] CHECK CONSTRAINT [FK_RankConfirmationInfo_CommonCode]
GO
