-- Drop RecommenderIdsJson and CurrentApprovalStep from LeaveApplication (no recommender, single approver only)
-- Run this script if the table already has these columns and you want to remove them.

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'RecommenderIdsJson')
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] DROP COLUMN [RecommenderIdsJson];
    PRINT 'Column RecommenderIdsJson dropped.';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'CurrentApprovalStep')
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] DROP COLUMN [CurrentApprovalStep];
    PRINT 'Column CurrentApprovalStep dropped.';
END
GO
