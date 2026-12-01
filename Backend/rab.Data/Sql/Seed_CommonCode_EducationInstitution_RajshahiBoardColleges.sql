-- ============================================================================
-- Seed Education Institutions (Colleges under Rajshahi Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Rajshahi Education Board' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

DECLARE @ParentId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'Rajshahi Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Rajshahi Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Rajshahi College',                                       N'রাজশাহী কলেজ'),
    (N'Rajshahi Government City College',                       N'রাজশাহী সরকারি সিটি কলেজ'),
    (N'Rajshahi Government Women''s College',                   N'রাজশাহী সরকারি মহিলা কলেজ'),
    (N'New Government Degree College, Rajshahi',                N'নিউ সরকারি ডিগ্রি কলেজ, রাজশাহী'),
    (N'Rajshahi Cadet College',                                 N'রাজশাহী ক্যাডেট কলেজ'),
    (N'Shah Mokhdum College, Rajshahi',                         N'শাহ মখদুম কলেজ, রাজশাহী'),
    (N'Bangabandhu College, Rajshahi',                          N'বঙ্গবন্ধু কলেজ, রাজশাহী'),
    (N'Rajshahi Government Model School and College',           N'রাজশাহী সরকারি মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Motihar Government College',                             N'মতিহার সরকারি কলেজ'),
    (N'Rajshahi Collegiate School and College',                N'রাজশাহী কলেজিয়েট স্কুল অ্যান্ড কলেজ'),
    (N'Mohanpur Government College',                            N'মোহনপুর সরকারি কলেজ'),
    (N'Godagari Government College',                            N'গোদাগাড়ী সরকারি কলেজ'),
    (N'Tanore Government College',                              N'তানোর সরকারি কলেজ'),
    (N'Puthia Government College',                              N'পুঠিয়া সরকারি কলেজ'),
    (N'Bagmara Government College',                             N'বাগমারা সরকারি কলেজ'),
    (N'Charghat Government College',                            N'চারঘাট সরকারি কলেজ'),
    (N'Durgapur Government College',                            N'দুর্গাপুর সরকারি কলেজ'),
    (N'Government Azizul Haque College, Bogura',                N'সরকারি আজিজুল হক কলেজ, বগুড়া'),
    (N'Government Shah Sultan College, Bogura',                 N'সরকারি শাহ সুলতান কলেজ, বগুড়া'),
    (N'Bogura Government Women''s College',                     N'বগুড়া সরকারি মহিলা কলেজ'),
    (N'Bogura Cantonment Public School and College',           N'বগুড়া ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Armed Police Battalion School and College, Bogura',     N'আর্মড পুলিশ ব্যাটালিয়ন স্কুল অ্যান্ড কলেজ, বগুড়া'),
    (N'Shibganj Government College',                            N'শিবগঞ্জ সরকারি কলেজ'),
    (N'Sherpur Government College, Bogura',                     N'শেরপুর সরকারি কলেজ, বগুড়া'),
    (N'Kahaloo Government College',                             N'কাহালু সরকারি কলেজ'),
    (N'Nandigram Government College',                           N'নন্দীগ্রাম সরকারি কলেজ'),
    (N'Dhunat Government College',                              N'ধুনট সরকারি কলেজ'),
    (N'Government Naogaon College',                             N'সরকারি নওগাঁ কলেজ'),
    (N'Naogaon Government Women''s College',                    N'নওগাঁ সরকারি মহিলা কলেজ'),
    (N'Manda Government College',                               N'মান্দা সরকারি কলেজ'),
    (N'Raninagar Government College',                           N'রানীনগর সরকারি কলেজ'),
    (N'Badalgachhi Government College',                         N'বদলগাছী সরকারি কলেজ'),
    (N'Government College, Natore',                             N'সরকারি কলেজ, নাটোর'),
    (N'Natore Government Women''s College',                     N'নাটোর সরকারি মহিলা কলেজ'),
    (N'Baraigram Government College',                           N'বাগাতিপাড়া সরকারি কলেজ'),
    (N'Singra Government College',                              N'সিংড়া সরকারি কলেজ'),
    (N'Government College, Chapai Nawabganj',                   N'সরকারি কলেজ, চাঁপাইনবাবগঞ্জ'),
    (N'Chapai Nawabganj Government Women''s College',           N'চাঁপাইনবাবগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Shibganj Degree College, Chapai Nawabganj',             N'শিবগঞ্জ ডিগ্রি কলেজ, চাঁপাইনবাবগঞ্জ'),
    (N'Government Edward College, Pabna',                       N'সরকারি এডওয়ার্ড কলেজ, পাবনা'),
    (N'Pabna Government Women''s College',                      N'পাবনা সরকারি মহিলা কলেজ'),
    (N'Ishwardi Government College',                            N'ঈশ্বরদী সরকারি কলেজ'),
    (N'Bera Government College',                                N'বেড়া সরকারি কলেজ'),
    (N'Sujanagar Government College',                           N'সুজানগর সরকারি কলেজ'),
    (N'Government Victoria College, Sirajganj',                 N'সরকারি ভিক্টোরিয়া কলেজ, সিরাজগঞ্জ'),
    (N'Sirajganj Government Women''s College',                  N'সিরাজগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Belkuchi Government College',                            N'বেলকুচি সরকারি কলেজ'),
    (N'Ullapara Government College',                            N'উল্লাপাড়া সরকারি কলেজ'),
    (N'Kazipur Government College',                             N'কাজীপুর সরকারি কলেজ'),
    (N'Chauhali Government College',                            N'চৌহালি সরকারি কলেজ'),
    (N'Government College, Joypurhat',                          N'সরকারি কলেজ, জয়পুরহাট'),
    (N'Joypurhat Government Women''s College',                  N'জয়পুরহাট সরকারি মহিলা কলেজ'),
    (N'Akkelpur Government College',                            N'আক্কেলপুর সরকারি কলেজ'),
    (N'Khetlal Government College',                             N'ক্ষেতলাল সরকারি কলেজ'),
    (N'Rajshahi Adarsha Government College',                    N'রাজশাহী আদর্শ সরকারি কলেজ'),
    (N'Bogura Zilla School and College',                        N'বগুড়া জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Adamdighi Government College',                           N'আদমদীঘি সরকারি কলেজ'),
    (N'Atrai Government College',                               N'আত্রাই সরকারি কলেজ'),
    (N'Niamatpur Government College',                           N'নিয়ামতপুর সরকারি কলেজ'),
    (N'Sapahar Government College',                             N'সাপাহার সরকারি কলেজ'),
    (N'Atghoria Government College',                            N'আটঘরিয়া সরকারি কলেজ'),
    (N'Raiganj Government College',                             N'রায়গঞ্জ সরকারি কলেজ'),
    (N'Tarash Government College',                              N'তাড়াশ সরকারি কলেজ'),
    (N'Bagha Government College',                               N'বাঘা সরকারি কলেজ'),
    (N'Nachole Government College',                             N'নাচোল সরকারি কলেজ'),
    (N'Lalpur Government College',                              N'লালপুর সরকারি কলেজ'),
    (N'Gabtoli Government College',                             N'গাবতলী সরকারি কলেজ'),
    (N'Sonatala Government College',                            N'সোনাতলা সরকারি কলেজ'),
    (N'Rajshahi Commerce College',                             N'রাজশাহী কমার্স কলেজ'),
    (N'Patnitala Government College',                           N'পত্নীতলা সরকারি কলেজ'),
    (N'Faridpur Government College, Pabna',                     N'ফরিদপুর সরকারি কলেজ, পাবনা'),
    (N'Shahzadpur Government College',                          N'শাহজাদপুর সরকারি কলেজ'),
    (N'Bholahat Government College',                            N'ভোলাহাট সরকারি কলেজ'),
    (N'Porsha Government College',                              N'পোরশা সরকারি কলেজ'),
    (N'Bogura Adarsha College',                                 N'বগুড়া আদর্শ কলেজ'),
    (N'Santhia Government College',                             N'সাঁথিয়া সরকারি কলেজ'),
    (N'Gurudaspur Government College',                          N'গুরুদাসপুর সরকারি কলেজ'),
    (N'Panchbibi Government College',                           N'পাঁচবিবি সরকারি কলেজ'),
    (N'Sirajganj Govt. Technical School and College',          N'সিরাজগঞ্জ সরকারি কারিগরি স্কুল অ্যান্ড কলেজ'),
    (N'Mohadevpur Government College',                          N'মহাদেবপুর সরকারি কলেজ'),
    (N'Rajshahi Cantonment Board School and College',          N'রাজশাহী ক্যান্টনমেন্ট বোর্ড স্কুল অ্যান্ড কলেজ'),
    (N'Naldanga Government College',                            N'নলডাঙ্গা সরকারি কলেজ'),
    (N'Gomastapur Government College',                          N'গোমস্তাপুর সরকারি কলেজ'),
    (N'Chatmohar Government College',                           N'চাটমোহর সরকারি কলেজ'),
    (N'Rajshahi Ideal School and College',                      N'রাজশাহী আইডিয়াল স্কুল অ্যান্ড কলেজ'),
    (N'Shajahanpur Government College',                         N'শাজাহানপুর সরকারি কলেজ'),
    (N'Enayetpur Government College',                           N'এনায়েতপুর সরকারি কলেজ'),
    (N'Dhamoirhat Government College',                          N'ধামইরহাট সরকারি কলেজ'),
    (N'Kalai Government College',                               N'কালাই সরকারি কলেজ'),
    (N'Bhangura Government College',                            N'ভাঙ্গুড়া সরকারি কলেজ'),
    (N'Rajshahi Polytechnic Institute College',                N'রাজশাহী পলিটেকনিক ইনস্টিটিউট কলেজ');

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitution', c.NameEN, MAX(c.NameBN), 1, @ParentId, MIN(c.SortOrder), 1, @User, @Now, @User, @Now
FROM @Colleges c
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode e
    WHERE e.CodeType = 'EducationInstitution'
      AND e.ParentCodeId = @ParentId
      AND e.CodeValueEN = c.NameEN
)
GROUP BY c.NameEN;

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode
                      WHERE CodeType = 'EducationInstitution' AND ParentCodeId = @ParentId);
PRINT 'Rajshahi Board college seed completed. Institutions under Rajshahi Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
