-- ============================================================================
-- Seed Education Institutions (Colleges under Dinajpur Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Dinajpur Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Dinajpur Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Dinajpur Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Government College, Dinajpur',                           N'সরকারি কলেজ, দিনাজপুর'),
    (N'Dinajpur Government Women''s College',                   N'দিনাজপুর সরকারি মহিলা কলেজ'),
    (N'Dinajpur Cadet College',                                 N'দিনাজপুর ক্যাডেট কলেজ'),
    (N'Dinajpur Zilla School and College',                      N'দিনাজপুর জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Government Commercial Institute, Dinajpur',              N'সরকারি কমার্শিয়াল ইনস্টিটিউট, দিনাজপুর'),
    (N'Birampur Government College',                            N'বিরামপুর সরকারি কলেজ'),
    (N'Birganj Government College',                             N'বীরগঞ্জ সরকারি কলেজ'),
    (N'Parbatipur Government College',                          N'পার্বতীপুর সরকারি কলেজ'),
    (N'Nawabganj Government College, Dinajpur',                 N'নবাবগঞ্জ সরকারি কলেজ, দিনাজপুর'),
    (N'Fulbari Government College',                             N'ফুলবাড়ী সরকারি কলেজ'),
    (N'Ghoraghat Government College',                           N'ঘোড়াঘাট সরকারি কলেজ'),
    (N'Kaharole Government College',                            N'কাহারোল সরকারি কলেজ'),
    (N'Government Carmen College, Rangpur',                     N'সরকারি কারমাইকেল কলেজ, রংপুর'),
    (N'Rangpur Government Women''s College',                    N'রংপুর সরকারি মহিলা কলেজ'),
    (N'Rangpur Cadet College',                                  N'রংপুর ক্যাডেট কলেজ'),
    (N'Rangpur Zilla School and College',                       N'রংপুর জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Rangpur City College',                                   N'রংপুর সিটি কলেজ'),
    (N'Rangpur Cantonment Public School and College',          N'রংপুর ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Badarganj Government College',                           N'বদরগঞ্জ সরকারি কলেজ'),
    (N'Gangachara Government College',                          N'গঙ্গাচড়া সরকারি কলেজ'),
    (N'Mithapukur Government College',                          N'মিঠাপুকুর সরকারি কলেজ'),
    (N'Pirganj Government College, Rangpur',                    N'পীরগঞ্জ সরকারি কলেজ, রংপুর'),
    (N'Kaunia Government College',                              N'কাউনিয়া সরকারি কলেজ'),
    (N'Taraganj Government College',                            N'তারাগঞ্জ সরকারি কলেজ'),
    (N'Government College, Kurigram',                           N'সরকারি কলেজ, কুড়িগ্রাম'),
    (N'Kurigram Government Women''s College',                   N'কুড়িগ্রাম সরকারি মহিলা কলেজ'),
    (N'Ulipur Government College',                              N'উলিপুর সরকারি কলেজ'),
    (N'Nageshwari Government College',                          N'নাগেশ্বরী সরকারি কলেজ'),
    (N'Rajarhat Government College',                            N'রাজারহাট সরকারি কলেজ'),
    (N'Rowmari Government College',                             N'রৌমারী সরকারি কলেজ'),
    (N'Government College, Lalmonirhat',                        N'সরকারি কলেজ, লালমনিরহাট'),
    (N'Lalmonirhat Government Women''s College',                N'লালমনিরহাট সরকারি মহিলা কলেজ'),
    (N'Aditmari Government College',                            N'আদিতমারী সরকারি কলেজ'),
    (N'Kaliganj Government College, Lalmonirhat',               N'কালীগঞ্জ সরকারি কলেজ, লালমনিরহাট'),
    (N'Hatibandha Government College',                          N'হাতীবান্ধা সরকারি কলেজ'),
    (N'Government College, Gaibandha',                          N'সরকারি কলেজ, গাইবান্ধা'),
    (N'Gaibandha Government Women''s College',                  N'গাইবান্ধা সরকারি মহিলা কলেজ'),
    (N'Palashbari Government College',                          N'পলাশবাড়ী সরকারি কলেজ'),
    (N'Gobindaganj Government College',                         N'গোবিন্দগঞ্জ সরকারি কলেজ'),
    (N'Sundarganj Government College',                          N'সুন্দরগঞ্জ সরকারি কলেজ'),
    (N'Saghata Government College',                             N'সাঘাটা সরকারি কলেজ'),
    (N'Government College, Nilphamari',                         N'সরকারি কলেজ, নীলফামারী'),
    (N'Nilphamari Government Women''s College',                 N'নীলফামারী সরকারি মহিলা কলেজ'),
    (N'Saidpur Government Science College',                     N'সৈয়দপুর সরকারি বিজ্ঞান কলেজ'),
    (N'Jaldhaka Government College',                            N'জলঢাকা সরকারি কলেজ'),
    (N'Kishoreganj Government College, Nilphamari',             N'কিশোরগঞ্জ সরকারি কলেজ, নীলফামারী'),
    (N'Dimla Government College',                               N'ডিমলা সরকারি কলেজ'),
    (N'Government College, Thakurgaon',                         N'সরকারি কলেজ, ঠাকুরগাঁও'),
    (N'Thakurgaon Government Women''s College',                 N'ঠাকুরগাঁও সরকারি মহিলা কলেজ'),
    (N'Pirganj Government College, Thakurgaon',                 N'পীরগঞ্জ সরকারি কলেজ, ঠাকুরগাঁও'),
    (N'Baliadangi Government College',                          N'বালিয়াডাঙ্গী সরকারি কলেজ'),
    (N'Ranisankail Government College',                         N'রাণীশংকৈল সরকারি কলেজ'),
    (N'Government College, Panchagarh',                         N'সরকারি কলেজ, পঞ্চগড়'),
    (N'Panchagarh Government Women''s College',                 N'পঞ্চগড় সরকারি মহিলা কলেজ'),
    (N'Tetulia Government College',                             N'তেঁতুলিয়া সরকারি কলেজ'),
    (N'Atwari Government College',                              N'আটোয়ারী সরকারি কলেজ'),
    (N'Debiganj Government College',                            N'দেবীগঞ্জ সরকারি কলেজ'),
    (N'Chirirbandar Government College',                        N'চিরিরবন্দর সরকারি কলেজ'),
    (N'Rangpur Commerce College',                              N'রংপুর কমার্স কলেজ'),
    (N'Chilmari Government College',                            N'চিলমারী সরকারি কলেজ'),
    (N'Fulchhari Government College',                           N'ফুলছড়ি সরকারি কলেজ'),
    (N'Domar Government College',                               N'ডোমার সরকারি কলেজ'),
    (N'Patgram Government College',                             N'পাটগ্রাম সরকারি কলেজ'),
    (N'Hakimpur Government College',                            N'হাকিমপুর সরকারি কলেজ'),
    (N'Pirgachha Government College',                           N'পীরগাছা সরকারি কলেজ'),
    (N'Haripur Government College',                             N'হরিপুর সরকারি কলেজ'),
    (N'Bhurungamari Government College',                        N'ভুরুঙ্গামারী সরকারি কলেজ'),
    (N'Dinajpur Adarsha College',                               N'দিনাজপুর আদর্শ কলেজ'),
    (N'Rangpur Model School and College',                       N'রংপুর মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Saidpur Government College',                             N'সৈয়দপুর সরকারি কলেজ'),
    (N'Boda Government College',                                N'বোদা সরকারি কলেজ'),
    (N'Thakurgaon Adarsha College',                             N'ঠাকুরগাঁও আদর্শ কলেজ');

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
PRINT 'Dinajpur Board college seed completed. Institutions under Dinajpur Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
