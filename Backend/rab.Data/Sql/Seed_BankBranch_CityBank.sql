-- ============================================================================
-- Seed The City Bank branches into dbo.BankBranch (basic-setup/bank-branch)
--   BankId resolved from dbo.Bank by SwiftCode = 'CIBLBDDH' (The City Bank PLC).
--   District name stored in the Location column (BankBranch has no DistrictId).
-- Idempotent: re-runnable; existence checked by (BankId, RoutingNumber).
-- Requires Seed_Bank.sql to have run first (The City Bank row must exist).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @User NVARCHAR(100) = N'System';
DECLARE @Now  DATETIMEOFFSET = SYSDATETIMEOFFSET();

DECLARE @BankId INT = (SELECT TOP 1 BankId FROM dbo.Bank WHERE SwiftCode = 'CIBLBDDH' ORDER BY BankId);

IF @BankId IS NULL
BEGIN
    RAISERROR('The City Bank (SwiftCode CIBLBDDH) not found in dbo.Bank. Run Seed_Bank.sql first.', 16, 1);
    RETURN;
END

BEGIN TRY
BEGIN TRAN;

DECLARE @Branch TABLE (NameEN nvarchar(100), NameBN nvarchar(100), RoutingNumber nvarchar(255), District nvarchar(255));
INSERT INTO @Branch (NameEN, NameBN, RoutingNumber, District) VALUES
    (N'Barishal Branch',            N'বরিশাল শাখা',                N'225060283', N'Barishal'),
    (N'Bogura Branch',              N'বগুড়া শাখা',                 N'225100372', N'Bogura'),
    (N'Sherpur Branch',             N'শেরপুর শাখা',                N'225102741', N'Bogura'),
    (N'Brahmanbaria Branch',        N'ব্রাহ্মণবাড়িয়া শাখা',         N'225120431', N'Brahmanbaria'),
    (N'Chandpur Branch',            N'চাঁদপুর শাখা',               N'225130313', N'Chandpur'),
    (N'Hajiganj Branch',            N'হাজীগঞ্জ শাখা',              N'225130889', N'Chandpur'),
    (N'Kachua Branch',              N'কচুয়া শাখা',                N'225130913', N'Chandpur'),
    (N'Chapainawabganj Branch',     N'চাঁপাইনবাবগঞ্জ শাখা',         N'225700251', N'Chapainawabganj'),
    (N'Agrabad Branch',             N'আগ্রাবাদ শাখা',              N'225150135', N'Chattogram'),
    (N'Anderkilla Branch',          N'আন্দরকিল্লা শাখা',           N'225150469', N'Chattogram'),
    (N'Bandartila Branch',          N'বন্দরটিলা শাখা',             N'225150948', N'Chattogram'),
    (N'Bhatiary Agri Branch',       N'ভাটিয়ারী কৃষি শাখা',        N'225151226', N'Chattogram'),
    (N'Chawkbazar Branch',          N'চকবাজার শাখা',               N'225151934', N'Chattogram'),
    (N'Jubilee Road Branch',        N'জুবিলী রোড শাখা',            N'225153640', N'Chattogram'),
    (N'Kadamtali Branch',           N'কদমতলী শাখা',                N'225153732', N'Chattogram'),
    (N'Khatunganj Branch',          N'খাতুনগঞ্জ শাখা',             N'225154278', N'Chattogram'),
    (N'Lohagara Agri Branch',       N'লোহাগাড়া কৃষি শাখা',         N'225154678', N'Chattogram'),
    (N'OR Nizam Road Branch',       N'ও আর নিজাম রোড শাখা',        N'225155806', N'Chattogram'),
    (N'Pahartali Branch',           N'পাহাড়তলী শাখা',             N'225155927', N'Chattogram'),
    (N'Patherhat Branch',           N'পাথরঘাটা শাখা',              N'225156139', N'Chattogram'),
    (N'Probartak Branch',           N'প্রবর্তক শাখা',              N'225156326', N'Chattogram'),
    (N'Satkania Branch',            N'সাতকানিয়া শাখা',            N'225157062', N'Chattogram'),
    (N'Cox''s Bazar Branch',        N'কক্সবাজার শাখা',             N'225220252', N'Cox''s Bazar'),
    (N'Chauddagram Branch',         N'চৌদ্দগ্রাম শাখা',            N'225191060', N'Cumilla'),
    (N'Cumilla Branch',             N'কুমিল্লা শাখা',              N'225191152', N'Cumilla'),
    (N'Daulatganj Branch',          N'দৌলতগঞ্জ শাখা',             N'225191549', N'Cumilla'),
    (N'Ashulia Branch',             N'আশুলিয়া শাখা',              N'225260225', N'Dhaka'),
    (N'Banani Branch',              N'বনানী শাখা',                 N'225260438', N'Dhaka'),
    (N'Dhanmondi Branch',           N'ধানমন্ডি শাখা',              N'225261187', N'Dhaka'),
    (N'Foreign Exchange Branch',    N'বৈদেশিক মুদ্রা শাখা',         N'225272321', N'Dhaka'),
    (N'Gulshan Branch',             N'গুলশান শাখা',                N'225261729', N'Dhaka'),
    (N'Gulshan Avenue Branch',      N'গুলশান অ্যাভিনিউ শাখা',       N'225261732', N'Dhaka'),
    (N'Imamganj Branch',            N'ইমামগঞ্জ শাখা',             N'225272800', N'Dhaka'),
    (N'Islamic Banking Branch',     N'ইসলামী ব্যাংকিং শাখা',        N'225272868', N'Dhaka'),
    (N'Islampur Road Branch',       N'ইসলামপুর রোড শাখা',          N'225272989', N'Dhaka'),
    (N'Jatrabari Branch',           N'যাত্রাবাড়ী শাখা',           N'225273238', N'Dhaka'),
    (N'Johnson Road Branch',        N'জনসন রোড শাখা',             N'225273254', N'Dhaka'),
    (N'Joypara Agri Branch',        N'জয়পাড়া কৃষি শাখা',          N'225273296', N'Dhaka'),
    (N'Karwan Bazar Branch',        N'কারওয়ান বাজার শাখা',         N'225262531', N'Dhaka'),
    (N'Mirpur Branch',              N'মিরপুর শাখা',                N'225262986', N'Dhaka'),
    (N'Moghbazar Branch',           N'মগবাজার শাখা',              N'225274187', N'Dhaka'),
    (N'Mouchak Branch',             N'মৌচাক শাখা',                N'225274361', N'Dhaka'),
    (N'Nawabganj Branch',           N'নবাবগঞ্জ শাখা',             N'225274695', N'Dhaka'),
    (N'Nawabpur Branch',            N'নবাবপুর শাখা',              N'225274729', N'Dhaka'),
    (N'New Market Branch',          N'নিউ মার্কেট শাখা',           N'225263527', N'Dhaka'),
    (N'Nikunja Branch',             N'নিকুঞ্জ শাখা',               N'225261279', N'Dhaka'),
    (N'Pallabi Branch',             N'পল্লবী শাখা',                N'225263585', N'Dhaka'),
    (N'Posta Branch',               N'পোস্তা শাখা',               N'225275294', N'Dhaka'),
    (N'Pragati Sarani Branch',      N'প্রগতি সরণি শাখা',           N'225263701', N'Dhaka'),
    (N'Principal Office Branch',    N'প্রধান কার্যালয় শাখা',        N'225275357', N'Dhaka'),
    (N'Sadarghat Branch',           N'সদরঘাট শাখা',               N'225275928', N'Dhaka'),
    (N'Savar Agri Branch',          N'সাভার কৃষি শাখা',            N'225264100', N'Dhaka'),
    (N'Shyamoli Branch',            N'শ্যামলী শাখা',              N'225264300', N'Dhaka'),
    (N'Urdu Road Branch',           N'উর্দু রোড শাখা',             N'225276798', N'Dhaka'),
    (N'Uttara Branch',              N'উত্তরা শাখা',                N'225264634', N'Dhaka'),
    (N'VIP Road Branch',            N'ভিআইপি রোড শাখা',           N'225276851', N'Dhaka'),
    (N'Zinzira Branch',             N'জিঞ্জিরা শাখা',             N'225277092', N'Dhaka'),
    (N'Dinajpur Branch',            N'দিনাজপুর শাখা',             N'225280676', N'Dinajpur'),
    (N'Alfadanga Branch',           N'আলফাডাঙ্গা শাখা',           N'225290040', N'Faridpur'),
    (N'Faridpur Branch',            N'ফরিদপুর শাখা',              N'225290529', N'Faridpur'),
    (N'Feni Branch',                N'ফেনী শাখা',                 N'225300527', N'Feni'),
    (N'Gobindaganj Branch',         N'গোবিন্দগঞ্জ শাখা',           N'225320581', N'Gaibandha'),
    (N'Gazipur Agri Branch',        N'গাজীপুর কৃষি শাখা',          N'225330539', N'Gazipur'),
    (N'Tongi Branch',               N'টঙ্গী শাখা',                N'225331633', N'Gazipur'),
    (N'Habiganj Agri Branch',       N'হবিগঞ্জ কৃষি শাখা',          N'225360620', N'Habiganj'),
    (N'Jamalpur Agri Branch',       N'জামালপুর কৃষি শাখা',         N'225390861', N'Jamalpur'),
    (N'Benapole Branch',            N'বেনাপোল শাখা',              N'225410288', N'Jashore'),
    (N'Jashore Branch',             N'যশোর শাখা',                 N'225410941', N'Jashore'),
    (N'Khulna Branch',              N'খুলনা শাখা',                N'225471548', N'Khulna'),
    (N'Bhairab Bazar Branch',       N'ভৈরব বাজার শাখা',           N'225480221', N'Kishoreganj'),
    (N'Kishoreganj Agri Branch',    N'কিশোরগঞ্জ কৃষি শাখা',        N'225480689', N'Kishoreganj'),
    (N'Kushtia Branch',             N'কুষ্টিয়া শাখা',             N'225500943', N'Kushtia'),
    (N'Lakshmipur Branch',          N'লক্ষ্মীপুর শাখা',            N'225510733', N'Lakshmipur'),
    (N'Manikganj Branch',           N'মানিকগঞ্জ শাখা',            N'225560617', N'Manikganj'),
    (N'Moulvibazar Branch',         N'মৌলভীবাজার শাখা',           N'225581188', N'Moulvibazar'),
    (N'Sreemangal Branch',          N'শ্রীমঙ্গল শাখা',            N'225581720', N'Moulvibazar'),
    (N'Rekabi Bazar Branch',        N'রেকাবী বাজার শাখা',         N'225591215', N'Munshiganj'),
    (N'Mymensingh Branch',          N'ময়মনসিংহ শাখা',            N'225611753', N'Mymensingh'),
    (N'Netaiganj Branch',           N'নেতাইগঞ্জ শাখা',            N'225671272', N'Narayanganj'),
    (N'Madhabdi Branch',            N'মাধবদী শাখা',               N'225680676', N'Narsingdi'),
    (N'Narsingdi Branch',           N'নরসিংদী শাখা',              N'225680850', N'Narsingdi'),
    (N'Natore Agri Branch',         N'নাটোর কৃষি শাখা',           N'225691115', N'Natore'),
    (N'Saidpur Branch',             N'সৈয়দপুর শাখা',              N'225730797', N'Nilphamari'),
    (N'Chowmuhani Branch',          N'চৌমুহনী শাখা',              N'225750672', N'Noakhali'),
    (N'Maijdee Agri Branch',        N'মাইজদী কৃষি শাখা',          N'225751589', N'Noakhali'),
    (N'Pabna Branch',               N'পাবনা শাখা',                N'225761782', N'Pabna'),
    (N'Rajshahi Branch',            N'রাজশাহী শাখা',              N'225811937', N'Rajshahi'),
    (N'Rangpur Branch',             N'রংপুর শাখা',                N'225851450', N'Rangpur'),
    (N'Satkhira Branch',            N'সাতক্ষীরা শাখা',            N'225871098', N'Satkhira'),
    (N'Sirajganj Branch',           N'সিরাজগঞ্জ শাখা',            N'225881875', N'Sirajganj'),
    (N'Jagannathpur Branch',        N'জগন্নাথপুর শাখা',           N'225900493', N'Sunamganj'),
    (N'Amberkhana Branch',          N'আম্বরখানা শাখা',            N'225910041', N'Sylhet'),
    (N'Bandar Bazar Branch',        N'বন্দর বাজার শাখা',          N'225913556', N'Sylhet'),
    (N'Beanibazar Branch',          N'বিয়ানীবাজার শাখা',          N'225910317', N'Sylhet'),
    (N'Bishwanath Branch',          N'বিশ্বনাথ শাখা',             N'225910438', N'Sylhet'),
    (N'Zindabazar Branch',          N'জিন্দাবাজার শাখা',          N'225914155', N'Sylhet'),
    (N'Tangail Branch',             N'টাঙ্গাইল শাখা',             N'225932290', N'Tangail');

INSERT INTO dbo.BankBranch (BankId, BranchNameEN, BranchNameBN, RoutingNumber, Location, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @BankId, b.NameEN, b.NameBN, b.RoutingNumber, b.District, @User, @Now, @User, @Now
FROM @Branch b
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.BankBranch e
    WHERE e.BankId = @BankId AND e.RoutingNumber = b.RoutingNumber
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.BankBranch WHERE BankId = @BankId);
PRINT 'The City Bank branch seed completed. Branches for BankId ' + CAST(@BankId AS varchar(10))
    + ' now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
