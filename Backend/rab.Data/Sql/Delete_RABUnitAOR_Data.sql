-- ============================================================================
-- Cleanup: remove all rows from dbo.RABUnitAOR (basic-setup/rab-unit-aor data)
-- Removes every AOR mapping; the table itself and its schema are left intact.
-- Idempotent: re-runnable.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

DECLARE @Before int = (SELECT COUNT(*) FROM dbo.RABUnitAOR);

DELETE FROM dbo.RABUnitAOR;

COMMIT TRAN;
DECLARE @After int = (SELECT COUNT(*) FROM dbo.RABUnitAOR);
PRINT 'RABUnitAOR cleared. Rows deleted: ' + CAST(@Before AS varchar(10))
    + '. Rows now: ' + CAST(@After AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
