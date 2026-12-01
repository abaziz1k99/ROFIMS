-- ============================================================================
-- Seed Border Guard Bangladesh (BGB) mother organization + units into dbo.MotherOrg
--   Root org 'BGB' (ParentOrg = NULL) with 126 child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
-- Source: BGB_Unit.xlsx (Ser, Unit Name EN/BN, Location District)
-- District-name normalization applied to match Seed_CommonCode_Division_District_Upazila.sql:
--   Cox's Bazar -> Coxsbazar | Cumilla -> Comilla | Khagrachari -> Khagrachhari
--   Bianibazar -> Sylhet (Beanibazar is an upazila of Sylhet) | BSB -> Dhaka
-- Idempotent: re-runnable; existence checked by OrgNameEN under the BGB parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: BGB ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB', N'বর্ডার গার্ড বাংলাদেশ', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @BgbId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB' AND ParentOrg IS NULL);

-- ---------- BGB units (children of BGB) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'DG''s Sectorretariat' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('DG''s Sectorretariat', N'মহাপরিচালকের সচিবালয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 1, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ADG Office' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ADG Office', N'অতিঃ মহাপরিচালকের অফিস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 2, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Admin Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Admin Dte, Dhaka', N'প্রশাসন পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 3, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, GS Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, GS Br, Dhaka', N'জিএস শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 4, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Training Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Training Wing, Dhaka', N'ট্রেনিং উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 5, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Operations Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Operations Wing, Dhaka', N'অপারেশন উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 6, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Organization & Management Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Organization & Management Wing, Dhaka', N'সংগঠন ও ব্যবস্থাপনা উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 7, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Intelligence Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Intelligence Wing, Dhaka', N'ইন্টেলিজেন্স উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 8, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Accounts Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Accounts Br, Dhaka', N'হিসাব শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 9, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Budget Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Budget Dte, Dhaka', N'বাজেট পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 10, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Law Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Law Dte, Dhaka', N'আইন পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 11, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Record Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Record Wing, Dhaka', N'রেকর্ড উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 12, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Media Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Media Wing, Dhaka', N'মিডিয়া উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 13, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Air Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Air Wing, Dhaka', N'এয়ার উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 14, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Medical Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Medical Br, Dhaka', N'চিকিৎসা শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 15, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, CMSD, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, CMSD, Dhaka', N'সিএমএসডি, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 16, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Q & Ord Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Q & Ord Dte, Dhaka', N'কিউ এন্ড অর্ডন্যান্স পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 17, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Central Store Depot, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Central Store Depot, Dhaka', N'সেন্ট্রাল স্টোর ডেপো, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 18, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, EME Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, EME Dte, Dhaka', N'ইএমই পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 19, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Constr Dte, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Constr Dte, Dhaka', N'নির্মাণ পরিদপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 20, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Log Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Log Br, Dhaka', N'লজিষ্টিকস শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 21, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Comm Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Comm Br, Dhaka', N'যোগাযোগ শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 22, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ BGB, Work Br, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ BGB, Work Br, Dhaka', N'পূর্ত শাখা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 23, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Region HQ, Rangpur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Region HQ, Rangpur', N'রংপুর রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 24, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Region HQ, Sarail' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Region HQ, Sarail', N'সরাইল রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 25, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Region HQ, Chattogram' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Region HQ, Chattogram', N'চট্টগ্রাম রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 26, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Region HQ, Jashore' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Region HQ, Jashore', N'যশোর রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 27, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Region HQ, Cox''s Bazar' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Region HQ, Cox''s Bazar', N'কক্সবাজার রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 28, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Dhaka', N'ঢাকা সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 29, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Khulna' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Khulna', N'খুলনা সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 30, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Kushtia' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Kushtia', N'কুষ্টিয়া সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kushtia'), 1, 31, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Rangpur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Rangpur', N'রংপুর সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 32, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Rajshahi' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Rajshahi', N'রাজশাহী সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 33, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Thakurgaon' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Thakurgaon', N'ঠাকুরগাঁও সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 34, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Dinajpur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Dinajpur', N'দিনাজপুর সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 35, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Cumilla' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Cumilla', N'কুমিল্লা সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 36, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Sylhet' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Sylhet', N'সিলেট সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 37, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Srimangal' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Srimangal', N'শ্রীমঙ্গল সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 38, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Mymensingh' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Mymensingh', N'ময়মনসিংহ সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 39, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Khagrachari' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Khagrachari', N'খাগড়াছড়ি সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 40, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Rangamati' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Rangamati', N'রাঙ্গামাটি সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 41, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Guimara' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Guimara', N'গুইমারা সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 42, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Ramu' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Ramu', N'রামু সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 43, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sector HQ, Bandarban' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sector HQ, Bandarban', N'বান্দরবান সেক্টর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 44, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB Hosp, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB Hosp, Dhaka', N'বিজিবি হাসপাতাল, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 45, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB Hosp, Satkania' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB Hosp, Satkania', N'বিজিবি হাসপাতাল, সাতকানিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 46, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB Hosp, Guimara' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB Hosp, Guimara', N'বিজিবি হাসপাতাল, গুইমারা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 47, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB Hosp, Thakurgaon' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB Hosp, Thakurgaon', N'বিজিবি হাসপাতাল, ঠাকুরগাঁও', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 48, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGB Hosp, Chuadanga' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGB Hosp, Chuadanga', N'বিজিবি হাসপাতাল, চুয়াডাঙ্গা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chuadanga'), 1, 49, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BGTC&C, Satkania' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BGTC&C, Satkania', N'বিজিটিসিএন্ডসি, সাতকানিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 50, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RBG Coy, Nildumur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RBG Coy, Nildumur', N'আরবিজি কোম্পানী, নীলডুমুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 51, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Force Support Wing, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Force Support Wing, Dhaka', N'ফোর্স সাপোর্ট উইং, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 52, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ICT Bn, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ICT Bn, Dhaka', N'আইসিটি ব্যাটাঃ, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 53, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSB' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSB', N'বিএসবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 54, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIG  Rangpur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIG  Rangpur', N'এফআইজি, রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 55, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIG Sarail' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIG Sarail', N'এফআইজি, সরাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 56, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIG Chattogram' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIG Chattogram', N'এফআইজি, চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 57, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIG Jashore' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIG Jashore', N'এফআইজি, যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 58, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'FIG Cox''s Bazar' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('FIG Cox''s Bazar', N'এফআইজি, কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 59, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RIB, Rangpur' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RIB, Rangpur', N'আরআইবি, রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 60, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RIB, Sarail' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RIB, Sarail', N'আরআইবি, সরাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 61, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RIB, Chattogram' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RIB, Chattogram', N'আরআইবি, চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 62, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RIB, Jashore' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RIB, Jashore', N'আরআইবি, যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 63, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RIB, Cox''s Bazar' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RIB, Cox''s Bazar', N'আরআইবি, কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 64, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rajshahi Bn (1 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rajshahi Bn (1 BGB)', N'রাজশাহী ব্যাটাঃ (১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 65, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Teknaf Bn (2 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Teknaf Bn (2 BGB)', N'টেকনাফ ব্যাটাঃ (২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 66, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Panchari Bn (3 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Panchari Bn (3 BGB)', N'পানছড়ি ব্যাটাঃ (৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 67, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Feni Bn (4 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Feni Bn (4 BGB)', N'ফেনী ব্যাটাঃ (৪ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Feni'), 1, 68, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Dhaka Bn (5 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Dhaka Bn (5 BGB)', N'ঢাকা ব্যাটাঃ (৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 69, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chuadanga Bn (6 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chuadanga Bn (6 BGB)', N'চুয়াডাঙ্গা ব্যাটাঃ (৬ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chuadanga'), 1, 70, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Babuchara Bn (7 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Babuchara Bn (7 BGB)', N'বাবুছড়া ব্যাটাঃ (৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 71, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chattogram Bn (8 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chattogram Bn (8 BGB)', N'চট্টগ্রাম ব্যাটাঃ (৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 72, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ruma Bn (9 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ruma Bn (9 BGB)', N'রুমা ব্যাটাঃ (৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 73, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Cumilla Bn (10 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Cumilla Bn (10 BGB)', N'কুমিল্লা ব্যাটাঃ (১০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 74, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Naikhangchari Bn (11 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Naikhangchari Bn (11 BGB)', N'নাইক্ষ্যংছড়ি ব্যাটাঃ (১১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 75, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chotohorina Bn (12 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chotohorina Bn (12 BGB)', N'ছোটহরিণা ব্যাটাঃ (১২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 76, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Patnitala Bn (14 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Patnitala Bn (14 BGB)', N'পত্নীতলা ব্যাটাঃ (১৪ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Naogaon'), 1, 77, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Lalmonirhat Bn (15 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Lalmonirhat Bn (15 BGB)', N'লালমনিরহাট ব্যাটাঃ (১৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 78, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Naogaon Bn (16 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Naogaon Bn (16 BGB)', N'নওগাঁ ব্যাটাঃ (১৬ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Naogaon'), 1, 79, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Nildumur Bn (17 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Nildumur Bn (17 BGB)', N'নীলডুমুর ব্যাটাঃ (১৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 80, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Panchagarh Bn (18 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Panchagarh Bn (18 BGB)', N'পঞ্চগড় ব্যাটাঃ (১৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Panchagarh'), 1, 81, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Zakiganj Bn (19 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Zakiganj Bn (19 BGB)', N'জকিগঞ্জ ব্যাটাঃ (১৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 82, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Joypurhat Bn (20 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Joypurhat Bn (20 BGB)', N'জয়পুরহাট ব্যাটাঃ (২০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Joypurhat'), 1, 83, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khulna Bn (21 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khulna Bn (21 BGB)', N'খুলনা ব্যাটাঃ (২১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 84, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Kurigram Bn (22 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Kurigram Bn (22 BGB)', N'কুড়িগ্রাম ব্যাটাঃ (২২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kurigram'), 1, 85, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Zaminipara Bn (23 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Zaminipara Bn (23 BGB)', N'যামিনীপাড়া ব্যাটাঃ (২৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 86, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sarail Bn (25 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sarail Bn (25 BGB)', N'সরাইল ব্যাটাঃ (২৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 87, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Dhaka Bn (26 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Dhaka Bn (26 BGB)', N'ঢাকা ব্যাটাঃ (২৬ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 88, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Marisha Bn (27 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Marisha Bn (27 BGB)', N'মারিশ্যা ব্যাটাঃ (২৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 89, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sunamganj Bn (28 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sunamganj Bn (28 BGB)', N'সুনামগঞ্জ ব্যাটাঃ (২৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sunamganj'), 1, 90, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Phulbari Bn (29 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Phulbari Bn (29 BGB)', N'ফুলবাড়ী ব্যাটাঃ (২৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 91, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ramu Bn (30 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ramu Bn (30 BGB)', N'রামু ব্যাটাঃ (৩০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 92, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Netrokona Bn (31 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Netrokona Bn (31 BGB)', N'নেত্রকোনা ব্যাটাঃ (৩১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Netrokona'), 1, 93, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khagrachari Bn (32 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khagrachari Bn (32 BGB)', N'খাগড়াছড়ি ব্যাটাঃ (৩২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 94, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Satkhira Bn (33 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Satkhira Bn (33 BGB)', N'সাতক্ষীরা ব্যাটাঃ (৩৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 95, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Cox''s Bazar Bn (34 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Cox''s Bazar Bn (34 BGB)', N'কক্সবাজার ব্যাটাঃ (৩৪ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 96, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Jamalpur Bn (35 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Jamalpur Bn (35 BGB)', N'জামালপুর ব্যাটাঃ (৩৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jamalpur'), 1, 97, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rajnagar Bn (37 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rajnagar Bn (37 BGB)', N'রাজনগর ব্যাটাঃ (৩৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 98, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Bolipara Bn (38 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Bolipara Bn (38 BGB)', N'বলিপাড়া ব্যাটাঃ (৩৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 99, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mymensingh Bn (39 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mymensingh Bn (39 BGB)', N'ময়মনসিংহ ব্যাটাঃ (৩৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 100, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khedachara Bn (40 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khedachara Bn (40 BGB)', N'খেদাছড়া ব্যাটাঃ (৪০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 101, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Kaptai Bn (41 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Kaptai Bn (41 BGB)', N'কাপ্তাই ব্যাটাঃ (৪১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 102, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Dinajpur Bn (42 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Dinajpur Bn (42 BGB)', N'দিনাজপুর ব্যাটাঃ (৪২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 103, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ramgarh Bn (43 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ramgarh Bn (43 BGB)', N'রামগড় ব্যাটাঃ (৪৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 104, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Borkal Bn (45 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Borkal Bn (45 BGB)', N'বরকল ব্যাটাঃ (৪৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 105, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Srimangal Bn (46 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Srimangal Bn (46 BGB)', N'শ্রীমঙ্গল ব্যাটাঃ (৪৬ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 106, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Kushtia Bn (47 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Kushtia Bn (47 BGB)', N'কুষ্টিয়া ব্যাটাঃ (৪৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kushtia'), 1, 107, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sylhet Bn (48 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sylhet Bn (48 BGB)', N'সিলেট ব্যাটাঃ (৪৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 108, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Jashore Bn (49 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Jashore Bn (49 BGB)', N'যশোর ব্যাটাঃ (৪৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 109, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Thakurgaon Bn (50 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Thakurgaon Bn (50 BGB)', N'ঠাকুরগাঁও ব্যাটাঃ (৫০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 110, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rangpur Bn (51 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rangpur Bn (51 BGB)', N'রংপুর ব্যাটাঃ (৫১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 111, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Bianibazar Bn (52 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Bianibazar Bn (52 BGB)', N'বিয়ানীবাজার ব্যাটাঃ (৫২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 112, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chapainawabganj Bn (53 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chapainawabganj Bn (53 BGB)', N'চাঁপাইনবাবগঞ্জ ব্যাটাঃ (৫৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chapainawabganj'), 1, 113, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Baghaihat Bn (54 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Baghaihat Bn (54 BGB)', N'বাঘাইহাট ব্যাটাঃ (৫৪ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 114, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Habiganj Bn (55 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Habiganj Bn (55 BGB)', N'হবিগঞ্জ ব্যাটাঃ (৫৫ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Habiganj'), 1, 115, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Nilphamari Bn (56 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Nilphamari Bn (56 BGB)', N'নীলফামারী ব্যাটাঃ (৫৬ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 1, 116, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Alikadam Bn (57 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Alikadam Bn (57 BGB)', N'আলীকদম ব্যাটাঃ (৫৭ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 117, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Maheshpur Bn (58 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Maheshpur Bn (58 BGB)', N'মহেশপুর ব্যাটাঃ  (৫৮ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jhenaidah'), 1, 118, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mahananda Bn (59 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mahananda Bn (59 BGB)', N'মহানন্দা ব্যাটাঃ (৫৯ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chapainawabganj'), 1, 119, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sultanpur Bn (60 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sultanpur Bn (60 BGB)', N'সুলতানপুর ব্যাটাঃ (৬০ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 120, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tista Bn (61 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tista Bn (61 BGB)', N'তিস্তা ব্যাটাঃ (৬১ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 121, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Narayanganj Bn (62 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Narayanganj Bn (62 BGB)', N'নারায়নগঞ্জ ব্যাটাঃ (৬২ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 122, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Gazipur Bn (63 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Gazipur Bn (63 BGB)', N'গাজীপুর ব্যাটাঃ (৬৩ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 123, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ukhiya Bn (64 BGB)' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ukhiya Bn (64 BGB)', N'উখিয়া ব্যাটাঃ (৬৪ বিজিবি)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 124, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'GP Bn, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('GP Bn, Dhaka', N'জিপি ব্যাটাঃ, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 125, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Station HQ, Dhaka' AND ParentOrg = @BgbId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Station HQ, Dhaka', N'স্টেশন সদর দপ্তর, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 126, @BgbId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @BgbId);
PRINT 'BGB MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
