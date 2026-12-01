-- ============================================================================
-- Cleanup: remove the EducationBoard rows seeded into dbo.CommonCode
-- (Boards were inserted by Seed_CommonCode_EducationInstitutionType.sql under
--  CodeType = 'EducationBoard'. This removes them; institution types stay.)
-- Idempotent: re-runnable.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

DELETE FROM dbo.CommonCode
WHERE OrgId = @OrgId
  AND CodeType = 'EducationBoard';

COMMIT TRAN;
DECLARE @Remaining int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'EducationBoard');
PRINT 'Deleted EducationBoard rows. Remaining EducationBoard count: ' + CAST(@Remaining AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
