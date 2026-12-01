-- ============================================================================
-- Seed Education Institutions (Polytechnics/Technical under Bangladesh Technical Education Board)
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Bangladesh Technical Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Bangladesh Technical Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Bangladesh Technical Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Inst TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Inst (NameEN, NameBN) VALUES
    (N'Dhaka Polytechnic Institute',                               N'ঢাকা পলিটেকনিক ইনস্টিটিউট'),
    (N'Dhaka Mohila Polytechnic Institute',                       N'ঢাকা মহিলা পলিটেকনিক ইনস্টিটিউট'),
    (N'Dhaka Technical Education College',                         N'ঢাকা টেকনিক্যাল এডুকেশন কলেজ'),
    (N'Dhaka Commerce College (Technical)',                       N'ঢাকা কমার্স কলেজ (কারিগরি)'),
    (N'Ahsanullah Institute of Technical and Vocational Education', N'আহসানউল্লাহ ইনস্টিটিউট অব টেকনিক্যাল অ্যান্ড ভোকেশনাল এডুকেশন'),
    (N'Saic Institute of Management and Technology',               N'সাইক ইনস্টিটিউট অব ম্যানেজমেন্ট অ্যান্ড টেকনোলজি'),
    (N'Daffodil Polytechnic Institute',                           N'ড্যাফোডিল পলিটেকনিক ইনস্টিটিউট'),
    (N'National Institute of Technology, Dhaka',                   N'ন্যাশনাল ইনস্টিটিউট অব টেকনোলজি, ঢাকা'),
    (N'Government Technical Training Centre, Dhaka',               N'সরকারি টেকনিক্যাল ট্রেনিং সেন্টার, ঢাকা'),
    (N'Bangladesh Sweden Polytechnic Institute, Dhaka Annex',     N'বাংলাদেশ-সুইডেন পলিটেকনিক ইনস্টিটিউট, ঢাকা শাখা'),
    (N'Gazipur Polytechnic Institute',                            N'গাজীপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Tongi Polytechnic Institute',                              N'টঙ্গী পলিটেকনিক ইনস্টিটিউট'),
    (N'Narayanganj Polytechnic Institute',                        N'নারায়ণগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Narsingdi Polytechnic Institute',                          N'নরসিংদী পলিটেকনিক ইনস্টিটিউট'),
    (N'Manikganj Polytechnic Institute',                          N'মানিকগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Faridpur Polytechnic Institute',                           N'ফরিদপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Tangail Polytechnic Institute',                            N'টাঙ্গাইল পলিটেকনিক ইনস্টিটিউট'),
    (N'Kishoreganj Polytechnic Institute',                        N'কিশোরগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Munshiganj Polytechnic Institute',                         N'মুন্সীগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Chittagong Polytechnic Institute',                         N'চট্টগ্রাম পলিটেকনিক ইনস্টিটিউট'),
    (N'National Institute of Technology, Chattogram',             N'ন্যাশনাল ইনস্টিটিউট অব টেকনোলজি, চট্টগ্রাম'),
    (N'Chittagong Mohila Polytechnic Institute',                  N'চট্টগ্রাম মহিলা পলিটেকনিক ইনস্টিটিউট'),
    (N'Cox''s Bazar Polytechnic Institute',                       N'কক্সবাজার পলিটেকনিক ইনস্টিটিউট'),
    (N'Bangladesh Sweden Polytechnic Institute, Kaptai',          N'বাংলাদেশ-সুইডেন পলিটেকনিক ইনস্টিটিউট, কাপ্তাই'),
    (N'Rajshahi Polytechnic Institute',                           N'রাজশাহী পলিটেকনিক ইনস্টিটিউট'),
    (N'Rajshahi Mohila Polytechnic Institute',                    N'রাজশাহী মহিলা পলিটেকনিক ইনস্টিটিউট'),
    (N'Bogura Polytechnic Institute',                             N'বগুড়া পলিটেকনিক ইনস্টিটিউট'),
    (N'Pabna Polytechnic Institute',                              N'পাবনা পলিটেকনিক ইনস্টিটিউট'),
    (N'Naogaon Polytechnic Institute',                            N'নওগাঁ পলিটেকনিক ইনস্টিটিউট'),
    (N'Natore Polytechnic Institute',                             N'নাটোর পলিটেকনিক ইনস্টিটিউট'),
    (N'Sirajganj Polytechnic Institute',                          N'সিরাজগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Chapai Nawabganj Polytechnic Institute',                   N'চাঁপাইনবাবগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Joypurhat Polytechnic Institute',                          N'জয়পুরহাট পলিটেকনিক ইনস্টিটিউট'),
    (N'Jashore Polytechnic Institute',                            N'যশোর পলিটেকনিক ইনস্টিটিউট'),
    (N'Khulna Polytechnic Institute',                             N'খুলনা পলিটেকনিক ইনস্টিটিউট'),
    (N'City Polytechnic Institute, Khulna',                       N'সিটি পলিটেকনিক ইনস্টিটিউট, খুলনা'),
    (N'Satkhira Polytechnic Institute',                           N'সাতক্ষীরা পলিটেকনিক ইনস্টিটিউট'),
    (N'Bagerhat Polytechnic Institute',                           N'বাগেরহাট পলিটেকনিক ইনস্টিটিউট'),
    (N'Narail Polytechnic Institute',                             N'নড়াইল পলিটেকনিক ইনস্টিটিউট'),
    (N'Kushtia Polytechnic Institute',                            N'কুষ্টিয়া পলিটেকনিক ইনস্টিটিউট'),
    (N'Jhenaidah Polytechnic Institute',                          N'ঝিনাইদহ পলিটেকনিক ইনস্টিটিউট'),
    (N'Magura Polytechnic Institute',                             N'মাগুরা পলিটেকনিক ইনস্টিটিউট'),
    (N'Chuadanga Polytechnic Institute',                          N'চুয়াডাঙ্গা পলিটেকনিক ইনস্টিটিউট'),
    (N'Meherpur Polytechnic Institute',                           N'মেহেরপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Sylhet Polytechnic Institute',                             N'সিলেট পলিটেকনিক ইনস্টিটিউট'),
    (N'Moulvibazar Polytechnic Institute',                        N'মৌলভীবাজার পলিটেকনিক ইনস্টিটিউট'),
    (N'Habiganj Polytechnic Institute',                           N'হবিগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Sunamganj Polytechnic Institute',                          N'সুনামগঞ্জ পলিটেকনিক ইনস্টিটিউট'),
    (N'Barishal Polytechnic Institute',                           N'বরিশাল পলিটেকনিক ইনস্টিটিউট'),
    (N'Infra Polytechnic Institute, Barishal',                    N'ইনফ্রা পলিটেকনিক ইনস্টিটিউট, বরিশাল'),
    (N'Patuakhali Polytechnic Institute',                         N'পটুয়াখালী পলিটেকনিক ইনস্টিটিউট'),
    (N'Bhola Polytechnic Institute',                              N'ভোলা পলিটেকনিক ইনস্টিটিউট'),
    (N'Pirojpur Polytechnic Institute',                           N'পিরোজপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Jhalokathi Polytechnic Institute',                         N'ঝালকাঠি পলিটেকনিক ইনস্টিটিউট'),
    (N'Barguna Polytechnic Institute',                            N'বরগুনা পলিটেকনিক ইনস্টিটিউট'),
    (N'Mymensingh Polytechnic Institute',                         N'ময়মনসিংহ পলিটেকনিক ইনস্টিটিউট'),
    (N'Jamalpur Polytechnic Institute',                           N'জামালপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Sherpur Polytechnic Institute',                            N'শেরপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Netrokona Polytechnic Institute',                          N'নেত্রকোণা পলিটেকনিক ইনস্টিটিউট'),
    (N'Dinajpur Polytechnic Institute',                           N'দিনাজপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Rangpur Polytechnic Institute',                            N'রংপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Kurigram Polytechnic Institute',                           N'কুড়িগ্রাম পলিটেকনিক ইনস্টিটিউট'),
    (N'Gaibandha Polytechnic Institute',                          N'গাইবান্ধা পলিটেকনিক ইনস্টিটিউট'),
    (N'Nilphamari Polytechnic Institute',                         N'নীলফামারী পলিটেকনিক ইনস্টিটিউট'),
    (N'Lalmonirhat Polytechnic Institute',                        N'লালমনিরহাট পলিটেকনিক ইনস্টিটিউট'),
    (N'Thakurgaon Polytechnic Institute',                         N'ঠাকুরগাঁও পলিটেকনিক ইনস্টিটিউট'),
    (N'Panchagarh Polytechnic Institute',                         N'পঞ্চগড় পলিটেকনিক ইনস্টিটিউট'),
    (N'Cumilla Polytechnic Institute',                            N'কুমিল্লা পলিটেকনিক ইনস্টিটিউট'),
    (N'Brahmanbaria Polytechnic Institute',                       N'ব্রাহ্মণবাড়িয়া পলিটেকনিক ইনস্টিটিউট'),
    (N'Chandpur Polytechnic Institute',                           N'চাঁদপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Noakhali Polytechnic Institute',                           N'নোয়াখালী পলিটেকনিক ইনস্টিটিউট'),
    (N'Feni Polytechnic Institute',                               N'ফেনী পলিটেকনিক ইনস্টিটিউট'),
    (N'Feni Computer Institute',                                  N'ফেনী কম্পিউটার ইনস্টিটিউট'),
    (N'Lakshmipur Polytechnic Institute',                         N'লক্ষ্মীপুর পলিটেকনিক ইনস্টিটিউট'),
    (N'Khagrachari Polytechnic Institute',                        N'খাগড়াছড়ি পলিটেকনিক ইনস্টিটিউট'),
    (N'Bandarban Polytechnic Institute',                          N'বান্দরবান পলিটেকনিক ইনস্টিটিউট'),
    (N'Dhamrai Polytechnic Institute',                            N'ধামরাই পলিটেকনিক ইনস্টিটিউট'),
    (N'RISDA Institute of Technology, Saltha',                    N'রিসডা ইনস্টিটিউট অব টেকনোলজি, সালথা'),
    (N'Nazipur Institute of Engineering Technology',              N'নাজিরপুর ইনস্টিটিউট অব ইঞ্জিনিয়ারিং টেকনোলজি'),
    (N'N. Islam Institute of Science and Technology, Savar',      N'এন. ইসলাম ইনস্টিটিউট অব সায়েন্স অ্যান্ড টেকনোলজি, সাভার'),
    (N'Rangpur Technical School and College',                     N'রংপুর টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Rajshahi Technical School and College',                    N'রাজশাহী টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Khulna Technical School and College',                      N'খুলনা টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Barishal Technical School and College',                    N'বরিশাল টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Sylhet Technical School and College',                      N'সিলেট টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Mymensingh Technical School and College',                  N'ময়মনসিংহ টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Dinajpur Technical School and College',                    N'দিনাজপুর টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Cumilla Technical School and College',                     N'কুমিল্লা টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Chattogram Technical School and College',                  N'চট্টগ্রাম টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Jashore Technical School and College',                     N'যশোর টেকনিক্যাল স্কুল অ্যান্ড কলেজ'),
    (N'Dhaka Technical School and College',                       N'ঢাকা টেকনিক্যাল স্কুল অ্যান্ড কলেজ');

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
PRINT 'Technical Board seed completed. Institutions under Technical Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
