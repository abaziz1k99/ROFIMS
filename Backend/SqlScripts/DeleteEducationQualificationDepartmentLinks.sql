-- ============================================================================
-- Delete all EducationQualification -> EducationalDepartment links.
--   Removes rows from the join table dbo.EducationQualificationDepartment only.
--   The EducationQualification (and EducationalDepartment) CommonCode rows are
--   NOT touched, so the qualifications themselves remain.
-- TRUNCATE = fast full wipe + resets IDENTITY (the table has no incoming FKs).
-- ============================================================================

SET NOCOUNT ON;

TRUNCATE TABLE dbo.EducationQualificationDepartment;

PRINT 'All qualification-department links deleted (EducationQualification rows kept).';

-- ----------------------------------------------------------------------------
-- Scope to one tenant or one qualification instead? Use DELETE with a filter:
-- ----------------------------------------------------------------------------
-- DELETE FROM dbo.EducationQualificationDepartment WHERE OrgId = 1;
-- DELETE FROM dbo.EducationQualificationDepartment WHERE QualificationCodeId = <codeId>;
