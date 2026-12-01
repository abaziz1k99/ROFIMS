-- ============================================================================
-- Seed Bangladesh Air Force mother organization + units into dbo.MotherOrg
--   Root org 'Air Force' (ParentOrg = NULL) with child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
-- Source: MO_Unit_Air(Correction).xlsx (Ser, Unit Name EN/BN, Location District [Bangla])
-- Source district column was in Bangla; mapped to seed English district names:
--   ঢাকা->Dhaka | কক্সবাজার->Coxsbazar | যশোর->Jashore | টাঙ্গাইল->Tangail
--   চট্টগ্রাম->Chattogram | মৌলভীবাজার->Moulvibazar | বগুড়া->Bogura
--   বরিশাল->Barisal | গাজীপুর->Gazipur | লালমনিরহাট->Lalmonirhat
-- Idempotent: re-runnable; existence checked by OrgNameEN under the Air Force parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: Air Force ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Air Force' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Air Force', N'বাংলাদেশ বিমান বাহিনী', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @AfId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Air Force' AND ParentOrg IS NULL);

-- ---------- Air Force units (children of Air Force) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF AKR' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF AKR', N'বাবিবা একেআর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 1, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF BSR' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF BSR', N'বাবিবা বাশার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 2, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF CXB' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF CXB', N'বাবিবা কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 3, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF MTR' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF MTR', N'বাবিবা মতিউর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 4, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF SMD' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF SMD', N'বাবিবা এসএমডি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 5, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF ZHR' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF ZHR', N'বাবিবা জহুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 6, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Air HQ (U)' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Air HQ (U)', N'বিমান সদর (ইউনিট)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 7, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAC BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAC BAF', N'বিএসি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 8, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Sta SNR' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Sta SNR', N'বাবিবা স্টেশন শমশেরনগর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 9, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Sqn BAF', N'১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 10, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 Sqn BAF', N'৩ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 11, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 Sqn BAF', N'৫ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 12, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 Sqn BAF', N'৮ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 13, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Sqn BAF', N'৯ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 14, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 Sqn BAF', N'১১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 15, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 Sqn BAF', N'১৫ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 16, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 Sqn BAF', N'১৮ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 17, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 Sqn BAF', N'২১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 18, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 Sqn BAF', N'২৫ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 19, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 Sqn BAF', N'৩১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 20, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 Sqn BAF', N'৩৫ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 21, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '101 SFU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('101 SFU BAF', N'১০১ এসএফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 22, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '103 ATTU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('103 ATTU BAF', N'১০৩ এটিটিইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 23, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '105 AJTU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('105 AJTU BAF', N'১০৫ এজেটিইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 24, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '109 SARU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('109 SARU BAF', N'১০৯ এসএআরইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 25, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ADOC BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ADOC BAF', N'এডিওসি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 26, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU BAF', N'বিআরইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 27, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'MRU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('MRU BAF', N'এমআরইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 28, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CRU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CRU BAF', N'সিআরইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 29, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSRU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSRU BAF', N'বিএসআরইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 30, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '71 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('71 Sqn BAF', N'৭১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 31, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '74 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('74 Sqn BAF', N'৭৪ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 32, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '75 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('75 Sqn BAF', N'৭৫ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 33, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '301 SAMU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('301 SAMU BAF', N'৩০১ স্যাম ইউনিট বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 34, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATS Radar Sqn DHK BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATS Radar Sqn DHK BAF', N'এটিএস রাডার স্কোয়াড্রন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 35, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATS Radar Sqn CTG BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATS Radar Sqn CTG BAF', N'এটিএস রাডার স্কোয়াড্রন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 36, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATS Radar Sqn JSR BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATS Radar Sqn JSR BAF', N'এটিএস রাডার স্কোয়াড্রন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 37, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATS Radar Sqn CXB BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATS Radar Sqn CXB BAF', N'এটিএস রাডার স্কোয়াড্রন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 38, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ADNC Bangladesh' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ADNC Bangladesh', N'এডিএনসি বাংলাদেশ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 39, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 FU BAF', N'১ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 40, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 FU BAF', N'২ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 41, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 FU BAF', N'৩ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 42, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4  FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4  FU BAF', N'৪ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 43, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 FU BAF', N'৫ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 44, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 FU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 FU BAF', N'৬ এফইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 45, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 P&S (U) BAF', N'১ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 46, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 P&S (U) BAF', N'২ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 47, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 P&S (U) BAF', N'৩ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 48, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 P&S (U) BAF', N'৪ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 49, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 P&S (U) BAF', N'৫ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 50, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 P&S (U) BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 P&S (U) BAF', N'৬ পিএন্ডএস (ইউ) বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 51, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '201 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('201 MU BAF', N'২০১ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 52, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '202 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('202 MU BAF', N'২০২ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 53, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '203 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('203 MU BAF', N'২০৩ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 54, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '205 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('205 MU BAF', N'২০৫ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 55, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '207 MROU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('207 MROU BAF', N'২০৭ এমআরওইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 56, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '208 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('208 MU BAF', N'২০৮ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 57, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '210 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('210 MU BAF', N'২১০ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 58, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '212 MU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('212 MU BAF', N'২১২ এমইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 59, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '213 MROU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('213 MROU BAF', N'২১৩ এমআরওইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 60, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '214 MROU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('214 MROU BAF', N'২১৪ এমআরওইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 61, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '216 MROU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('216 MROU BAF', N'২১৬ এমআরওইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 62, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMB BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMB BAF', N'সিএমবি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 63, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Comm Unit' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Comm Unit', N'যোগাযোগ ইউনিট বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 64, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CQCU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CQCU BAF', N'সিকিউসিইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 65, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Emb Unit' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Emb Unit', N'এ্যামবারকেশন ইউনিট বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 66, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'I&SC BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('I&SC BAF', N'আইএন্ডএসসি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 67, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Museum' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Museum', N'বাবিবা জাদুঘর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 68, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PDC BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PDC BAF', N'পিডিসি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 69, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF RO' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF RO', N'বাবিবা রেকর্ড অফিস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 70, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Press' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Press', N'বাবিবা প্রেস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 71, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF C&M (U) LMH' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF C&M (U) LMH', N'বাবিবা সিএন্ডএম ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 72, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAF Central Band' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAF Central Band', N'বাবিবা সেন্ট্রাল ব্যান্ড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 73, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CTTB BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CTTB BAF', N'সিটিটিবি বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 74, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BAFA' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BAFA', N'বাবিবা একাডেমী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 75, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'OTS BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('OTS BAF', N'ওটিএস বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 76, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATI BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATI BAF', N'এটিআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 77, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RTS BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RTS BAF', N'আরটিএস বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 78, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FCTU BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FCTU BAF', N'এফসিটিইউ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 79, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AMI BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AMI BAF', N'এএমআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 80, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CSTI BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CSTI BAF', N'সিএসটিআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 81, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIS BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIS BAF', N'এফআইএস বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 82, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FSI BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FSI BAF', N'এফএসআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 83, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'MTDS BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('MTDS BAF', N'এমটিডিএস বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 84, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SOPF BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SOPF BAF', N'এসওপিএফ বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 85, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SS&I BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SS&I BAF', N'এসএসএন্ডআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 86, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 Sqn BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 Sqn BAF', N'৪১ স্কোয়াড্রন বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 87, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HSTI BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HSTI BAF', N'এইচএসটিআই বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 88, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SATS BAF' AND ParentOrg = @AfId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SATS BAF', N'স্যাটস বাবিবা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 89, @AfId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @AfId);
PRINT 'Air Force MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
