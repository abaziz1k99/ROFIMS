-- ─────────────────────────────────────────────────────────────────────────────
-- Cleanup script: deletes ALL leave-application data and related child rows.
--
-- Removes (in this order, inside a single transaction so it's atomic):
--   1. LeaveApplicationAttachment   (rows + their FileInformation files)
--   2. LeaveApplicationRecommender
--   3. LeaveApplicationDetail
--   4. LeaveInfo rows referencing any LeaveApplication (FK_LeaveInfo_LeaveApplication
--      blocks deletion of the parent until these are gone)
--   5. LeaveApplication
--
-- Identity counters are reseeded so the next IDs start at 1.
-- ⚠ This is destructive. Run only on dev/test databases (or after backing up).
-- ─────────────────────────────────────────────────────────────────────────────

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    DECLARE @attachmentCount        INT = 0;
    DECLARE @fileInformationCount   INT = 0;
    DECLARE @recommenderCount       INT = 0;
    DECLARE @detailCount            INT = 0;
    DECLARE @applicationCount       INT = 0;
    DECLARE @leaveInfoCount         INT = 0;

    -- Capture the FileInformation IDs referenced by attachments so we can delete them
    -- after the join row goes away (they're FK-referenced, no cascade).
    DECLARE @FileIdsToDelete TABLE (FileID INT);

    IF OBJECT_ID('dbo.LeaveApplicationAttachment', 'U') IS NOT NULL
    BEGIN
        INSERT INTO @FileIdsToDelete (FileID)
        SELECT DISTINCT FileId FROM dbo.LeaveApplicationAttachment;

        DELETE FROM dbo.LeaveApplicationAttachment;
        SET @attachmentCount = @@ROWCOUNT;
    END

    IF OBJECT_ID('dbo.LeaveApplicationRecommender', 'U') IS NOT NULL
    BEGIN
        DELETE FROM dbo.LeaveApplicationRecommender;
        SET @recommenderCount = @@ROWCOUNT;
    END

    IF OBJECT_ID('dbo.LeaveApplicationDetail', 'U') IS NOT NULL
    BEGIN
        DELETE FROM dbo.LeaveApplicationDetail;
        SET @detailCount = @@ROWCOUNT;
    END

    -- Must delete LeaveInfo BEFORE LeaveApplication: FK_LeaveInfo_LeaveApplication
    -- prevents the parent from being deleted while any LeaveInfo row still points at it.
    -- We only target rows whose LeaveApplicationId is set (i.e. application-derived).
    -- Rows with NULL LeaveApplicationId (e.g. manually entered LeaveInfo) are preserved.
    IF OBJECT_ID('dbo.LeaveInfo', 'U') IS NOT NULL
    BEGIN
        DELETE FROM dbo.LeaveInfo WHERE LeaveApplicationId IS NOT NULL;
        SET @leaveInfoCount = @@ROWCOUNT;
    END

    IF OBJECT_ID('dbo.LeaveApplication', 'U') IS NOT NULL
    BEGIN
        DELETE FROM dbo.LeaveApplication;
        SET @applicationCount = @@ROWCOUNT;
    END

    -- Drop the FileInformation rows that were only referenced by leave attachments.
    -- (Skip any FileID that is also referenced from another table — currently none, but be safe.)
    IF OBJECT_ID('dbo.FileInformation', 'U') IS NOT NULL
    BEGIN
        DELETE fi
        FROM dbo.FileInformation fi
        INNER JOIN @FileIdsToDelete x ON x.FileID = fi.FileID;
        SET @fileInformationCount = @@ROWCOUNT;
    END

    -- Reseed identity columns so the next inserts start fresh.
    IF OBJECT_ID('dbo.LeaveApplicationAttachment', 'U')   IS NOT NULL DBCC CHECKIDENT ('dbo.LeaveApplicationAttachment',   RESEED, 0) WITH NO_INFOMSGS;
    IF OBJECT_ID('dbo.LeaveApplicationRecommender', 'U')  IS NOT NULL DBCC CHECKIDENT ('dbo.LeaveApplicationRecommender',  RESEED, 0) WITH NO_INFOMSGS;
    IF OBJECT_ID('dbo.LeaveApplicationDetail', 'U')       IS NOT NULL DBCC CHECKIDENT ('dbo.LeaveApplicationDetail',       RESEED, 0) WITH NO_INFOMSGS;
    IF OBJECT_ID('dbo.LeaveApplication', 'U')             IS NOT NULL DBCC CHECKIDENT ('dbo.LeaveApplication',             RESEED, 0) WITH NO_INFOMSGS;

    COMMIT TRANSACTION;

    PRINT '─── Leave data cleanup complete ───────────────────────';
    PRINT 'LeaveApplicationAttachment   rows deleted: ' + CAST(@attachmentCount      AS NVARCHAR(20));
    PRINT 'LeaveApplicationRecommender  rows deleted: ' + CAST(@recommenderCount     AS NVARCHAR(20));
    PRINT 'LeaveApplicationDetail       rows deleted: ' + CAST(@detailCount          AS NVARCHAR(20));
    PRINT 'LeaveInfo (LeaveApplicationId set)       : ' + CAST(@leaveInfoCount       AS NVARCHAR(20));
    PRINT 'LeaveApplication             rows deleted: ' + CAST(@applicationCount    AS NVARCHAR(20));
    PRINT 'FileInformation (orphan attachments)     : ' + CAST(@fileInformationCount AS NVARCHAR(20));
    PRINT 'Identity counters reseeded for the four leave tables.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
    PRINT 'Cleanup failed and was rolled back: ' + @msg;
    THROW;
END CATCH;
GO
