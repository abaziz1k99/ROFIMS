-- Add Leave Avail columns to ExBdLeaveApplication
-- AvailStatus: 'Availed' | 'NotAvailed' | NULL (pending)
-- AvailStartDate: Actual start date when leave was availed
-- AvailEndDate: Actual end date when leave was availed

IF COL_LENGTH('dbo.ExBdLeaveApplication', 'AvailStatus') IS NULL
BEGIN
    ALTER TABLE [dbo].[ExBdLeaveApplication]
    ADD [AvailStatus] VARCHAR(20) NULL;
END
GO

IF COL_LENGTH('dbo.ExBdLeaveApplication', 'AvailStartDate') IS NULL
BEGIN
    ALTER TABLE [dbo].[ExBdLeaveApplication]
    ADD [AvailStartDate] DATE NULL;
END
GO

IF COL_LENGTH('dbo.ExBdLeaveApplication', 'AvailEndDate') IS NULL
BEGIN
    ALTER TABLE [dbo].[ExBdLeaveApplication]
    ADD [AvailEndDate] DATE NULL;
END
GO
