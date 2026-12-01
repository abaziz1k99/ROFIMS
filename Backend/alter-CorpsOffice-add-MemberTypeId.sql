-- ============================================================================
-- Add Member Type (single-select) to Corps Office.
-- MemberTypeId references CommonCode.CodeId where CodeType = 'EmployeeType'
-- (the same lookup the app calls "Member Type" everywhere else).
--
-- Nullable so existing CorpsOffice rows are unaffected; "required" is enforced
-- in the UI / API. Safe to re-run: the column is only added if missing.
-- ============================================================================

IF COL_LENGTH('dbo.CorpsOffice', 'MemberTypeId') IS NULL
    ALTER TABLE dbo.CorpsOffice ADD MemberTypeId INT NULL;
GO
