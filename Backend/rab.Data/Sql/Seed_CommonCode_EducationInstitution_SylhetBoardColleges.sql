-- ============================================================================
-- Seed Education Institutions (Colleges under Sylhet Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Sylhet Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Sylhet Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Sylhet Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Government M. C. College, Sylhet',                       N'সরকারি এম. সি. কলেজ, সিলেট'),
    (N'Sylhet Government Women''s College',                     N'সিলেট সরকারি মহিলা কলেজ'),
    (N'Sylhet Government Alia Madrasha',                        N'সিলেট সরকারি আলিয়া মাদ্রাসা'),
    (N'Sylhet Cadet College',                                   N'সিলেট ক্যাডেট কলেজ'),
    (N'Sylhet Cantonment Public School and College',           N'সিলেট ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Sylhet Commerce College',                               N'সিলেট কমার্স কলেজ'),
    (N'Jalalabad Ragib-Rabeya Medical College',                N'জালালাবাদ রাগীব-রাবেয়া মেডিকেল কলেজ'),
    (N'Blue Bird School and College, Sylhet',                  N'ব্লু বার্ড স্কুল অ্যান্ড কলেজ, সিলেট'),
    (N'Osmani Medical College, Sylhet',                         N'ওসমানী মেডিকেল কলেজ, সিলেট'),
    (N'Golapganj Government College',                           N'গোলাপগঞ্জ সরকারি কলেজ'),
    (N'Beanibazar Government College',                          N'বিয়ানীবাজার সরকারি কলেজ'),
    (N'Kanaighat Government College',                           N'কানাইঘাট সরকারি কলেজ'),
    (N'Companiganj Government College, Sylhet',                 N'কোম্পানিগঞ্জ সরকারি কলেজ, সিলেট'),
    (N'Osmaninagar Government College',                         N'ওসমানীনগর সরকারি কলেজ'),
    (N'Bishwanath Government College',                          N'বিশ্বনাথ সরকারি কলেজ'),
    (N'Zakiganj Government College',                            N'জকিগঞ্জ সরকারি কলেজ'),
    (N'Fenchuganj Government College',                          N'ফেঞ্চুগঞ্জ সরকারি কলেজ'),
    (N'Balaganj Government College',                            N'বালাগঞ্জ সরকারি কলেজ'),
    (N'Sylhet Ideal School and College',                       N'সিলেট আইডিয়াল স্কুল অ্যান্ড কলেজ'),
    (N'Dakhin Surma Government College',                        N'দক্ষিণ সুরমা সরকারি কলেজ'),
    (N'Jaintapur Government College',                           N'জৈন্তাপুর সরকারি কলেজ'),
    (N'Government College, Moulvibazar',                        N'সরকারি কলেজ, মৌলভীবাজার'),
    (N'Moulvibazar Government Women''s College',                N'মৌলভীবাজার সরকারি মহিলা কলেজ'),
    (N'Srimangal Government College',                           N'শ্রীমঙ্গল সরকারি কলেজ'),
    (N'Kulaura Government College',                             N'কুলাউড়া সরকারি কলেজ'),
    (N'Rajnagar Government College',                            N'রাজনগর সরকারি কলেজ'),
    (N'Kamalganj Government College',                           N'কমলগঞ্জ সরকারি কলেজ'),
    (N'Barlekha Government College',                            N'বড়লেখা সরকারি কলেজ'),
    (N'Sreemangal Adarsha College',                            N'শ্রীমঙ্গল আদর্শ কলেজ'),
    (N'Juri Government College',                                N'জুড়ী সরকারি কলেজ'),
    (N'Government Brojo Mohan College, Habiganj',               N'সরকারি ব্রজ মোহন কলেজ, হবিগঞ্জ'),
    (N'Habiganj Government Women''s College',                   N'হবিগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Chunarughat Government College',                         N'চুনারুঘাট সরকারি কলেজ'),
    (N'Madhabpur Government College',                           N'মাধবপুর সরকারি কলেজ'),
    (N'Nabiganj Government College',                            N'নবীগঞ্জ সরকারি কলেজ'),
    (N'Baniachong Government College',                          N'বানিয়াচং সরকারি কলেজ'),
    (N'Ajmiriganj Government College',                          N'আজমিরীগঞ্জ সরকারি কলেজ'),
    (N'Lakhai Government College',                              N'লাখাই সরকারি কলেজ'),
    (N'Government College, Sunamganj',                          N'সরকারি কলেজ, সুনামগঞ্জ'),
    (N'Sunamganj Government Women''s College',                  N'সুনামগঞ্জ সরকারি মহিলা কলেজ'),
    (N'Chhatak Government College',                             N'ছাতক সরকারি কলেজ'),
    (N'Derai Government College',                               N'দেরাই সরকারি কলেজ'),
    (N'Dowarabazar Government College',                         N'দোয়ারাবাজার সরকারি কলেজ'),
    (N'Jagannathpur Government College',                        N'জগন্নাথপুর সরকারি কলেজ'),
    (N'Dharampasha Government College',                         N'ধর্মপাশা সরকারি কলেজ'),
    (N'Tahirpur Government College',                            N'তাহিরপুর সরকারি কলেজ'),
    (N'Bishwamvarpur Government College',                       N'বিশ্বম্ভরপুর সরকারি কলেজ'),
    (N'Shalla Government College',                              N'শাল্লা সরকারি কলেজ'),
    (N'Sylhet Model School and College',                       N'সিলেট মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Moulvibazar Model College',                             N'মৌলভীবাজার মডেল কলেজ'),
    (N'Habiganj Adhunik College',                              N'হবিগঞ্জ আধুনিক কলেজ'),
    (N'Sylhet Government Technical College',                    N'সিলেট সরকারি টেকনিক্যাল কলেজ'),
    (N'Wazir Ali Institute and College, Sylhet',               N'ওয়াজির আলি ইনস্টিটিউট অ্যান্ড কলেজ, সিলেট'),
    (N'Moulavibazar Adarsha College',                          N'মৌলভীবাজার আদর্শ কলেজ'),
    (N'Bahubal Government College',                             N'বাহুবল সরকারি কলেজ'),
    (N'Sunamganj Sadar College',                               N'সুনামগঞ্জ সদর কলেজ'),
    (N'Gowainghat Government College',                          N'গোয়াইনঘাট সরকারি কলেজ'),
    (N'Habiganj Agricultural College',                         N'হবিগঞ্জ কৃষি কলেজ'),
    (N'Sylhet Adarsha College',                                N'সিলেট আদর্শ কলেজ'),
    (N'Sayed Nasiruddin Degree College',                       N'সৈয়দ নাসিরউদ্দিন ডিগ্রি কলেজ'),
    (N'Jamalganj Government College',                           N'জামালগঞ্জ সরকারি কলেজ'),
    (N'Dakshin Surma Government College',                       N'দক্ষিণ সুরমা সরকারি কলেজ'),
    (N'Sylhet Polytechnic College',                            N'সিলেট পলিটেকনিক কলেজ'),
    (N'Rajnagar Degree College',                               N'রাজনগর ডিগ্রি কলেজ'),
    (N'Khadimpur Government College',                           N'খাদিমপুর সরকারি কলেজ'),
    (N'Habiganj Cantonment Public School and College',         N'হবিগঞ্জ ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'North East University College',                          N'নর্থ ইস্ট ইউনিভার্সিটি কলেজ'),
    (N'Madhyanagar Government College',                         N'মধ্যনগর সরকারি কলেজ'),
    (N'Sreemangal Government Mohila College',                   N'শ্রীমঙ্গল সরকারি মহিলা কলেজ'),
    (N'Shayestaganj Government College',                        N'শায়েস্তাগঞ্জ সরকারি কলেজ'),
    (N'Sylhet City College',                                    N'সিলেট সিটি কলেজ'),
    (N'Biswanath Mohila College',                               N'বিশ্বনাথ মহিলা কলেজ'),
    (N'Dirai Mohila College',                                   N'দিরাই মহিলা কলেজ'),
    (N'Habiganj Model College',                                 N'হবিগঞ্জ মডেল কলেজ'),
    (N'Kulaura Mohila College',                                 N'কুলাউড়া মহিলা কলেজ'),
    (N'Sylhet Shahjalal Ideal School and College',             N'সিলেট শাহজালাল আইডিয়াল স্কুল অ্যান্ড কলেজ');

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
PRINT 'Sylhet Board college seed completed. Institutions under Sylhet Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
