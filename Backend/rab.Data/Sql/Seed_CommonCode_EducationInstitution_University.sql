-- ============================================================================
-- Seed Education Institutions (Universities) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'University' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

-- Resolve the 'University' institution-type as the parent
DECLARE @UniversityId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'University'
    ORDER BY CodeId
);

IF @UniversityId IS NULL
BEGIN
    RAISERROR('University institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Universities TABLE (NameEN nvarchar(255), NameBN nvarchar(512), SortOrder int);
INSERT INTO @Universities (NameEN, NameBN, SortOrder) VALUES
    (N'Dhaka University',                                           N'ঢাকা বিশ্ববিদ্যালয়',                             1),
    (N'Bangladesh University of Engineering and Technology (BUET)', N'বাংলাদেশ প্রকৌশল ও প্রযুক্তি বিশ্ববিদ্যালয়',     2),
    (N'Rajshahi University',                                        N'রাজশাহী বিশ্ববিদ্যালয়',                          3),
    (N'Chittagong University',                                      N'চট্টগ্রাম বিশ্ববিদ্যালয়',                        4),
    (N'Jahangirnagar University',                                   N'জাহাঙ্গীরনগর বিশ্ববিদ্যালয়',                    5),
    (N'Islamic University',                                         N'ইসলামী বিশ্ববিদ্যালয়',                          6),
    (N'Khulna University',                                          N'খুলনা বিশ্ববিদ্যালয়',                           7),
    (N'Sylhet Agricultural University',                             N'সিলেট কৃষি বিশ্ববিদ্যালয়',                      8),
    (N'Bangladesh Open University',                                 N'বাংলাদেশ উন্মুক্ত বিশ্ববিদ্যালয়',                9),
    (N'National University',                                        N'জাতীয় বিশ্ববিদ্যালয়',                          10),
    (N'Sher-e-Bangla Agricultural University',                      N'শেরে বাংলা কৃষি বিশ্ববিদ্যালয়',                11),
    (N'Mawlana Bhashani Science and Technology University',         N'মাওলানা ভাসানী বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়', 12),
    (N'Barisal University',                                         N'বরিশাল বিশ্ববিদ্যালয়',                         13),
    (N'Comilla University',                                         N'কুমিল্লা বিশ্ববিদ্যালয়',                        14),
    (N'Pabna University of Science and Technology',                 N'পাবনা বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়',       15),
    (N'Jessore University of Science and Technology',               N'যশোর বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়',        16),
    (N'Patuakhali Science and Technology University',               N'পটুয়াখালী বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়',   17),
    (N'Hajee Mohammad Danesh Science and Technology University',    N'হাজী মোহাম্মদ দানেশ বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়', 18),
    (N'Noakhali Science and Technology University',                 N'নোয়াখালী বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়',    19),
    (N'Mymensingh University of Engineering and Technology',        N'ময়মনসিংহ প্রকৌশল ও প্রযুক্তি বিশ্ববিদ্যালয়',    20),
    (N'Bangabandhu Sheikh Mujibur Rahman Agricultural University',  N'বঙ্গবন্ধু শেখ মুজিবুর রহমান কৃষি বিশ্ববিদ্যালয়', 21),
    (N'Bangladesh Medical University',                              N'বাংলাদেশ মেডিকেল ইউনিভার্সিটি',                 22),
    (N'Khulna Medical University',                                  N'খুলনা মেডিকেল ইউনিভার্সিটি',                   23),
    (N'Chittagong Medical University',                              N'চট্টগ্রাম মেডিকেল ইউনিভার্সিটি',                24),
    (N'Rajshahi Medical University',                                N'রাজশাহী মেডিকেল ইউনিভার্সিটি',                 25),
    (N'Sylhet Medical University',                                  N'সিলেট মেডিকেল ইউনিভার্সিটি',                   26),
    (N'BRAC University',                                            N'ব্র্যাক বিশ্ববিদ্যালয়',                         27),
    (N'North South University',                                     N'নর্থ সাউথ ইউনিভার্সিটি',                       28),
    (N'Independent University Bangladesh',                          N'ইন্ডিপেন্ডেন্ট ইউনিভার্সিটি বাংলাদেশ',           29),
    (N'American International University Bangladesh',                N'আমেরিকান ইন্টারন্যাশনাল ইউনিভার্সিটি বাংলাদেশ',  30),
    (N'Eastern University',                                         N'ইস্টার্ন ইউনিভার্সিটি',                        31),
    (N'Stamford University Bangladesh',                             N'স্ট্যামফোর্ড ইউনিভার্সিটি বাংলাদেশ',            32),
    (N'United International University',                            N'ইউনাইটেড ইন্টারন্যাশনাল ইউনিভার্সিটি',          33),
    (N'Daffodil International University',                          N'ড্যাফোডিল ইন্টারন্যাশনাল ইউনিভার্সিটি',        34),
    (N'Ahsanullah University of Science and Technology',            N'আহসানউল্লাহ বিজ্ঞান ও প্রযুক্তি বিশ্ববিদ্যালয়', 35),
    (N'University of Asia Pacific',                                 N'ইউনিভার্সিটি অফ এশিয়া প্যাসিফিক',              36),
    (N'Southeast University',                                       N'সাউথইস্ট ইউনিভার্সিটি',                        37),
    (N'International Islamic University Chittagong',                N'আন্তর্জাতিক ইসলামী বিশ্ববিদ্যালয় চট্টগ্রাম',     38),
    (N'Green University Bangladesh',                                N'গ্রীন ইউনিভার্সিটি বাংলাদেশ',                  39),
    (N'World University Bangladesh',                                N'ওয়ার্ল্ড ইউনিভার্সিটি বাংলাদেশ',               40);

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitution', u.NameEN, u.NameBN, 1, @UniversityId, u.SortOrder, 1, @User, @Now, @User, @Now
FROM @Universities u
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode c
    WHERE c.CodeType = 'EducationInstitution'
      AND c.ParentCodeId = @UniversityId
      AND c.CodeValueEN = u.NameEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode
                      WHERE CodeType = 'EducationInstitution' AND ParentCodeId = @UniversityId);
PRINT 'University seed completed. Universities now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
