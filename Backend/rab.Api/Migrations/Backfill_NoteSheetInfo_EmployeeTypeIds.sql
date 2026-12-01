-- Backfill NoteSheetInfo.EmployeeTypeIds (Member Type) for rows that lost it.
--
-- Cause: /NoteSheetInfo/UpdateAsyn did a full-entity EF update while the generate screens never
-- posted employeeTypeIds back, so every edit of a New/Inter posting or Ex-BD Leave note-sheet
-- nulled the column. The Member Type column then rendered "-" in the note-sheet lists, and the
-- member-type access filter treats an untagged note-sheet as visible to everyone.
-- Fixed in UpdateNoteSheetInfoHandler (re-derives the tag from the source record on update).
--
-- Re-runnable: only touches rows where the column is NULL/blank.

SET NOCOUNT ON;

-- 1. New posting → the linked DraftPostingMaster.
UPDATE n
SET    n.EmployeeTypeIds = m.EmployeeTypeIds
FROM   dbo.NoteSheetInfo n
JOIN   dbo.DraftPostingMaster m ON m.Id = n.DraftPostingMasterId
WHERE  n.NoteSheetType = 'NewPosting'
  AND (n.EmployeeTypeIds IS NULL OR LTRIM(RTRIM(n.EmployeeTypeIds)) = '')
  AND  NULLIF(LTRIM(RTRIM(m.EmployeeTypeIds)), '') IS NOT NULL;

PRINT CONCAT('NewPosting rows backfilled: ', @@ROWCOUNT);

-- 2. Inter posting → the linked DraftInterPostingMaster (same column, dual-purpose FK).
UPDATE n
SET    n.EmployeeTypeIds = m.EmployeeTypeIds
FROM   dbo.NoteSheetInfo n
JOIN   dbo.DraftInterPostingMaster m ON m.Id = n.DraftPostingMasterId
WHERE  n.NoteSheetType = 'InterPosting'
  AND (n.EmployeeTypeIds IS NULL OR LTRIM(RTRIM(n.EmployeeTypeIds)) = '')
  AND  NULLIF(LTRIM(RTRIM(m.EmployeeTypeIds)), '') IS NOT NULL;

PRINT CONCAT('InterPosting rows backfilled: ', @@ROWCOUNT);

-- 3. Ex-BD Leave → the applicant's EmployeeInfo.MemberType (a single CommonCode id).
UPDATE n
SET    n.EmployeeTypeIds = CAST(e.MemberType AS NVARCHAR(200))
FROM   dbo.NoteSheetInfo n
JOIN   dbo.ExBdLeaveApplication a ON a.ExBdLeaveApplicationId = n.ExBdLeaveApplicationId
JOIN   dbo.EmployeeInfo e ON e.EmployeeID = a.ApplicantEmployeeId
WHERE  n.NoteSheetType = 'ExBDLeave'
  AND (n.EmployeeTypeIds IS NULL OR LTRIM(RTRIM(n.EmployeeTypeIds)) = '')
  AND  e.MemberType > 0;

PRINT CONCAT('ExBDLeave rows backfilled: ', @@ROWCOUNT);

-- Anything still untagged (General note-sheets saved without a member type, or postings whose
-- draft master itself has none) has no source to derive from and must be set on the form.
SELECT   NoteSheetType, COUNT(*) AS StillUntagged
FROM     dbo.NoteSheetInfo
WHERE    EmployeeTypeIds IS NULL OR LTRIM(RTRIM(EmployeeTypeIds)) = ''
GROUP BY NoteSheetType;
