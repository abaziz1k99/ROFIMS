-- Adds 3 JSON snapshot columns to LeaveApplication.
-- Each holds NULL on rows created before this change; the preview/leave-card render falls back to
-- live employee lookup when a snapshot is missing. Going forward, these freeze the volatile profile
-- attributes (rank, RABUnit, corps, appointment, decoration, profQual) for every actor on the row.
--   ActorsSnapshotJson         -> { applicant: {...}, appliedBy: {...}, reliever: {...} | null }
--   RecommendersSnapshotJson   -> [ { sequenceNo, employeeId, ...6 ids }, ... ]  (one entry per recommender row)
--   FinalApproverSnapshotJson  -> { ...6 ids }
-- Idempotent: safe to re-run; only adds columns that don't already exist.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'ActorsSnapshotJson')
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ADD [ActorsSnapshotJson] NVARCHAR(MAX) NULL;
    PRINT 'Column ActorsSnapshotJson added.';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'RecommendersSnapshotJson')
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ADD [RecommendersSnapshotJson] NVARCHAR(MAX) NULL;
    PRINT 'Column RecommendersSnapshotJson added.';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.LeaveApplication') AND name = 'FinalApproverSnapshotJson')
BEGIN
    ALTER TABLE [dbo].[LeaveApplication] ADD [FinalApproverSnapshotJson] NVARCHAR(MAX) NULL;
    PRINT 'Column FinalApproverSnapshotJson added.';
END
GO
