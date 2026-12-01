-- ============================================================================
-- Seed Bangladesh metropolitan thanas as Upazila (Level 3) into dbo.CommonCode
--   City-corporation metropolitan thanas, parented to their District (Level 2).
-- Companion to Seed_CommonCode_Division_District_Upazila.sql
-- Idempotent: re-runnable; parent links resolved by name lookup (no hard IDs).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId int = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

-- ---------- Dhaka Metropolitan thanas (Level 3) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Adabor'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Adabor',N'আদাবর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),901,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Badda'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Badda',N'বাড্ডা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),902,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Bangshal'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Bangshal',N'বংশাল',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),903,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Biman Bandar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Biman Bandar',N'বিমান বন্দর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),904,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Cantonment'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Cantonment',N'ক্যান্টনমেন্ট',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),905,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Chak Bazar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Chak Bazar',N'চকবাজার',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),906,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Dakshinkhan'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Dakshinkhan',N'দক্ষিণখান',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),907,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Darus Salam'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Darus Salam',N'দারুস সালাম',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),908,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Demra'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Demra',N'ডেমরা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),909,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Dhanmondi'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Dhanmondi',N'ধানমন্ডি',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),910,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Gendaria'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Gendaria',N'গেন্ডারিয়া',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),911,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Gulshan'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Gulshan',N'গুলশান',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),912,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Hazaribagh'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Hazaribagh',N'হাজারীবাগ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),913,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Jatrabari'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Jatrabari',N'যাত্রাবাড়ী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),914,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Kafrul'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Kafrul',N'কাফরুল',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),915,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Kalabagan'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Kalabagan',N'কলাবাগান',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),916,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Kamrangir Char'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Kamrangir Char',N'কামরাঙ্গীরচর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),917,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khilgaon'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khilgaon',N'খিলগাঁও',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),918,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khilkhet'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khilkhet',N'খিলক্ষেত',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),919,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Lalbagh'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Lalbagh',N'লালবাগ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),920,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Mohammadpur'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Mohammadpur',N'মোহাম্মদপুর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),921,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Motijheel'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Motijheel',N'মতিঝিল',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),922,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='New Market'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','New Market',N'নিউ মার্কেট',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),923,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Pallabi'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Pallabi',N'পল্লবী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),924,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Paltan'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Paltan',N'পল্টন',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),925,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Ramna'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Ramna',N'রমনা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),926,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Rampura'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Rampura',N'রামপুরা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),927,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Sabujbagh'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Sabujbagh',N'সবুজবাগ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),928,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Shah Ali'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Shah Ali',N'শাহ আলী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),929,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Shahbagh'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Shahbagh',N'শাহবাগ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),930,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Sher-e-bangla Nagar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Sher-e-bangla Nagar',N'শেরে বাংলা নগর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),931,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Shyampur'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Shyampur',N'শ্যামপুর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),932,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Sutrapur'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Sutrapur',N'সূত্রাপুর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),933,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Tejgaon'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Tejgaon',N'তেজগাঁও',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),934,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Tejgaon Ind. Area'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Tejgaon Ind. Area',N'তেজগাঁও শিল্পাঞ্চল',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),935,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Turag'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Turag',N'তুরাগ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),936,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Uttar Khan'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Uttar Khan',N'উত্তরখান',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),937,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Uttara'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Uttara',N'উত্তরা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'),938,'System','System');

-- ---------- Chattogram Metropolitan thanas (Level 3) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Bakalia'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Bakalia',N'বাকলিয়া',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),901,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Bayejid Bostami'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Bayejid Bostami',N'বায়েজিদ বোস্তামি',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),902,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Chandgaon'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Chandgaon',N'চান্দগাঁও',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),903,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Chittagong Port'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Chittagong Port',N'বন্দর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),904,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Double Mooring'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Double Mooring',N'ডবলমুরিং',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),905,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Halishahar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Halishahar',N'হালিশহর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),906,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khulshi'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khulshi',N'খুলশী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),907,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Pahartali'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Pahartali',N'পাহাড়তলী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),908,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Panchlaish'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Panchlaish',N'পাঁচলাইশ',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),909,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Patenga'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Patenga',N'পতেঙ্গা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'),910,'System','System');

-- ---------- Khulna Metropolitan thanas (Level 3) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khalishpur'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khalishpur',N'খালিশপুর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'),901,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khan Jahan Ali'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khan Jahan Ali',N'খান জাহান আলী',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'),902,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Khulna Sadar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Khulna Sadar',N'খুলনা সদর',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'),903,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Sonadanga'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Sonadanga',N'সোনাডাঙ্গা',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'),904,'System','System');

-- ---------- Rajshahi Metropolitan thanas (Level 3) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Boalia'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Boalia',N'বোয়ালিয়া',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'),901,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Matihar'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Matihar',N'মতিহার',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'),902,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Rajpara'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Rajpara',N'রাজপাড়া',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'),903,'System','System');
IF NOT EXISTS (SELECT 1 FROM dbo.CommonCode WHERE CodeType='Upazila' AND CodeValueEN='Shah Makhdum'
               AND ParentCodeId=(SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'))
  INSERT INTO dbo.CommonCode (OrgId,CodeType,CodeValueEN,CodeValueBN,Status,Level,ParentCodeId,SortOrder,CreatedBy,LastUpdatedBy)
  VALUES (@OrgId,'Upazila','Shah Makhdum',N'শাহ মখদুম',1,3,
    (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'),904,'System','System');

COMMIT TRAN;
PRINT 'CommonCode metropolitan thana seed complete.';
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH
GO
