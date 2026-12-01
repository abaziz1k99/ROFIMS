-- =============================================================================
-- RFTS — DELETE ALL DATA (full reset)
--
-- ⚠ DESTRUCTIVE. Permanently removes every RFTS record:
--     • RftsTraining            (completed/approved course rows)
--     • DraftCourseListMember   (members in draft lists)
--     • DraftCourseList         (draft course lists)
--   and resets EmployeeInfo.IsRFTSComplted back to NULL for everyone.
--
-- Take a backup first. Run against the intended database only.
-- Wrapped in a transaction: review the row counts printed, then COMMIT.
-- =============================================================================

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- 1) Child first (FK: DraftCourseListMember -> DraftCourseList).
DELETE FROM dbo.DraftCourseListMember;
PRINT CONCAT('DraftCourseListMember deleted: ', @@ROWCOUNT);

-- 2) Parent draft lists.
DELETE FROM dbo.DraftCourseList;
PRINT CONCAT('DraftCourseList deleted: ', @@ROWCOUNT);

-- 3) Approved / completed RFTS training rows.
DELETE FROM dbo.RftsTraining;
PRINT CONCAT('RftsTraining deleted: ', @@ROWCOUNT);

-- 4) Reset the completion flag so every member is "pending RFTS" again.
UPDATE dbo.EmployeeInfo
   SET IsRFTSComplted = NULL
 WHERE IsRFTSComplted IS NOT NULL;
PRINT CONCAT('EmployeeInfo.IsRFTSComplted reset: ', @@ROWCOUNT);

-- Review the counts above, then COMMIT. Use ROLLBACK to abort instead.
COMMIT TRANSACTION;
-- ROLLBACK TRANSACTION;
