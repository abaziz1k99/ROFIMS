-- ============================================================================
-- Delete "parent-less" PostOffice rows.
--
-- Parent-less here = a PostOffice (Level 4) whose immediate parent is NOT an
-- Upazila: either ParentCodeId is NULL, or it points at a District (the seed's
-- fallback). These are the rows the UI renders with empty Division/District/
-- Upazila columns.
--
-- Safe & re-runnable: only targets PostOffice rows; runs in a transaction.
-- If any employee/address row still references one of these codes, the FK will
-- raise and the whole delete rolls back (nothing is removed) -- see CATCH.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- Preview what will be deleted (remove this SELECT if you don't want the output)
SELECT po.CodeId, po.CodeValueEN, po.CommCode,
       ISNULL(p.CodeValueEN,'(NULL parent)') AS CurrentParent,
       ISNULL(p.CodeType,'(none)')           AS ParentType
FROM dbo.CommonCode po
LEFT JOIN dbo.CommonCode p ON p.CodeId = po.ParentCodeId
WHERE po.CodeType = 'PostOffice'
  AND (p.CodeId IS NULL OR p.CodeType <> 'Upazila')
ORDER BY CurrentParent, po.CodeValueEN;

DELETE po
FROM dbo.CommonCode po
LEFT JOIN dbo.CommonCode p ON p.CodeId = po.ParentCodeId
WHERE po.CodeType = 'PostOffice'
  AND (p.CodeId IS NULL OR p.CodeType <> 'Upazila');

DECLARE @Deleted int = @@ROWCOUNT;

COMMIT TRAN;
PRINT 'Deleted ' + CAST(@Deleted AS varchar(10)) + ' parent-less post offices.';
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;   -- e.g. FK violation if a record still references one of these codes
END CATCH;
