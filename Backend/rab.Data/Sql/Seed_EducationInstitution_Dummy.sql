/* ============================================================================
   Seed dummy data for basic-setup/education-institution
   Stored in CommonCode:
     - Types        : CodeType = 'EducationInstitutionType'
     - Institutions : CodeType = 'EducationInstitution', ParentCodeId = <Type CodeId>
   Idempotent: re-running will not create duplicates (matched by CodeType + CodeValueEN).
   ============================================================================ */
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @OrgId       int = 1;          -- adjust if your org id differs
DECLARE @User        nvarchar(100) = N'System';
DECLARE @Now         datetimeoffset = SYSDATETIMEOFFSET();

BEGIN TRAN;

/* ---------- 1) Institution Types ---------- */
DECLARE @Types TABLE (NameEN nvarchar(255), NameBN nvarchar(512), SortOrder int);
INSERT INTO @Types (NameEN, NameBN, SortOrder) VALUES
    (N'University',            N'বিশ্ববিদ্যালয়',        1),
    (N'College',              N'কলেজ',                 2),
    (N'School',               N'বিদ্যালয়',             3),
    (N'Madrasa',              N'মাদ্রাসা',              4),
    (N'Technical Institute',  N'কারিগরি প্রতিষ্ঠান',   5);

INSERT INTO CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitutionType', t.NameEN, t.NameBN, 1, NULL, t.SortOrder, 0, @User, @Now, @User, @Now
FROM @Types t
WHERE NOT EXISTS (
    SELECT 1 FROM CommonCode c
    WHERE c.CodeType = 'EducationInstitutionType' AND c.CodeValueEN = t.NameEN
);

/* ---------- 2) Institutions (linked to the types above by name) ---------- */
DECLARE @Inst TABLE (TypeNameEN nvarchar(255), NameEN nvarchar(255), NameBN nvarchar(512), SortOrder int);
INSERT INTO @Inst (TypeNameEN, NameEN, NameBN, SortOrder) VALUES
    (N'University',           N'University of Dhaka',                   N'ঢাকা বিশ্ববিদ্যালয়',                 1),
    (N'University',           N'Bangladesh University of Engineering and Technology', N'বাংলাদেশ প্রকৌশল বিশ্ববিদ্যালয়', 2),
    (N'University',           N'University of Rajshahi',                N'রাজশাহী বিশ্ববিদ্যালয়',             3),
    (N'College',             N'Dhaka College',                        N'ঢাকা কলেজ',                          4),
    (N'College',             N'Notre Dame College',                   N'নটর ডেম কলেজ',                       5),
    (N'School',              N'Government Laboratory High School',     N'সরকারি ল্যাবরেটরি উচ্চ বিদ্যালয়',    6),
    (N'School',              N'Viqarunnisa Noon School',              N'ভিকারুননিসা নূন স্কুল',              7),
    (N'Madrasa',             N'Tamirul Millat Kamil Madrasa',         N'তামিরুল মিল্লাত কামিল মাদ্রাসা',     8),
    (N'Technical Institute', N'Dhaka Polytechnic Institute',          N'ঢাকা পলিটেকনিক ইনস্টিটিউট',          9);

INSERT INTO CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitution', i.NameEN, i.NameBN, 1, t.CodeId, i.SortOrder, 1, @User, @Now, @User, @Now
FROM @Inst i
JOIN CommonCode t
    ON t.CodeType = 'EducationInstitutionType' AND t.CodeValueEN = i.TypeNameEN
WHERE NOT EXISTS (
    SELECT 1 FROM CommonCode c
    WHERE c.CodeType = 'EducationInstitution' AND c.CodeValueEN = i.NameEN
);

COMMIT TRAN;

/* ---------- verify ---------- */
SELECT inst.CodeId, inst.CodeValueEN AS InstitutionEN, inst.CodeValueBN AS InstitutionBN,
       typ.CodeValueEN AS TypeEN, inst.Status
FROM CommonCode inst
LEFT JOIN CommonCode typ ON typ.CodeId = inst.ParentCodeId
WHERE inst.CodeType = 'EducationInstitution'
ORDER BY inst.SortOrder;
