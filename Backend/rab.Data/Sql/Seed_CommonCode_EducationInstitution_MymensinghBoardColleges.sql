-- ============================================================================
-- Seed Education Institutions (Colleges under Mymensingh Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Mymensingh Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Mymensingh Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Mymensingh Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Ananda Mohan College, Mymensingh',                          N'আনন্দ মোহন কলেজ, ময়মনসিংহ'),
    (N'Mymensingh Government Women''s College',                     N'ময়মনসিংহ সরকারি মহিলা কলেজ'),
    (N'Mymensingh Zilla School and College',                       N'ময়মনসিংহ জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Cantonment Public School and College, Mymensingh',          N'ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ, ময়মনসিংহ'),
    (N'Advanced Residential Model College, Mymensingh',            N'এডভান্সড রেসিডেন্সিয়াল মডেল কলেজ, ময়মনসিংহ'),
    (N'Mymensingh Cadet College',                                  N'ময়মনসিংহ ক্যাডেট কলেজ'),
    (N'Agriculture University College, Mymensingh',                N'কৃষি বিশ্ববিদ্যালয় কলেজ, ময়মনসিংহ'),
    (N'Goforgaon Government College',                              N'গফরগাঁও সরকারি কলেজ'),
    (N'Trishal Government College',                                N'ত্রিশাল সরকারি কলেজ'),
    (N'Bhaluka Government College',                                N'ভালুকা সরকারি কলেজ'),
    (N'Phulpur Government College',                                N'ফুলপুর সরকারি কলেজ'),
    (N'Haluaghat Government College',                              N'হালুয়াঘাট সরকারি কলেজ'),
    (N'Nandail Government College',                                N'নান্দাইল সরকারি কলেজ'),
    (N'Muktagachha Government College',                            N'মুক্তাগাছা সরকারি কলেজ'),
    (N'Ishwarganj Government College',                             N'ঈশ্বরগঞ্জ সরকারি কলেজ'),
    (N'Gauripur Government College',                               N'গৌরীপুর সরকারি কলেজ'),
    (N'Fulbaria Government College',                               N'ফুলবাড়িয়া সরকারি কলেজ'),
    (N'Dhobaura Government College',                               N'ধোবাউড়া সরকারি কলেজ'),
    (N'Tarakanda Government College',                              N'তারাকান্দা সরকারি কলেজ'),
    (N'Mymensingh Model School and College',                       N'ময়মনসিংহ মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Mymensingh City College',                                   N'ময়মনসিংহ সিটি কলেজ'),
    (N'Valuka Adarsha College',                                    N'ভালুকা আদর্শ কলেজ'),
    (N'Mymensingh Commerce College',                               N'ময়মনসিংহ কমার্স কলেজ'),
    (N'Mymensingh Polytechnic Institute',                          N'ময়মনসিংহ পলিটেকনিক ইনস্টিটিউট'),
    (N'Pakundia Government College, Mymensingh',                    N'পাকুন্দিয়া সরকারি কলেজ, ময়মনসিংহ'),
    (N'Government Ashek Mahmud College, Jamalpur',                  N'সরকারি আশেক মাহমুদ কলেজ, জামালপুর'),
    (N'Jamalpur Government Women''s College',                       N'জামালপুর সরকারি মহিলা কলেজ'),
    (N'Melandaha Government College',                              N'মেলান্দহ সরকারি কলেজ'),
    (N'Islampur Government College',                               N'ইসলামপুর সরকারি কলেজ'),
    (N'Dewanganj Government College',                              N'দেওয়ানগঞ্জ সরকারি কলেজ'),
    (N'Sarishabari Government College',                            N'সরিষাবাড়ী সরকারি কলেজ'),
    (N'Madarganj Government College',                              N'মাদারগঞ্জ সরকারি কলেজ'),
    (N'Bakshiganj Government College',                            N'বকশীগঞ্জ সরকারি কলেজ'),
    (N'Jamalpur Adarsha College',                                  N'জামালপুর আদর্শ কলেজ'),
    (N'Jamalpur Zilla School and College',                         N'জামালপুর জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Government College, Sherpur',                               N'সরকারি কলেজ, শেরপুর'),
    (N'Sherpur Government Women''s College',                        N'শেরপুর সরকারি মহিলা কলেজ'),
    (N'Nalitabari Government College',                             N'নালিতাবাড়ী সরকারি কলেজ'),
    (N'Nakla Government College',                                  N'নকলা সরকারি কলেজ'),
    (N'Sreebardi Government College',                              N'শ্রীবরদী সরকারি কলেজ'),
    (N'Jhenaigati Government College',                             N'ঝিনাইগাতী সরকারি কলেজ'),
    (N'Sherpur Adarsha College',                                   N'শেরপুর আদর্শ কলেজ'),
    (N'Government College, Netrokona',                             N'সরকারি কলেজ, নেত্রকোণা'),
    (N'Netrokona Government Women''s College',                      N'নেত্রকোণা সরকারি মহিলা কলেজ'),
    (N'Mohanganj Government College',                              N'মোহনগঞ্জ সরকারি কলেজ'),
    (N'Kendua Government College',                                 N'কেন্দুয়া সরকারি কলেজ'),
    (N'Atpara Government College',                                 N'আটপাড়া সরকারি কলেজ'),
    (N'Barhatta Government College',                               N'বারহাট্টা সরকারি কলেজ'),
    (N'Durgapur Government College, Netrokona',                     N'দুর্গাপুর সরকারি কলেজ, নেত্রকোণা'),
    (N'Kalmakanda Government College',                             N'কলমাকান্দা সরকারি কলেজ'),
    (N'Khaliajuri Government College',                             N'খালিয়াজুড়ি সরকারি কলেজ'),
    (N'Madan Government College',                                  N'মদন সরকারি কলেজ'),
    (N'Purbadhala Government College',                             N'পূর্বধলা সরকারি কলেজ'),
    (N'Netrokona Model College',                                   N'নেত্রকোণা মডেল কলেজ'),
    (N'Jamalpur City College',                                     N'জামালপুর সিটি কলেজ'),
    (N'Mymensingh Ideal College',                                  N'ময়মনসিংহ আইডিয়াল কলেজ'),
    (N'Sherpur City College',                                      N'শেরপুর সিটি কলেজ'),
    (N'Netrokona Adarsha College',                                 N'নেত্রকোণা আদর্শ কলেজ'),
    (N'Mymensingh Government Laboratory High School and College',   N'ময়মনসিংহ সরকারি ল্যাবরেটরি উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Jamalpur Model College',                                    N'জামালপুর মডেল কলেজ'),
    (N'Shambhuganj Government College',                            N'সাম্ভুগঞ্জ সরকারি কলেজ'),
    (N'Netrokona Mohila College',                                  N'নেত্রকোণা মহিলা কলেজ'),
    (N'Haluaghat Mohila College',                                  N'হালুয়াঘাট মহিলা কলেজ'),
    (N'Jamalpur Government Technical College',                      N'জামালপুর সরকারি টেকনিক্যাল কলেজ'),
    (N'Sherpur Model College',                                     N'শেরপুর মডেল কলেজ'),
    (N'Roshulpur Government College',                              N'রসুলপুর সরকারি কলেজ'),
    (N'Haor Area Government College',                              N'হাওর এলাকা সরকারি কলেজ'),
    (N'Char Nilakshmia Government College',                        N'চর নীলক্ষ্মিয়া সরকারি কলেজ'),
    (N'Jamuna Mohila College',                                     N'যমুনা মহিলা কলেজ'),
    (N'Mymensingh Sangram College',                                N'ময়মনসিংহ সংগ্রাম কলেজ'),
    (N'Sherpur Commerce College',                                  N'শেরপুর কমার্স কলেজ'),
    (N'Kendua Mohila College',                                     N'কেন্দুয়া মহিলা কলেজ'),
    (N'Mymensingh Girls Cadet College',                            N'ময়মনসিংহ গার্লস ক্যাডেট কলেজ');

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
PRINT 'Mymensingh Board college seed completed. Institutions under Mymensingh Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
