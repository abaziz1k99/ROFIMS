-- ============================================================================
-- Seed Education Institutions (Madrasahs under Bangladesh Madrasah Education Board)
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Bangladesh Madrasah Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Bangladesh Madrasah Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Bangladesh Madrasah Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Inst TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Inst (NameEN, NameBN) VALUES
    (N'Government Madrasah-e-Alia, Dhaka',                          N'সরকারি মাদ্রাসা-ই-আলিয়া, ঢাকা'),
    (N'Tamirul Millat Kamil Madrasah, Tongi',                      N'তামিরুল মিল্লাত কামিল মাদ্রাসা, টঙ্গী'),
    (N'Tamirul Millat Kamil Madrasah, Demra',                      N'তামিরুল মিল্লাত কামিল মাদ্রাসা, ডেমরা'),
    (N'Tamirul Millat Mohila Kamil Madrasah',                      N'তামিরুল মিল্লাত মহিলা কামিল মাদ্রাসা'),
    (N'Darunnazat Siddikia Kamil Madrasah',                        N'দারুননাজাত সিদ্দিকিয়া কামিল মাদ্রাসা'),
    (N'Tanjimul Ummah Cadet Madrasah',                             N'তানজিমুল উম্মাহ ক্যাডেট মাদ্রাসা'),
    (N'Baridhara Nazmul Uloom Dakhil Madrasah',                    N'বারিধারা নাজমুল উলুম দাখিল মাদ্রাসা'),
    (N'Jamiatul Asad Al Islamia Dhaka',                            N'জামিয়াতুল আসাদ আল ইসলামিয়া ঢাকা'),
    (N'Misbahul Ulum Kamil Madrasah',                              N'মিসবাহুল উলুম কামিল মাদ্রাসা'),
    (N'Siddhirganj D. S. Islamia Alim Madrasah',                   N'সিদ্ধিরগঞ্জ ডি. এস. ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Char Jamalpur Islamia Alim Madrasah',                       N'চর জামালপুর ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Munshibag Darul Karar Islamia Alim Madrasah',               N'মুন্সিবাগ দারুল কারার ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Shimrail D. S. Nesaria Salehia Alim Madrasah',              N'শিমরাইল ডি. এস. নেসারিয়া সালেহিয়া আলিম মাদ্রাসা'),
    (N'Fatullah Islamia Alim Madrasah',                            N'ফতুল্লা ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Baliati A. H. Islamia Dakhil Madrasah',                     N'বালিয়াটি এ. এইচ. ইসলামিয়া দাখিল মাদ্রাসা'),
    (N'Jamea Ahmadia Sunnia Alia Kamil Madrasah',                  N'জামেয়া আহমদিয়া সুন্নিয়া আলিয়া কামিল মাদ্রাসা'),
    (N'Jamea Ahmadia Sunnia Mohila Madrasah',                      N'জামেয়া আহমদিয়া সুন্নিয়া মহিলা মাদ্রাসা'),
    (N'Baitush Sharaf Adarsha Kamil Madrasah',                     N'বায়তুশ শরফ আদর্শ কামিল মাদ্রাসা'),
    (N'Darul Uloom Hathazari Madrasah',                            N'দারুল উলুম হাটহাজারী মাদ্রাসা'),
    (N'Jamia Darul Maarif Al Islamia, Chattogram',                 N'জামিয়া দারুল মাআরিফ আল ইসলামিয়া, চট্টগ্রাম'),
    (N'Jamiatul Uloom Al Islamia Lalkhan Bazar',                   N'জামিয়াতুল উলুম আল ইসলামিয়া লালখান বাজার'),
    (N'Al Jamiah Al Islamiah Patiya',                              N'আল জামিয়াহ আল ইসলামিয়াহ পটিয়া'),
    (N'Al Jamiah Al Islamiah Obaidia Nanupur',                     N'আল জামিয়াহ আল ইসলামিয়াহ ওবাইদিয়া নানুপুর'),
    (N'Jamea Quasemia Kamil Madrasah',                             N'জামেয়া কাসেমিয়া কামিল মাদ্রাসা'),
    (N'Cox''s Bazar Islamia Kamil Madrasah',                       N'কক্সবাজার ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Jamiah Islamiah Yunusia, Brahmanbaria',                     N'জামিয়া ইসলামিয়া ইউনুসিয়া, ব্রাহ্মণবাড়িয়া'),
    (N'Comilla Victoria Islamia Alim Madrasah',                    N'কুমিল্লা ভিক্টোরিয়া ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Brahmanbaria Jamia Islamia Yunusia Kamil Madrasah',         N'ব্রাহ্মণবাড়িয়া জামিয়া ইসলামিয়া ইউনুসিয়া কামিল মাদ্রাসা'),
    (N'Chandpur Islamia Kamil Madrasah',                           N'চাঁদপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Noakhali Islamia Kamil Madrasah',                           N'নোয়াখালী ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Feni Islamia Kamil Madrasah',                               N'ফেনী ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Government Alia Madrasah, Sylhet',                           N'সরকারি আলিয়া মাদ্রাসা, সিলেট'),
    (N'Jamia Tawakkulia Renga Madrasah',                           N'জামিয়া তাওয়াক্কুলিয়া রেঙ্গা মাদ্রাসা'),
    (N'Sylhet Government Alia Kamil Madrasah',                      N'সিলেট সরকারি আলিয়া কামিল মাদ্রাসা'),
    (N'Satpur Kamil Madrasah, Bishwanath',                         N'সাতপুর কামিল মাদ্রাসা, বিশ্বনাথ'),
    (N'Sunamganj Islamia Kamil Madrasah',                          N'সুনামগঞ্জ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Habiganj Islamia Kamil Madrasah',                           N'হবিগঞ্জ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Government Madrasah, Rajshahi',                              N'সরকারি মাদ্রাসা, রাজশাহী'),
    (N'Rajshahi Islamia Alim Madrasah',                            N'রাজশাহী ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Bogura Islamia Kamil Madrasah',                             N'বগুড়া ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Pabna Islamia Alim Madrasah',                               N'পাবনা ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Naogaon Islamia Kamil Madrasah',                            N'নওগাঁ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Sirajganj Islamia Kamil Madrasah',                          N'সিরাজগঞ্জ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Shibganj Islamia Alim Madrasah',                            N'শিবগঞ্জ ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Natore Islamia Kamil Madrasah',                             N'নাটোর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Jashore Islamia Kamil Madrasah',                            N'যশোর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Khulna Alia Kamil Madrasah',                                N'খুলনা আলিয়া কামিল মাদ্রাসা'),
    (N'Satkhira Islamia Kamil Madrasah',                           N'সাতক্ষীরা ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Bagerhat Islamia Kamil Madrasah',                           N'বাগেরহাট ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Kushtia Islamia Kamil Madrasah',                            N'কুষ্টিয়া ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Jhenaidah Islamia Kamil Madrasah',                          N'ঝিনাইদহ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Magura Islamia Alim Madrasah',                              N'মাগুরা ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Narail Islamia Kamil Madrasah',                             N'নড়াইল ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Chuadanga Islamia Alim Madrasah',                           N'চুয়াডাঙ্গা ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Meherpur Islamia Alim Madrasah',                            N'মেহেরপুর ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Government Alia Madrasah, Barishal',                         N'সরকারি আলিয়া মাদ্রাসা, বরিশাল'),
    (N'Barishal Islamia Kamil Madrasah',                           N'বরিশাল ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Jhalakati N. S. Kamil Madrasah',                            N'ঝালকাঠি এন. এস. কামিল মাদ্রাসা'),
    (N'Pirojpur Islamia Kamil Madrasah',                           N'পিরোজপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Bhola Islamia Kamil Madrasah',                              N'ভোলা ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Patuakhali Islamia Kamil Madrasah',                         N'পটুয়াখালী ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Barguna Islamia Alim Madrasah',                             N'বরগুনা ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Mymensingh Islamia Kamil Madrasah',                         N'ময়মনসিংহ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Government Alia Madrasah, Mymensingh',                       N'সরকারি আলিয়া মাদ্রাসা, ময়মনসিংহ'),
    (N'Jamalpur Islamia Kamil Madrasah',                           N'জামালপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Sherpur Islamia Alim Madrasah',                             N'শেরপুর ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Netrokona Islamia Kamil Madrasah',                          N'নেত্রকোণা ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Government Alia Madrasah, Dinajpur',                         N'সরকারি আলিয়া মাদ্রাসা, দিনাজপুর'),
    (N'Dinajpur Islamia Kamil Madrasah',                           N'দিনাজপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Dhap-Satgara Baitul Mukarram Kamil Madrasah',               N'ধাপ-সাতগারা বায়তুল মুকাররম কামিল মাদ্রাসা'),
    (N'Rangpur Islamia Kamil Madrasah',                            N'রংপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Kurigram Islamia Alim Madrasah',                            N'কুড়িগ্রাম ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Gaibandha Islamia Kamil Madrasah',                          N'গাইবান্ধা ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Nilphamari Islamia Alim Madrasah',                          N'নীলফামারী ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Lalmonirhat Islamia Alim Madrasah',                         N'লালমনিরহাট ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Thakurgaon Islamia Alim Madrasah',                          N'ঠাকুরগাঁও ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Panchagarh Islamia Alim Madrasah',                          N'পঞ্চগড় ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Rangamati Islamia Alim Madrasah',                           N'রাঙামাটি ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Bandarban Islamia Alim Madrasah',                           N'বান্দরবান ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Khagrachari Islamia Alim Madrasah',                         N'খাগড়াছড়ি ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Lakshmipur Islamia Kamil Madrasah',                         N'লক্ষ্মীপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Daudkandi Islamia Kamil Madrasah',                          N'দাউদকান্দি ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Tangail Islamia Kamil Madrasah',                            N'টাঙ্গাইল ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Kishoreganj Islamia Kamil Madrasah',                        N'কিশোরগঞ্জ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Munshiganj Islamia Kamil Madrasah',                         N'মুন্সীগঞ্জ ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Faridpur Islamia Kamil Madrasah',                           N'ফরিদপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Gopalganj Islamia Alim Madrasah',                           N'গোপালগঞ্জ ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Madaripur Islamia Kamil Madrasah',                          N'মাদারীপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Shariatpur Islamia Alim Madrasah',                          N'শরীয়তপুর ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Rajbari Islamia Alim Madrasah',                             N'রাজবাড়ী ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Jamia Qurania Arabia Lalbagh',                              N'জামিয়া কুরানিয়া আরাবিয়া লালবাগ'),
    (N'Jamia Sharia Malibag',                                      N'জামিয়া শরিয়া মালিবাগ'),
    (N'Al Jamiatul Ahlia Darul Ulum Moinul Islam',                N'আল জামিয়াতুল আহলিয়া দারুল উলুম মঈনুল ইসলাম'),
    (N'Al Markazul Islami As Salafi',                              N'আল মারকাজুল ইসলামী আস সালাফী'),
    (N'Narsingdi Islamia Kamil Madrasah',                          N'নরসিংদী ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Gazipur Islamia Kamil Madrasah',                            N'গাজীপুর ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Joypurhat Islamia Kamil Madrasah',                          N'জয়পুরহাট ইসলামিয়া কামিল মাদ্রাসা'),
    (N'Manikganj Islamia Alim Madrasah',                           N'মানিকগঞ্জ ইসলামিয়া আলিম মাদ্রাসা'),
    (N'Narayanganj Islamia Kamil Madrasah',                        N'নারায়ণগঞ্জ ইসলামিয়া কামিল মাদ্রাসা');

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationInstitution', c.NameEN, MAX(c.NameBN), 1, @ParentId, MIN(c.SortOrder), 1, @User, @Now, @User, @Now
FROM @Inst c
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
PRINT 'Madrasah Board seed completed. Institutions under Madrasah Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
