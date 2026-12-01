-- ============================================================================
-- Seed Education Institutions (Colleges under Cumilla Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Cumilla Education Board' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

-- Resolve 'Cumilla Education Board' institution-type as the parent
DECLARE @ParentId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'Cumilla Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Cumilla Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Comilla Victoria Government College',                     N'কুমিল্লা ভিক্টোরিয়া সরকারি কলেজ'),
    (N'Comilla Government College',                              N'কুমিল্লা সরকারি কলেজ'),
    (N'Comilla Government Women''s College',                     N'কুমিল্লা সরকারি মহিলা কলেজ'),
    (N'Nawab Faizunnesa Government College',                     N'নওয়াব ফয়জুন্নেসা সরকারি কলেজ'),
    (N'Cumilla Government City College',                         N'কুমিল্লা সরকারি সিটি কলেজ'),
    (N'Cumilla Board Government Model College',                  N'কুমিল্লা বোর্ড সরকারি মডেল কলেজ'),
    (N'Cantonment College, Cumilla',                            N'ক্যান্টনমেন্ট কলেজ, কুমিল্লা'),
    (N'Ibn Taimiya School and College',                         N'ইবনে তাইমিয়া স্কুল অ্যান্ড কলেজ'),
    (N'Ispahani Public School and College, Cumilla',            N'ইস্পাহানি পাবলিক স্কুল অ্যান্ড কলেজ, কুমিল্লা'),
    (N'Sonar Bangla College',                                   N'সোনার বাংলা কলেজ'),
    (N'Comilla Commerce College',                               N'কুমিল্লা কমার্স কলেজ'),
    (N'Ruposhi Bangla College',                                 N'রূপসী বাংলা কলেজ'),
    (N'Adhyapak Abdul Majid College',                           N'অধ্যাপক আবদুল মজিদ কলেজ'),
    (N'Comilla Cadet College',                                  N'কুমিল্লা ক্যাডেট কলেজ'),
    (N'Government Debidwar S. A. College',                       N'সরকারি দেবিদ্বার এস. এ. কলেজ'),
    (N'Government Laksam College',                               N'সরকারি লাকসাম কলেজ'),
    (N'Chauddagram Government College',                         N'চৌদ্দগ্রাম সরকারি কলেজ'),
    (N'Muradnagar Government College',                          N'মুরাদনগর সরকারি কলেজ'),
    (N'Chandina Government College',                            N'চান্দিনা সরকারি কলেজ'),
    (N'Daudkandi Government College',                           N'দাউদকান্দি সরকারি কলেজ'),
    (N'Nangalkot Government College',                           N'নাঙ্গলকোট সরকারি কলেজ'),
    (N'Barura Government College',                              N'বরুড়া সরকারি কলেজ'),
    (N'Burichang Government College',                           N'বুড়িচং সরকারি কলেজ'),
    (N'Comilla Adarsha Sadar College',                         N'কুমিল্লা আদর্শ সদর কলেজ'),
    (N'Homna Government College',                               N'হোমনা সরকারি কলেজ'),
    (N'Meghna Government College',                              N'মেঘনা সরকারি কলেজ'),
    (N'Titas Government College',                               N'তিতাস সরকারি কলেজ'),
    (N'Dollai Nowabpur College',                                N'দোল্লাই নওয়াবপুর কলেজ'),
    (N'Comilla Modern High School and College',                 N'কুমিল্লা মডার্ন হাই স্কুল অ্যান্ড কলেজ'),
    (N'Brahman Para College',                                   N'ব্রাহ্মণপাড়া কলেজ'),
    (N'Noakhali Government College',                            N'নোয়াখালী সরকারি কলেজ'),
    (N'Noakhali Government Women''s College',                   N'নোয়াখালী সরকারি মহিলা কলেজ'),
    (N'Chowmuhani Government S. A. College',                    N'চৌমুহনী সরকারি এস. এ. কলেজ'),
    (N'Maijdee Court Government College',                       N'মাইজদী কোর্ট সরকারি কলেজ'),
    (N'Senbagh Government College',                             N'সেনবাগ সরকারি কলেজ'),
    (N'Begumganj Government College',                           N'বেগমগঞ্জ সরকারি কলেজ'),
    (N'Hatiya Government College',                              N'হাতিয়া সরকারি কলেজ'),
    (N'Companiganj Government College',                         N'কোম্পানিগঞ্জ সরকারি কলেজ'),
    (N'Subornachar College',                                    N'সুবর্ণচর কলেজ'),
    (N'Kabirhat Government College',                            N'কবিরহাট সরকারি কলেজ'),
    (N'Char Jabbar Government College',                         N'চর জব্বর সরকারি কলেজ'),
    (N'Noakhali Ideal College',                                 N'নোয়াখালী আইডিয়াল কলেজ'),
    (N'Feni Government College',                                 N'ফেনী সরকারি কলেজ'),
    (N'Feni Government Women''s College',                        N'ফেনী সরকারি মহিলা কলেজ'),
    (N'Feni Government Pilot High School and College',          N'ফেনী সরকারি পাইলট উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Chhagalnaiya Government College',                        N'ছাগলনাইয়া সরকারি কলেজ'),
    (N'Parshuram Government College',                           N'পরশুরাম সরকারি কলেজ'),
    (N'Sonagazi Government College',                            N'সোনাগাজী সরকারি কলেজ'),
    (N'Daganbhuiyan Government College',                        N'দাগনভূঁইয়া সরকারি কলেজ'),
    (N'Fulgazi Government College',                             N'ফুলগাজী সরকারি কলেজ'),
    (N'Feni Model College',                                     N'ফেনী মডেল কলেজ'),
    (N'Lakshmipur Government College',                          N'লক্ষ্মীপুর সরকারি কলেজ'),
    (N'Lakshmipur Government Women''s College',                 N'লক্ষ্মীপুর সরকারি মহিলা কলেজ'),
    (N'Ramganj Government College',                             N'রামগঞ্জ সরকারি কলেজ'),
    (N'Raipur Government College',                              N'রায়পুর সরকারি কলেজ'),
    (N'Ramgati Government College',                             N'রামগতি সরকারি কলেজ'),
    (N'Kamalnagar Government College',                          N'কমলনগর সরকারি কলেজ'),
    (N'Abdul Halim College, Lakshmipur',                        N'আবদুল হালিম কলেজ, লক্ষ্মীপুর'),
    (N'Lakshmipur Adarsha College',                             N'লক্ষ্মীপুর আদর্শ কলেজ'),
    (N'Chandpur Government College',                            N'চাঁদপুর সরকারি কলেজ'),
    (N'Chandpur Government Women''s College',                   N'চাঁদপুর সরকারি মহিলা কলেজ'),
    (N'Hajiganj Government College',                            N'হাজীগঞ্জ সরকারি কলেজ'),
    (N'Matlab Government College',                              N'মতলব সরকারি কলেজ'),
    (N'Faridganj Government College',                           N'ফরিদগঞ্জ সরকারি কলেজ'),
    (N'Kachua Government College',                              N'কচুয়া সরকারি কলেজ'),
    (N'Shahrasti Government College',                           N'শাহরাস্তি সরকারি কলেজ'),
    (N'Haim Char Government College',                           N'হাইমচর সরকারি কলেজ'),
    (N'Matlab Uttar Government College',                        N'মতলব উত্তর সরকারি কলেজ'),
    (N'Chandpur Cantonment Public School and College',         N'চাঁদপুর ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Saikat College, Chandpur',                               N'সৈকত কলেজ, চাঁদপুর'),
    (N'Brahmanbaria Government College',                        N'ব্রাহ্মণবাড়িয়া সরকারি কলেজ'),
    (N'Brahmanbaria Government Women''s College',               N'ব্রাহ্মণবাড়িয়া সরকারি মহিলা কলেজ'),
    (N'Annada Government High School and College',              N'আনন্দ সরকারি উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Kasba Government College',                               N'কসবা সরকারি কলেজ'),
    (N'Nasirnagar Government College',                          N'নাসিরনগর সরকারি কলেজ'),
    (N'Sarail Government College',                              N'সরাইল সরকারি কলেজ'),
    (N'Nabinagar Government College',                           N'নবীনগর সরকারি কলেজ'),
    (N'Ashuganj Government College',                            N'আশুগঞ্জ সরকারি কলেজ'),
    (N'Akhaura Government College',                             N'আখাউড়া সরকারি কলেজ'),
    (N'Bancharampur Government College',                        N'বাঞ্ছারামপুর সরকারি কলেজ'),
    (N'Bijoynagar Government College',                          N'বিজয়নগর সরকারি কলেজ'),
    (N'Brahmanbaria Adarsha College',                           N'ব্রাহ্মণবাড়িয়া আদর্শ কলেজ'),
    (N'Cantonment Public School and College, Brahmanbaria',     N'ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ, ব্রাহ্মণবাড়িয়া'),
    (N'Government Mujib College, Lakshmipur Sadar',             N'সরকারি মুজিব কলেজ, লাকসাম সদর'),
    (N'Comilla Zilla School and College',                       N'কুমিল্লা জিলা স্কুল অ্যান্ড কলেজ'),
    (N'A. S. M. Abdur Rob Government College',                  N'এ. এস. এম. আবদুর রব সরকারি কলেজ'),
    (N'Bamni College, Noakhali',                                N'বামনী কলেজ, নোয়াখালী'),
    (N'Char Matua College',                                     N'চর মটুয়া কলেজ'),
    (N'Jalal Uddin College',                                    N'জালাল উদ্দিন কলেজ'),
    (N'Cumilla Girls'' Cadet College',                          N'কুমিল্লা গার্লস ক্যাডেট কলেজ'),
    (N'Bhabaniganj College',                                    N'ভবানীগঞ্জ কলেজ'),
    (N'Dr. Khandakar Mosharraf Hossain College',               N'ডা. খন্দকার মোশাররফ হোসেন কলেজ'),
    (N'Government Commercial Institute, Feni',                  N'সরকারি কমার্শিয়াল ইনস্টিটিউট, ফেনী'),
    (N'Khalilur Rahman Degree College',                         N'খলিলুর রহমান ডিগ্রি কলেজ'),
    (N'Titas College, Brahmanbaria',                            N'তিতাস কলেজ, ব্রাহ্মণবাড়িয়া'),
    (N'Sonaimuri College',                                      N'সোনাইমুড়ী কলেজ'),
    (N'Nimsar Junab Ali College',                               N'নিমসার জুনাব আলী কলেজ');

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
PRINT 'Cumilla Board college seed completed. Institutions under Cumilla Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
