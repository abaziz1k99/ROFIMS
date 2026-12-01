-- ============================================================================
-- Seed Education Institutions (Colleges under Chattogram Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Chattogram Education Board' EducationInstitutionType row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationInstitutionType.sql to have run first.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

-- Resolve 'Chattogram Education Board' institution-type as the parent
DECLARE @ParentId INT = (
    SELECT TOP 1 CodeId FROM dbo.CommonCode
    WHERE OrgId = @OrgId
      AND CodeType = 'EducationInstitutionType'
      AND CodeValueEN = N'Chattogram Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Chattogram Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Chittagong College',                                     N'চট্টগ্রাম কলেজ'),
    (N'Government Hazi Muhammad Mohsin College',                N'সরকারি হাজী মুহাম্মদ মহসিন কলেজ'),
    (N'Chittagong Government Women''s College',                 N'চট্টগ্রাম সরকারি মহিলা কলেজ'),
    (N'Government City College, Chattogram',                    N'সরকারি সিটি কলেজ, চট্টগ্রাম'),
    (N'Government Commerce College, Chattogram',                N'সরকারি কমার্স কলেজ, চট্টগ্রাম'),
    (N'Chittagong Cantonment Public College',                  N'চট্টগ্রাম ক্যান্টনমেন্ট পাবলিক কলেজ'),
    (N'BAF Shaheen College, Patenga',                          N'বিএএফ শাহীন কলেজ, পতেঙ্গা'),
    (N'Ispahani Public School and College, Chattogram',        N'ইস্পাহানি পাবলিক স্কুল অ্যান্ড কলেজ, চট্টগ্রাম'),
    (N'Agrabad Mohila College',                                N'আগ্রাবাদ মহিলা কলেজ'),
    (N'Omargani M. E. S. College',                             N'ওমরগণি এম.ই.এস. কলেজ'),
    (N'Mahila College, Enayet Bazar',                          N'মহিলা কলেজ, এনায়েত বাজার'),
    (N'Chittagong Cadet College',                              N'চট্টগ্রাম ক্যাডেট কলেজ'),
    (N'Navy Anchorage School and College, Chattogram',         N'নেভি অ্যাঙ্করেজ স্কুল অ্যান্ড কলেজ, চট্টগ্রাম'),
    (N'Hazera Taju Degree College',                            N'হাজেরা-তাজু ডিগ্রি কলেজ'),
    (N'Chittagong Model School and College',                   N'চট্টগ্রাম মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Hathazari Government College',                          N'হাটহাজারী সরকারি কলেজ'),
    (N'Fatikchhari Government College',                        N'ফটিকছড়ি সরকারি কলেজ'),
    (N'Raozan Government College',                             N'রাউজান সরকারি কলেজ'),
    (N'Patiya Government College',                             N'পটিয়া সরকারি কলেজ'),
    (N'Chandanaish Government College',                        N'চন্দনাইশ সরকারি কলেজ'),
    (N'Satkania Government College',                           N'সাতকানিয়া সরকারি কলেজ'),
    (N'Banshkhali Government College',                         N'বাঁশখালী সরকারি কলেজ'),
    (N'Anwara Government College',                             N'আনোয়ারা সরকারি কলেজ'),
    (N'Mirsharai Government College',                          N'মিরসরাই সরকারি কলেজ'),
    (N'Sandwip Government College',                            N'সন্দ্বীপ সরকারি কলেজ'),
    (N'Sitakunda Government College',                          N'সীতাকুণ্ড সরকারি কলেজ'),
    (N'Boalkhali Government College',                          N'বোয়ালখালী সরকারি কলেজ'),
    (N'Lohagara Government College',                           N'লোহাগাড়া সরকারি কলেজ'),
    (N'Karnaphuli Government College',                         N'কর্ণফুলী সরকারি কলেজ'),
    (N'Chandgaon Government College',                          N'চান্দগাঁও সরকারি কলেজ'),
    (N'Pahartali Government College',                          N'পাহাড়তলী সরকারি কলেজ'),
    (N'Chittagong Ideal School and College',                  N'চট্টগ্রাম আইডিয়াল স্কুল অ্যান্ড কলেজ'),
    (N'Asian University for Women',                            N'এশিয়ান ইউনিভার্সিটি ফর উইমেন'),
    (N'Chittagong Government Polytechnic Institute',           N'চট্টগ্রাম সরকারি পলিটেকনিক ইনস্টিটিউট'),
    (N'Khulshi Model School and College',                      N'খুলশী মডেল স্কুল অ্যান্ড কলেজ'),
    (N'National Public School and College',                    N'ন্যাশনাল পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Chittagong University College',                         N'চট্টগ্রাম বিশ্ববিদ্যালয় কলেজ'),
    (N'Mirzapur Cantonment Public School and College',         N'মির্জাপুর ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Rahmatullah Model College',                             N'রহমতুল্লাহ মডেল কলেজ'),
    (N'South Chittagong Government College',                   N'দক্ষিণ চট্টগ্রাম সরকারি কলেজ'),
    (N'Jubilee Road Government College',                       N'জুবিলি রোড সরকারি কলেজ'),
    (N'Nasirabad Government Boys'' High School and College',   N'নাসিরাবাদ সরকারি বালক উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Government Dr. Khastgir Girls'' School and College',    N'সরকারি ড. খাস্তগীর বালিকা উচ্চ বিদ্যালয় ও কলেজ'),
    (N'Bayazid Bostami College',                              N'বায়েজিদ বোস্তামি কলেজ'),
    (N'Chittagong Commerce College',                          N'চট্টগ্রাম কমার্স কলেজ'),
    (N'International Islamic University Chittagong College',   N'আন্তর্জাতিক ইসলামী বিশ্ববিদ্যালয় চট্টগ্রাম কলেজ'),
    (N'Government Muktijoddha College, Chattogram',            N'সরকারি মুক্তিযোদ্ধা কলেজ, চট্টগ্রাম'),
    (N'Chittagong Residential Model College',                 N'চট্টগ্রাম রেসিডেন্সিয়াল মডেল কলেজ'),
    (N'Chittagong Science College',                           N'চট্টগ্রাম বিজ্ঞান কলেজ'),
    (N'Dampara Police Lines School and College',              N'দামপাড়া পুলিশ লাইনস স্কুল অ্যান্ড কলেজ'),
    (N'Cox''s Bazar Government College',                       N'কক্সবাজার সরকারি কলেজ'),
    (N'Cox''s Bazar Government Women''s College',              N'কক্সবাজার সরকারি মহিলা কলেজ'),
    (N'Chakaria Government College',                           N'চকরিয়া সরকারি কলেজ'),
    (N'Teknaf Government College',                             N'টেকনাফ সরকারি কলেজ'),
    (N'Ukhia Government College',                              N'উখিয়া সরকারি কলেজ'),
    (N'Ramu Government College',                               N'রামু সরকারি কলেজ'),
    (N'Maheshkhali Government College',                        N'মহেশখালী সরকারি কলেজ'),
    (N'Kutubdia Government College',                           N'কুতুবদিয়া সরকারি কলেজ'),
    (N'Pekua Government College',                              N'পেকুয়া সরকারি কলেজ'),
    (N'Cox''s Bazar City College',                            N'কক্সবাজার সিটি কলেজ'),
    (N'Cox''s Bazar Adarsha College',                         N'কক্সবাজার আদর্শ কলেজ'),
    (N'Eidgah Mohila College',                                 N'ঈদগাহ মহিলা কলেজ'),
    (N'Cox''s Bazar Sadar College',                           N'কক্সবাজার সদর কলেজ'),
    (N'Chokoria Mohila College',                               N'চকরিয়া মহিলা কলেজ'),
    (N'Cox''s Bazar Cantonment Public School and College',     N'কক্সবাজার ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ'),
    (N'Bandarban Government College',                          N'বান্দরবান সরকারি কলেজ'),
    (N'Bandarban Government Women''s College',                 N'বান্দরবান সরকারি মহিলা কলেজ'),
    (N'Lama Government College',                               N'লামা সরকারি কলেজ'),
    (N'Alikadam Government College',                           N'আলীকদম সরকারি কলেজ'),
    (N'Naikhongchhari Government College',                     N'নাইক্ষ্যংছড়ি সরকারি কলেজ'),
    (N'Ruma Government College',                               N'রুমা সরকারি কলেজ'),
    (N'Rowangchhari Government College',                       N'রোয়াংছড়ি সরকারি কলেজ'),
    (N'Thanchi Government College',                            N'থানচি সরকারি কলেজ'),
    (N'Bandarban Adarsha College',                            N'বান্দরবান আদর্শ কলেজ'),
    (N'Rangamati Government College',                          N'রাঙামাটি সরকারি কলেজ'),
    (N'Rangamati Government Women''s College',                 N'রাঙামাটি সরকারি মহিলা কলেজ'),
    (N'Kaptai Government College',                             N'কাপ্তাই সরকারি কলেজ'),
    (N'Naniarchar Government College',                         N'নানিয়ারচর সরকারি কলেজ'),
    (N'Belaichhari Government College',                        N'বেলাইছড়ি সরকারি কলেজ'),
    (N'Barkal Government College',                             N'বরকল সরকারি কলেজ'),
    (N'Rajasthali Government College',                         N'রাজস্থলী সরকারি কলেজ'),
    (N'Langadu Government College',                            N'লংগদু সরকারি কলেজ'),
    (N'Juraichhari Government College',                        N'জুরাছড়ি সরকারি কলেজ'),
    (N'Rangamati Cadet College',                               N'রাঙামাটি ক্যাডেট কলেজ'),
    (N'Rangamati City College',                                N'রাঙামাটি সিটি কলেজ'),
    (N'Rangamati Adarsha College',                             N'রাঙামাটি আদর্শ কলেজ'),
    (N'Kawkhali Government College',                           N'কাউখালী সরকারি কলেজ'),
    (N'Khagrachari Government College',                        N'খাগড়াছড়ি সরকারি কলেজ'),
    (N'Khagrachari Government Women''s College',               N'খাগড়াছড়ি সরকারি মহিলা কলেজ'),
    (N'Dighinala Government College',                          N'দীঘিনালা সরকারি কলেজ'),
    (N'Mahalchhari Government College',                        N'মহালছড়ি সরকারি কলেজ'),
    (N'Panchhari Government College',                          N'পানছড়ি সরকারি কলেজ'),
    (N'Ramgarh Government College',                            N'রামগড় সরকারি কলেজ'),
    (N'Matiranga Government College',                          N'মাটিরাঙ্গা সরকারি কলেজ'),
    (N'Lakshmichhari Government College',                      N'লক্ষ্মীছড়ি সরকারি কলেজ'),
    (N'Guimara Government College',                            N'গুইমারা সরকারি কলেজ'),
    (N'Khagrachari Adarsha College',                           N'খাগড়াছড়ি আদর্শ কলেজ'),
    (N'Khagrachari Cantonment Public School and College',      N'খাগড়াছড়ি ক্যান্টনমেন্ট পাবলিক স্কুল অ্যান্ড কলেজ');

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
PRINT 'Chattogram Board college seed completed. Institutions under Chattogram Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
