-- ============================================================================
-- Delete geographic hierarchy from dbo.CommonCode
--   CodeTypes: PostOffice, Upazila, District, Division
-- Deleted child-first to respect the self-referencing ParentCodeId FK.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

DECLARE @postOffice int, @upazila int, @district int, @division int;

DELETE FROM dbo.CommonCode WHERE CodeType = 'PostOffice';
SET @postOffice = @@ROWCOUNT;

DELETE FROM dbo.CommonCode WHERE CodeType = 'Upazila';
SET @upazila = @@ROWCOUNT;

DELETE FROM dbo.CommonCode WHERE CodeType = 'District';
SET @district = @@ROWCOUNT;

DELETE FROM dbo.CommonCode WHERE CodeType = 'Division';
SET @division = @@ROWCOUNT;

COMMIT TRAN;

PRINT 'Deleted rows -> PostOffice: ' + CAST(@postOffice AS varchar(10))
    + ', Upazila: '  + CAST(@upazila  AS varchar(10))
    + ', District: ' + CAST(@district AS varchar(10))
    + ', Division: ' + CAST(@division AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;   -- e.g. FK violation if employee/address records still reference these codes
END CATCH;
