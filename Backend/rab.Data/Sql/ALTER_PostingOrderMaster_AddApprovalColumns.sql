-- Add approval columns to PostingOrderMaster
-- Run this script against the database to add the posting order approval feature columns.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderMaster') AND name = 'ApprovalEmployeeId')
BEGIN
    ALTER TABLE PostingOrderMaster ADD ApprovalEmployeeId INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderMaster') AND name = 'ApprovalStatus')
BEGIN
    ALTER TABLE PostingOrderMaster ADD ApprovalStatus NVARCHAR(20) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderMaster') AND name = 'ApprovalNote')
BEGIN
    ALTER TABLE PostingOrderMaster ADD ApprovalNote NVARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderMaster') AND name = 'CancelReason')
BEGIN
    ALTER TABLE PostingOrderMaster ADD CancelReason NVARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderMaster') AND name = 'ApprovalDate')
BEGIN
    ALTER TABLE PostingOrderMaster ADD ApprovalDate DATETIMEOFFSET NULL;
END
GO
