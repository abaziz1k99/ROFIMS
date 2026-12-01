-- ============================================================================
-- Seed Education Institutions (Colleges under Jashore Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Jessore Education Board' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- NOTE: institution-type seed uses 'Jessore Education Board' as the EN spelling.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

DECLARE @ParentId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'Jessore Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Jessore Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Government Michael Madhusudan College, Jashore',         N'সরকারি মাইকেল মধুসূদন কলেজ, যশোর'),
    (N'Jashore Government Women''s College',                    N'যশোর সরকারি মহিলা কলেজ'),
    (N'Jashore Government City College',                        N'যশোর সরকারি সিটি কলেজ'),
    (N'Jashore Cantonment College',                            N'যশোর ক্যান্টনমেন্ট কলেজ'),
    (N'BAF Shaheen College, Jashore',                          N'বিএএফ শাহীন কলেজ, যশোর'),
    (N'Manirampur Government College',                          N'মনিরামপুর সরকারি কলেজ'),
    (N'Chaugachha Government College',                          N'চৌগাছা সরকারি কলেজ'),
    (N'Abhaynagar Government College',                          N'অভয়নগর সরকারি কলেজ'),
    (N'Bagherpara Government College',                          N'বাঘারপাড়া সরকারি কলেজ'),
    (N'Jhikargachha Government College',                        N'ঝিকরগাছা সরকারি কলেজ'),
    (N'Keshabpur Government College',                           N'কেশবপুর সরকারি কলেজ'),
    (N'Sharsha Government College',                             N'শার্শা সরকারি কলেজ'),
    (N'Government Brojolal College, Khulna',                    N'সরকারি ব্রজলাল কলেজ, খুলনা'),
    (N'Khulna Government Women''s College',                     N'খুলনা সরকারি মহিলা কলেজ'),
    (N'Khulna Cantonment College',                             N'খুলনা ক্যান্টনমেন্ট কলেজ'),
    (N'Khulna Zilla School and College',                       N'খুলনা জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Azam Khan Commerce College, Khulna',                    N'আজম খান কমার্স কলেজ, খুলনা'),
    (N'Dumuria Government College',                             N'ডুমুরিয়া সরকারি কলেজ'),
    (N'Paikgachha Government College',                          N'পাইকগাছা সরকারি কলেজ'),
    (N'Koyra Government College',                               N'কয়রা সরকারি কলেজ'),
    (N'Dacope Government College',                              N'দাকোপ সরকারি কলেজ'),
    (N'Government College, Satkhira',                           N'সরকারি কলেজ, সাতক্ষীরা'),
    (N'Satkhira Government Women''s College',                   N'সাতক্ষীরা সরকারি মহিলা কলেজ'),
    (N'Tala Government College',                                N'তালা সরকারি কলেজ'),
    (N'Kalaroa Government College',                            N'কলারোয়া সরকারি কলেজ'),
    (N'Assasuni Government College',                            N'আশাশুনি সরকারি কলেজ'),
    (N'Shyamnagar Government College',                          N'শ্যামনগর সরকারি কলেজ'),
    (N'Government P. C. College, Bagerhat',                     N'সরকারি পি. সি. কলেজ, বাগেরহাট'),
    (N'Bagerhat Government Women''s College',                   N'বাগেরহাট সরকারি মহিলা কলেজ'),
    (N'Mollahat Government College',                            N'মোল্লাহাট সরকারি কলেজ'),
    (N'Morrelganj Government College',                          N'মোরেলগঞ্জ সরকারি কলেজ'),
    (N'Government Victoria College, Narail',                    N'সরকারি ভিক্টোরিয়া কলেজ, নড়াইল'),
    (N'Narail Government Women''s College',                     N'নড়াইল সরকারি মহিলা কলেজ'),
    (N'Lohagara Government College, Narail',                    N'লোহাগড়া সরকারি কলেজ, নড়াইল'),
    (N'Government Hosenuddin College, Magura',                  N'সরকারি হোসেন উদ্দিন কলেজ, মাগুরা'),
    (N'Magura Government Women''s College',                     N'মাগুরা সরকারি মহিলা কলেজ'),
    (N'Mohammadpur Government College',                         N'মোহাম্মদপুর সরকারি কলেজ'),
    (N'Sreepur Government College, Magura',                     N'শ্রীপুর সরকারি কলেজ, মাগুরা'),
    (N'Government K. C. College, Jhenaidah',                    N'সরকারি কে. সি. কলেজ, ঝিনাইদহ'),
    (N'Jhenaidah Government Women''s College',                  N'ঝিনাইদহ সরকারি মহিলা কলেজ'),
    (N'Kaliganj Government College, Jhenaidah',                 N'কালীগঞ্জ সরকারি কলেজ, ঝিনাইদহ'),
    (N'Kotchandpur Government College',                         N'কোটচাঁদপুর সরকারি কলেজ'),
    (N'Maheshpur Government College',                           N'মহেশপুর সরকারি কলেজ'),
    (N'Government College, Kushtia',                            N'সরকারি কলেজ, কুষ্টিয়া'),
    (N'Kushtia Government Women''s College',                    N'কুষ্টিয়া সরকারি মহিলা কলেজ'),
    (N'Kushtia Zilla School and College',                      N'কুষ্টিয়া জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Khoksa Government College',                              N'খোকসা সরকারি কলেজ'),
    (N'Kumarkhali Government College',                          N'কুমারখালী সরকারি কলেজ'),
    (N'Bheramara Government College',                           N'ভেড়ামারা সরকারি কলেজ'),
    (N'Mirpur Government College, Kushtia',                     N'মিরপুর সরকারি কলেজ, কুষ্টিয়া'),
    (N'Government College, Chuadanga',                          N'সরকারি কলেজ, চুয়াডাঙ্গা'),
    (N'Chuadanga Government Women''s College',                  N'চুয়াডাঙ্গা সরকারি মহিলা কলেজ'),
    (N'Alamdanga Government College',                           N'আলমডাঙ্গা সরকারি কলেজ'),
    (N'Damurhuda Government College',                           N'দামুড়হুদা সরকারি কলেজ'),
    (N'Government College, Meherpur',                           N'সরকারি কলেজ, মেহেরপুর'),
    (N'Meherpur Government Women''s College',                   N'মেহেরপুর সরকারি মহিলা কলেজ'),
    (N'Gangni Government College',                              N'গাংনী সরকারি কলেজ'),
    (N'Mujibnagar Government College',                          N'মুজিবনগর সরকারি কলেজ'),
    (N'Fakirhat Government College',                            N'ফকিরহাট সরকারি কলেজ'),
    (N'Rampal Government College',                              N'রামপাল সরকারি কলেজ'),
    (N'Batiaghata Government College',                          N'বটিয়াঘাটা সরকারি কলেজ'),
    (N'Kaliganj Government College, Satkhira',                  N'কালীগঞ্জ সরকারি কলেজ, সাতক্ষীরা'),
    (N'Kalia Government College',                               N'কালিয়া সরকারি কলেজ'),
    (N'Kachua Government College, Bagerhat',                    N'কচুয়া সরকারি কলেজ, বাগেরহাট'),
    (N'Harinakunda Government College',                         N'হরিণাকুণ্ডু সরকারি কলেজ'),
    (N'Daulatpur Government College, Kushtia',                  N'দৌলতপুর সরকারি কলেজ, কুষ্টিয়া'),
    (N'Jashore Model School and College',                       N'যশোর মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Naragati Government College',                            N'নড়াগাতী সরকারি কলেজ'),
    (N'Jibannagar Government College',                          N'জীবননগর সরকারি কলেজ'),
    (N'Debhata Government College',                             N'দেবহাটা সরকারি কলেজ'),
    (N'Rupsa Government College',                               N'রূপসা সরকারি কলেজ'),
    (N'Chitalmari Government College',                          N'চিতলমারী সরকারি কলেজ'),
    (N'Shailkupa Government College',                           N'শৈলকুপা সরকারি কলেজ'),
    (N'Shalikha Government College',                            N'শালিখা সরকারি কলেজ'),
    (N'Terokhada Government College',                           N'তেরখাদা সরকারি কলেজ'),
    (N'Mongla Government College',                              N'মোংলা সরকারি কলেজ');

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
PRINT 'Jashore Board college seed completed. Institutions under Jashore Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
