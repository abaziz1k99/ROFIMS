-- ============================================================================
-- Seed Education Institutions (Colleges under Dhaka Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Dhaka Education Board' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

-- Resolve 'Dhaka Education Board' institution-type as the parent
DECLARE @ParentId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'Dhaka Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Dhaka Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Dhaka College',                                          N'ঢাকা কলেজ'),
    (N'Notre Dame College',                                     N'নটর ডেম কলেজ'),
    (N'Holy Cross College',                                     N'হলি ক্রস কলেজ'),
    (N'Viqarunnisa Noon School and College',                    N'ভিকারুননিসা নূন স্কুল অ্যান্ড কলেজ'),
    (N'Dhaka City College',                                     N'ঢাকা সিটি কলেজ'),
    (N'Dhaka Commerce College',                                 N'ঢাকা কমার্স কলেজ'),
    (N'Adamjee Cantonment College',                             N'আদমজী ক্যান্টনমেন্ট কলেজ'),
    (N'Rajuk Uttara Model College',                             N'রাজউক উত্তরা মডেল কলেজ'),
    (N'BAF Shaheen College, Tejgaon',                           N'বিএএফ শাহীন কলেজ, তেজগাঁও'),
    (N'Dhaka Residential Model College',                        N'ঢাকা রেসিডেন্সিয়াল মডেল কলেজ'),
    (N'Motijheel Ideal School and College',                     N'মতিঝিল আইডিয়াল স্কুল অ্যান্ড কলেজ'),
    (N'Monipur School and College',                             N'মনিপুর উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Government Science College',                             N'সরকারি বিজ্ঞান কলেজ'),
    (N'Government Bangla College',                              N'সরকারি বাংলা কলেজ'),
    (N'Eden Mohila College',                                    N'ইডেন মহিলা কলেজ'),
    (N'Begum Badrunnessa Government Girls'' College',           N'বেগম বদরুন্নেসা সরকারি মহিলা কলেজ'),
    (N'Birsrestha Noor Mohammad Public College',                N'বীরশ্রেষ্ঠ নূর মোহাম্মদ পাবলিক কলেজ'),
    (N'Birsrestha Munshi Abdur Rouf Public College',            N'বীরশ্রেষ্ঠ মুন্সী আবদুর রউফ পাবলিক কলেজ'),
    (N'National Ideal College',                                 N'ন্যাশনাল আইডিয়াল কলেজ'),
    (N'Cambrian College',                                       N'ক্যামব্রিয়ান কলেজ'),
    (N'Shamsul Haque Khan School and College',                  N'শামসুল হক খান স্কুল অ্যান্ড কলেজ'),
    (N'Dhaka Imperial College',                                 N'ঢাকা ইম্পেরিয়াল কলেজ'),
    (N'BCIC College',                                           N'বিসিআইসি কলেজ'),
    (N'Shaheed Bir Uttam Lt. Anwar Girls'' College',           N'শহীদ বীর উত্তম লে. আনোয়ার গার্লস কলেজ'),
    (N'Tejgaon College',                                        N'তেজগাঁও কলেজ'),
    (N'Government Shaheed Suhrawardy College',                  N'সরকারি শহীদ সোহরাওয়ার্দী কলেজ'),
    (N'Kabi Nazrul Government College',                         N'কবি নজরুল সরকারি কলেজ'),
    (N'Dhamrai Government College',                             N'ধামরাই সরকারি কলেজ'),
    (N'Milestone College',                                      N'মাইলস্টোন কলেজ'),
    (N'Ideal College, Dhanmondi',                               N'আইডিয়াল কলেজ, ধানমন্ডি'),
    (N'St. Joseph Higher Secondary School',                     N'সেন্ট জোসেফ উচ্চ মাধ্যমিক বিদ্যালয়'),
    (N'Mohammadpur Government College',                         N'মোহাম্মদপুর সরকারি কলেজ'),
    (N'Bangladesh International School and College',            N'বাংলাদেশ ইন্টারন্যাশনাল স্কুল অ্যান্ড কলেজ'),
    (N'Lalmatia Mohila College',                                N'লালমাটিয়া মহিলা কলেজ'),
    (N'Siddheswari College',                                    N'সিদ্ধেশ্বরী কলেজ'),
    (N'Siddheswari Girls'' College',                            N'সিদ্ধেশ্বরী বালিকা কলেজ'),
    (N'Habibullah Bahar College',                               N'হাবিবুল্লাহ বাহার কলেজ'),
    (N'New Government Degree College',                          N'নিউ সরকারি ডিগ্রি কলেজ'),
    (N'Central Women''s College',                               N'সেন্ট্রাল উইমেন্স কলেজ'),
    (N'SOS Hermann Gmeiner College',                            N'এসওএস হারম্যান মেইনার কলেজ'),
    (N'Willes Little Flower School and College',                N'উইলস লিটল ফ্লাওয়ার স্কুল অ্যান্ড কলেজ'),
    (N'South Point School and College',                         N'সাউথ পয়েন্ট স্কুল অ্যান্ড কলেজ'),
    (N'Uttara High School and College',                         N'উত্তরা উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Ispahani Girls'' School and College',                    N'ইস্পাহানি বালিকা স্কুল অ্যান্ড কলেজ'),
    (N'Tejgaon Mohila College',                                 N'তেজগাঁও মহিলা কলেজ'),
    (N'Government Tolaram College',                             N'সরকারি তোলারাম কলেজ'),
    (N'Government Adamjeenagar M. W. College',                  N'সরকারি আদমজীনগর এম. ডব্লিউ. কলেজ'),
    (N'Narayanganj Government Mohila College',                  N'নারায়ণগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Sonargaon Government College',                           N'সোনারগাঁও সরকারি কলেজ'),
    (N'Haji Misir Ali College',                                 N'হাজী মিসির আলী কলেজ'),
    (N'Narsingdi Government College',                           N'নরসিংদী সরকারি কলেজ'),
    (N'Government Shibpur Shahid Asad College',                 N'সরকারি শিবপুর শহীদ আসাদ কলেজ'),
    (N'B. K. Nagar Bangabandhu College',                        N'বি. কে. নগর বঙ্গবন্ধু কলেজ'),
    (N'Narsingdi Model College',                                N'নরসিংদী মডেল কলেজ'),
    (N'Bhawal Badre Alam Government College',                   N'ভাওয়াল বদরে আলম সরকারি কলেজ'),
    (N'Tongi Government College',                               N'টঙ্গী সরকারি কলেজ'),
    (N'Gazipur Government Mohila College',                      N'গাজীপুর সরকারি মহিলা কলেজ'),
    (N'Government Kazi Azim Uddin College',                     N'সরকারি কাজী আজিম উদ্দিন কলেজ'),
    (N'Shafiuddin Sarkar Academy and College',                  N'শফিউদ্দিন সরকার একাডেমি অ্যান্ড কলেজ'),
    (N'Bhawal Mirzapur College',                                N'ভাওয়াল মির্জাপুর কলেজ'),
    (N'Government Haraganga College',                           N'সরকারি হরগঙ্গা কলেজ'),
    (N'Bikrampur K. B. College',                                N'বিক্রমপুর কে. বি. কলেজ'),
    (N'Alamgir Monsur (Mintu) Memorial College',               N'আলমগীর মনসুর (মিন্টু) মেমোরিয়াল কলেজ'),
    (N'Bikrampur Adarsha College',                              N'বিক্রমপুর আদর্শ কলেজ'),
    (N'Sreenagar College',                                      N'শ্রীনগর কলেজ'),
    (N'Tongibari Degree College',                               N'টঙ্গিবাড়ী ডিগ্রি কলেজ'),
    (N'Debendra College',                                       N'দেবেন্দ্র কলেজ'),
    (N'Manikganj Government Mohila College',                    N'মানিকগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Khan Bahadur Awlad Hossain Khan College',                N'খান বাহাদুর আওলাদ হোসেন খান কলেজ'),
    (N'Singair College',                                        N'সিঙ্গাইর কলেজ'),
    (N'Government Saadat College',                              N'সরকারি সাদত কলেজ'),
    (N'Kumudini Government College',                            N'কুমুদিনী সরকারি কলেজ'),
    (N'Government Maulana Mohammad Ali College',                N'সরকারি মাওলানা মোহাম্মদ আলী কলেজ'),
    (N'Mirzapur Government College',                            N'মির্জাপুর সরকারি কলেজ'),
    (N'Sakhipur Government College',                            N'সখীপুর সরকারি কলেজ'),
    (N'Bhuapur Degree College',                                 N'ভূঞাপুর ডিগ্রি কলেজ'),
    (N'Gurudayal Government College',                           N'গুরুদয়াল সরকারি কলেজ'),
    (N'Kishoreganj Government Mohila College',                  N'কিশোরগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Bajitpur College',                                       N'বাজিতপুর কলেজ'),
    (N'Pakundia College',                                       N'পাকুন্দিয়া কলেজ'),
    (N'Katiadi Bangabandhu College',                            N'কটিয়াদী বঙ্গবন্ধু কলেজ'),
    (N'Government Rajendra College',                            N'সরকারি রাজেন্দ্র কলেজ'),
    (N'Government Sadarpur College',                            N'সরকারি সদরপুর কলেজ'),
    (N'Government Boalmari College',                            N'সরকারি বোয়ালমারী কলেজ'),
    (N'Sarada Sundari Mohila College',                          N'সারদা সুন্দরী মহিলা কলেজ'),
    (N'Alfadanga College',                                      N'আলফাডাঙ্গা কলেজ'),
    (N'Sheikh Lutfar Rahman Adarsha College',                  N'শেখ লুৎফর রহমান আদর্শ কলেজ'),
    (N'Muksudpur College',                                      N'মুকসুদপুর কলেজ'),
    (N'Kotalipara College',                                     N'কোটালীপাড়া কলেজ'),
    (N'Government Nazimuddin College',                          N'সরকারি নাজিমউদ্দিন কলেজ'),
    (N'United Islamia Government College',                      N'সরকারি ইউনাইটেড ইসলামিয়া কলেজ'),
    (N'Donovan Government Girls'' College',                     N'ডোনোভান সরকারি বালিকা কলেজ'),
    (N'Government Rajbari College',                             N'সরকারি রাজবাড়ী কলেজ'),
    (N'Rajbari Government Mohila College',                      N'রাজবাড়ী সরকারি মহিলা কলেজ'),
    (N'Pangsha Government College',                             N'পাংশা সরকারি কলেজ'),
    (N'Government Naria College',                               N'সরকারি নড়িয়া কলেজ'),
    (N'Shariatpur Government College',                          N'শরীয়তপুর সরকারি কলেজ'),
    (N'Government Abu Abbas College',                           N'সরকারি আবু আব্বাস কলেজ'),
    (N'Bhedarganj College',                                     N'ভেদরগঞ্জ কলেজ');

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitution', c.NameEN, c.NameBN, 1, @ParentId, c.SortOrder, 1, @User, @Now, @User, @Now
FROM @Colleges c
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode e
    WHERE e.CodeType = 'EducationInstitution'
      AND e.ParentCodeId = @ParentId
      AND e.CodeValueEN = c.NameEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode
                      WHERE CodeType = 'EducationInstitution' AND ParentCodeId = @ParentId);
PRINT 'Dhaka Board college seed completed. Institutions under Dhaka Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
