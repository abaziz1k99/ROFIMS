-- ============================================================================
-- Seed Education Institutions (Colleges under Barishal Education Board) into dbo.CommonCode
--   CodeType     = 'EducationInstitution'
--   ParentCodeId = CodeId of the 'Barishal Education Board' EducationInstitutionType row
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
      AND CodeValueEN = N'Barishal Education Board'
    ORDER BY CodeId
);

IF @ParentId IS NULL
BEGIN
    RAISERROR('Barishal Education Board institution-type not found. Run Seed_CommonCode_EducationInstitutionType.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Colleges TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Colleges (NameEN, NameBN) VALUES
    (N'Government Brojo Mohan College, Barishal',               N'সরকারি ব্রজমোহন কলেজ, বরিশাল'),
    (N'Barishal Government Women''s College',                   N'বরিশাল সরকারি মহিলা কলেজ'),
    (N'Barishal Cadet College',                                 N'বরিশাল ক্যাডেট কলেজ'),
    (N'Barishal Zilla School and College',                      N'বরিশাল জিলা স্কুল অ্যান্ড কলেজ'),
    (N'Barishal Government Model School and College',           N'বরিশাল সরকারি মডেল স্কুল অ্যান্ড কলেজ'),
    (N'Amtali Degree College',                                  N'আমতলী ডিগ্রি কলেজ'),
    (N'Government Syed Hatem Ali College, Barishal',            N'সরকারি সৈয়দ হাতেম আলী কলেজ, বরিশাল'),
    (N'Barishal Commerce College',                              N'বরিশাল কমার্স কলেজ'),
    (N'Bakerganj Government College',                           N'বাকেরগঞ্জ সরকারি কলেজ'),
    (N'Banaripara Government College',                          N'বানারীপাড়া সরকারি কলেজ'),
    (N'Mehendiganj Government College',                         N'মেহেন্দিগঞ্জ সরকারি কলেজ'),
    (N'Muladi Government College',                              N'মুলাদী সরকারি কলেজ'),
    (N'Wazirpur Government College',                            N'উজিরপুর সরকারি কলেজ'),
    (N'Gournadi Government College',                            N'গৌরনদী সরকারি কলেজ'),
    (N'Agailjhara Government College',                          N'আগৈলঝাড়া সরকারি কলেজ'),
    (N'Hizla Government College',                               N'হিজলা সরকারি কলেজ'),
    (N'Government College, Bhola',                              N'সরকারি কলেজ, ভোলা'),
    (N'Bhola Government Women''s College',                      N'ভোলা সরকারি মহিলা কলেজ'),
    (N'Lalmohan Government College',                            N'লালমোহন সরকারি কলেজ'),
    (N'Charfasson Government College',                          N'চরফ্যাশন সরকারি কলেজ'),
    (N'Daulatkhan Government College',                          N'দৌলতখান সরকারি কলেজ'),
    (N'Manpura Government College',                             N'মনপুরা সরকারি কলেজ'),
    (N'Borhanuddin Government College',                         N'বোরহানউদ্দিন সরকারি কলেজ'),
    (N'Tazumuddin Government College',                          N'তজুমুদ্দিন সরকারি কলেজ'),
    (N'Government College, Patuakhali',                         N'সরকারি কলেজ, পটুয়াখালী'),
    (N'Patuakhali Government Women''s College',                 N'পটুয়াখালী সরকারি মহিলা কলেজ'),
    (N'Baufal Government College',                              N'বাউফল সরকারি কলেজ'),
    (N'Dashmina Government College',                            N'দশমিনা সরকারি কলেজ'),
    (N'Galachipa Government College',                           N'গলাচিপা সরকারি কলেজ'),
    (N'Kalapara Government College',                            N'কলাপাড়া সরকারি কলেজ'),
    (N'Mirzaganj Government College',                           N'মির্জাগঞ্জ সরকারি কলেজ'),
    (N'Rangabali Government College',                           N'রাঙ্গাবালী সরকারি কলেজ'),
    (N'Government Suhrawardy College, Pirojpur',                N'সরকারি সোহরাওয়ার্দী কলেজ, পিরোজপুর'),
    (N'Pirojpur Government Women''s College',                   N'পিরোজপুর সরকারি মহিলা কলেজ'),
    (N'Bhandaria Government College',                           N'ভাণ্ডারিয়া সরকারি কলেজ'),
    (N'Mathbaria Government College',                           N'মঠবাড়িয়া সরকারি কলেজ'),
    (N'Nazirpur Government College',                            N'নাজিরপুর সরকারি কলেজ'),
    (N'Kawkhali Government College, Pirojpur',                  N'কাউখালী সরকারি কলেজ, পিরোজপুর'),
    (N'Indurkani Government College',                           N'ইন্দুরকানী সরকারি কলেজ'),
    (N'Government College, Jhalokathi',                         N'সরকারি কলেজ, ঝালকাঠি'),
    (N'Jhalokathi Government Women''s College',                 N'ঝালকাঠি সরকারি মহিলা কলেজ'),
    (N'Nalchity Government College',                            N'নলছিটি সরকারি কলেজ'),
    (N'Rajapur Government College',                             N'রাজাপুর সরকারি কলেজ'),
    (N'Kathalia Government College',                            N'কাঠালিয়া সরকারি কলেজ'),
    (N'Government College, Barguna',                            N'সরকারি কলেজ, বরগুনা'),
    (N'Barguna Government Women''s College',                    N'বরগুনা সরকারি মহিলা কলেজ'),
    (N'Amtali Government College',                              N'আমতলী সরকারি কলেজ'),
    (N'Betagi Government College',                              N'বেতাগী সরকারি কলেজ'),
    (N'Bamna Government College',                               N'বামনা সরকারি কলেজ'),
    (N'Patharghata Government College',                         N'পাথরঘাটা সরকারি কলেজ'),
    (N'Barishal Ideal College',                                 N'বরিশাল আইডিয়াল কলেজ'),
    (N'Bhola Adarsha College',                                  N'ভোলা আদর্শ কলেজ'),
    (N'Patuakhali Islamia College',                             N'পটুয়াখালী ইসলামিয়া কলেজ'),
    (N'Barishal Model College',                                 N'বরিশাল মডেল কলেজ'),
    (N'Pirojpur Adarsha College',                               N'পিরোজপুর আদর্শ কলেজ'),
    (N'Jhalokathi Adarsha College',                            N'ঝালকাঠি আদর্শ কলেজ'),
    (N'Barguna Adarsha College',                                N'বরগুনা আদর্শ কলেজ'),
    (N'Barishal Government Commerce College',                   N'বরিশাল সরকারি কমার্স কলেজ'),
    (N'Bhola Government Degree College',                        N'ভোলা সরকারি ডিগ্রি কলেজ'),
    (N'Kumirmara College',                                      N'কুমিরমারা কলেজ'),
    (N'Barishal Polytechnic Institute',                         N'বরিশাল পলিটেকনিক ইনস্টিটিউট'),
    (N'Char Kukri Mukri Government College',                    N'চর কুকরি মুকরি সরকারি কলেজ'),
    (N'Nalchity Mohila College',                                N'নলছিটি মহিলা কলেজ'),
    (N'Pirojpur City College',                                  N'পিরোজপুর সিটি কলেজ'),
    (N'Government Hasen Ali College, Barishal',                 N'সরকারি হাসেন আলী কলেজ, বরিশাল'),
    (N'Taltali Government College',                             N'তালতলী সরকারি কলেজ'),
    (N'Dumki Government College',                               N'দুমকি সরকারি কলেজ');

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
PRINT 'Barishal Board college seed completed. Institutions under Barishal Board now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
