-- ============================================================================
-- Seed Education Institution Types into dbo.CommonCode
--   CodeType = 'EducationInstitutionType'
-- Bangladesh Education System.
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User NVARCHAR(100) = N'System';
DECLARE @Now  DATETIMEOFFSET = SYSDATETIMEOFFSET();

BEGIN TRY
BEGIN TRAN;

-- ============================================================================
-- INSTITUTION TYPES
-- ============================================================================
DECLARE @InstitutionTypes TABLE (NameEN nvarchar(255), NameBN nvarchar(512), SortOrder int);
INSERT INTO @InstitutionTypes (NameEN, NameBN, SortOrder) VALUES
    -- Institution types
    (N'University',                             N'বিশ্ববিদ্যালয়',                       1),
    (N'College',                                N'কলেজ',                                2),
    (N'School',                                 N'বিদ্যালয়',                            3),
    (N'Madrasa',                                N'মাদ্রাসা',                             4),
    (N'Technical Institute',                    N'কারিগরি প্রতিষ্ঠান',                  5),
    -- Regional education boards (also institution types)
    (N'Dhaka Education Board',                  N'ঢাকা শিক্ষা বোর্ড',                    6),
    (N'Barishal Education Board',               N'বরিশাল শিক্ষা বোর্ড',                 7),
    (N'Chattogram Education Board',             N'চট্টগ্রাম শিক্ষা বোর্ড',              8),
    (N'Cumilla Education Board',                N'কুমিল্লা শিক্ষা বোর্ড',               9),
    (N'Jessore Education Board',                N'যশোর শিক্ষা বোর্ড',                  10),
    (N'Rajshahi Education Board',               N'রাজশাহী শিক্ষা বোর্ড',               11),
    (N'Sylhet Education Board',                 N'সিলেট শিক্ষা বোর্ড',                 12),
    (N'Dinajpur Education Board',               N'দিনাজপুর শিক্ষা বোর্ড',              13),
    (N'Mymensingh Education Board',             N'ময়মনসিংহ শিক্ষা বোর্ড',             14),
    -- Specialized boards (also institution types)
    (N'Bangladesh Madrasah Education Board',    N'বাংলাদেশ মাদ্রাসা শিক্ষা বোর্ড',       15),
    (N'Bangladesh Technical Education Board',   N'বাংলাদেশ কারিগরি শিক্ষা বোর্ড',       16);

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitutionType', t.NameEN, t.NameBN, 1, NULL, t.SortOrder, 0, @User, @Now, @User, @Now
FROM @InstitutionTypes t
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode c
    WHERE c.CodeType = 'EducationInstitutionType' AND c.CodeValueEN = t.NameEN
);

COMMIT TRAN;
DECLARE @TypeCount int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'EducationInstitutionType');
PRINT 'Education seed completed. InstitutionTypes: ' + CAST(@TypeCount AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
