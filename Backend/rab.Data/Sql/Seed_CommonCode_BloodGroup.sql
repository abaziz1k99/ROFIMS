-- ============================================================================
-- Seed Blood Group values into dbo.CommonCode
--   CodeType = 'BloodGroup'  (CodeValueEN / CodeValueBN / Status)
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId int = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT N'A+',  N'এ পজিটিভ',     1 UNION ALL
  SELECT N'A-',  N'এ নেগেটিভ',    2 UNION ALL
  SELECT N'B+',  N'বি পজিটিভ',    3 UNION ALL
  SELECT N'B-',  N'বি নেগেটিভ',   4 UNION ALL
  SELECT N'AB+', N'এবি পজিটিভ',   5 UNION ALL
  SELECT N'AB-', N'এবি নেগেটিভ',  6 UNION ALL
  SELECT N'O+',  N'ও পজিটিভ',     7 UNION ALL
  SELECT N'O-',  N'ও নেগেটিভ',    8
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'BloodGroup', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.CodeType = 'BloodGroup' AND c.CodeValueEN = s.CodeValueEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'BloodGroup');
PRINT 'BloodGroup seed completed. Rows now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
