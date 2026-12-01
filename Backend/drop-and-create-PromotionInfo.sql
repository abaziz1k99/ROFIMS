-- Drop and recreate [dbo].[PromotionInfo]
-- Run against database: ROFIMS
-- WARNING: This deletes all data in PromotionInfo.

USE [ROFIMS]
GO

-- Drop foreign key constraints first
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PromotionInfo_CommonCode')
BEGIN
    ALTER TABLE [dbo].[PromotionInfo] DROP CONSTRAINT [FK_PromotionInfo_CommonCode];
END
GO

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PromotionInfo_CommonCode1')
BEGIN
    ALTER TABLE [dbo].[PromotionInfo] DROP CONSTRAINT [FK_PromotionInfo_CommonCode1];
END
GO

-- Drop the table
IF OBJECT_ID(N'[dbo].[PromotionInfo]', 'U') IS NOT NULL
    DROP TABLE [dbo].[PromotionInfo];
GO

-- Create the table
CREATE TABLE [dbo].[PromotionInfo](
    [EmployeeID]           [int] NOT NULL,
    [PromotionID]          [int] IDENTITY(1,1) NOT NULL,
    [PreviousRank]         [int] NULL,
    [PromotedRank]         [int] NULL,
    [PromotedDate]         [date] NULL,
    [Auth]                 [varchar](50) NULL,
    [Remarks]              [nvarchar](450) NULL,
    [ProbationaryPeriod]   [nvarchar](255) NULL,
    [FromDate]             [date] NULL,
    [ToDate]              [date] NULL,
    [IsActive]             [bit] NOT NULL,
    [CreatedBy]            [varchar](100) NOT NULL,
    [CreatedDate]          [datetimeoffset](7) NOT NULL,
    [LastUpdatedBy]       [varchar](100) NOT NULL,
    [Lastupdate]           [datetimeoffset](7) NOT NULL,
    CONSTRAINT [PK_PromotionInfo] PRIMARY KEY CLUSTERED ([EmployeeID] ASC, [PromotionID] ASC)
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Defaults
ALTER TABLE [dbo].[PromotionInfo] ADD CONSTRAINT [DF_PromotionInfo_IsActive] DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[PromotionInfo] ADD CONSTRAINT [DF_PromotionInfo_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[PromotionInfo] ADD CONSTRAINT [DF_PromotionInfo_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

-- Foreign keys
ALTER TABLE [dbo].[PromotionInfo] WITH CHECK ADD CONSTRAINT [FK_PromotionInfo_CommonCode] FOREIGN KEY([PreviousRank])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[PromotionInfo] CHECK CONSTRAINT [FK_PromotionInfo_CommonCode]
GO

ALTER TABLE [dbo].[PromotionInfo] WITH CHECK ADD CONSTRAINT [FK_PromotionInfo_CommonCode1] FOREIGN KEY([PromotedRank])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[PromotionInfo] CHECK CONSTRAINT [FK_PromotionInfo_CommonCode1]
GO
