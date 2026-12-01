-- Add return-tracking columns to MovementInfo (for Temporary movement returns).
IF COL_LENGTH('dbo.MovementInfo', 'ReturnDate') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [ReturnDate] [date] NULL;
END
GO

IF COL_LENGTH('dbo.MovementInfo', 'ReturnDetails') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [ReturnDetails] [nvarchar](max) NULL;
END
GO

IF COL_LENGTH('dbo.MovementInfo', 'ReturnRemark') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [ReturnRemark] [nvarchar](max) NULL;
END
GO

IF COL_LENGTH('dbo.MovementInfo', 'ReturnFiles') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementInfo] ADD [ReturnFiles] [nvarchar](max) NULL;
END
GO
