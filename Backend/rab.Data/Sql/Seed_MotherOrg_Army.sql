-- ============================================================================
-- Seed Bangladesh Army mother organization + units into dbo.MotherOrg
--   Root org 'Army' (ParentOrg = NULL) with child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
--   Cantonment/camp text from the source 'Location' column is stored in LocationEN.
-- Source: MO_Unit_Army.xlsx (Ser, Unit Name EN/BN, Location District, Location)
-- District-name normalization applied to match Seed_CommonCode_Division_District_Upazila.sql:
--   Bandharban->Bandarban | Barishal/Borisal->Barisal | COX's/Cox's Bazar->Coxsbazar
--   Coumilla/Cumilla->Comilla | Dinajrur->Dinajpur | Jassore/Jessore->Jashore
--   Khagrachari->Khagrachhari | Momenshahi/Mymensing->Mymensingh | Nilfamari->Nilphamari
--   Noalkhali->Noakhali | Saidpur Cantt->Nilphamari (Saidpur is in Nilphamari)
-- Idempotent: re-runnable; existence checked by OrgNameEN under the Army parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: Army ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army', N'বাংলাদেশ সেনাবাহিনী', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @ArmyId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Army' AND ParentOrg IS NULL);

-- ---------- Army units (children of Army) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '101 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('101 Fd Amb', N'১০১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Patuakhali'), 'Fasiakhali Cantt', 1, 1, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '107 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('107 Bde Sig Coy', N'১০৭ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 2, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '114 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('114 Bde Sig Coy', N'১১৪ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 3, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '117 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('117 Fd Wksp Coy EME', N'১১৭ ফিল্ড ওয়াঃ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 4, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '128 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('128 Bde Sig Coy', N'১২৮ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 5, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '137 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('137 Fd Wksp Coy EME', N'১৩৭ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 6, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '141 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('141 Fd Wksp Coy EME', N'১৪১ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 7, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '149 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('149 Fd Wksp Coy EME', N'১৪৯ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 8, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 Fd Regt Arty', N'১৫ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 9, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 Fd Regt Arty', N'১৬ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 10, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '161 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('161 Fd Wksp Coy EME', N'১৬১ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 11, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 Fd Regt Arty', N'১৮ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Matiranga', 1, 12, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 Fd Amb', N'২৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 13, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 Fd Regt Arty', N'২৬ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 14, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 Engr Bn', N'৩ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 15, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '75 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('75 Fd Amb', N'৭৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 16, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '85 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('85 Fd Amb', N'৮৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 17, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '91 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('91 Fd Amb', N'৯১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 18, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '95 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('95 Fd Amb', N'৯৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 19, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Cumilla', N'এমডিসি কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 20, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen JaSta Health Orgre' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen JaSta Health Orgre', N'এমডিসি যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 21, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 24 Engr Constr Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 24 Engr Constr Bde', N'সদর ২৪ ইঞ্জিঃ কনt ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 22, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 34 Engr Constr Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 34 Engr Constr Bde', N'সদর ৩৪ ইঞ্জিঃ কনt ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Dampara Army Camp, Chattogram', 1, 23, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 E Bengal', N'১ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 24, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 E Bengal', N'৫ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Padma Cantt', 1, 25, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Engr Bn', N'১ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 26, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Para Cdo Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Para Cdo Bn', N'১ পিসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 27, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 BIR', N'১ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu', 1, 28, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Sig Bn', N'১ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 29, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 IAP' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 IAP', N'১০ আইএপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Fasiakhali Cantt', 1, 30, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 RE Bn', N'১০ আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Kaptai', 1, 31, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 E Bengal', N'১০ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 32, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 FIU', N'১০ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 33, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 MP Unit', N'১০ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 34, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 Fd Amb', N'১০ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 35, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 BIR', N'১০ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 36, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 Med Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 Med Regt Arty', N'১০ মিডিঃ রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 37, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 Sig Bn', N'১০ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 38, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '101 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('101 Bde Sig Coy', N'১০১বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 39, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '102 Indep Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('102 Indep Bde Sig Coy', N'১০২ স্বতবিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 40, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '103 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('103 Bde Sig Coy', N'১০৩ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 41, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '104 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('104 Bde Sig Coy', N'১০৪ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 42, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '105 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('105 Bde Sig Coy', N'১০৫ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 43, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '106 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('106 Bde Sig Coy', N'১০৬ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 44, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '108 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('108 Bde Sig Coy', N'১০৮ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 45, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '109 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('109 Bde Sig Coy', N'১০৯ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 46, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 RE Bn', N'১১ ‌আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Bangabandhu Cantt', 1, 47, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 E Bengal', N'১১ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 48, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 FIU', N'১১ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 49, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 MP Unit', N'১১ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 50, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 Sp Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 Sp Regt Arty', N'১১ এসপি রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 51, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 Fd Amb', N'১১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 52, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 BIR (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 BIR (Mech)', N'১১ বীর (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 53, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 Sig Bn', N'১১ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 54, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '110 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('110 Bde Sig Coy', N'১১০ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 55, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 111 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 111 Inf Bde', N'১১১ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 56, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '111 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('111 Bde Sig Coy', N'১১১ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 57, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '111 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('111 Fd Wksp Coy EME', N'১১১ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 58, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '112 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('112 Bde Sig Coy', N'১১২ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Ruma', 1, 59, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '113 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('113 Bde Sig Coy', N'১১৩ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 60, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '115 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('115 Fd Wksp Coy EME', N'১১৫ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 61, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '115 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('115 Bde Sig Coy', N'১১৫ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 62, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '116 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('116 Bde Sig Coy', N'১১৬ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 63, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '117 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('117 Bde Sig Coy', N'১১৭ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 64, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '118 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('118 Fd Wksp Coy EME', N'১১৮ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 65, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '118 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('118 Bde Sig Coy', N'১১৮ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 66, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '119 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('119 Fd Wksp Coy EME', N'১১৯ ফিল্ড ওয়াঃ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 67, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '119 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('119 Bde Sig Coy', N'১১৯ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 68, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 Sig Bn', N'১২  সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 69, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 E Bengal', N'১২ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 70, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 Engr Bn', N'১২ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 71, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 Fd Regt Arty', N'১২ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 72, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 BIR', N'১২ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 73, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 Lancers' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 Lancers', N'১২ ল্যান্সার্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 74, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '120 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('120 Bde Sig Coy', N'১২০বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 75, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '121 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('121 Bde Sig Coy', N'১২১বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 76, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '121 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('121 Fd Wksp Coy EME', N'১২১ ফিল্ড ওয়াঃ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 77, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '122 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('122 Bde Sig Coy', N'১২২বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 78, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '123 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('123 Fd Wksp Coy EME', N'১২৩ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 79, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '123 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('123 Bde Sig Coy', N'১২৩ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 80, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '124 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('124 Bde Sig Coy', N'১২৪ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 81, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '125 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('125 Fd Wksp Coy EME', N'১২৫ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 82, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '125 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('125 Bde Sig Coy', N'১২৫ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Bandarban Cantt', 1, 83, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '126 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('126 Bde Sig Coy', N'১২৬ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati Cantt', 1, 84, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '127 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('127 Fd Wksp Coy EME', N'১২৭ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 85, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '127 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('127 Bde Sig Coy', N'১২৭ বিএসসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 86, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '129 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('129 Fd Wksp Coy EME', N'১২৯ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 87, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '129 Bde Sig Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('129 Bde Sig Coy', N'১২৯ ব্রিগেঃ সিগঃ কো:', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 88, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '13 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('13 E Bengal', N'১৩  ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 89, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '13 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('13 BIR', N'১৩ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 90, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '131 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('131 Fd Wksp Coy EME', N'১৩১ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 91, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '133 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('133 Fd Wksp Coy EME', N'১৩৩ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 92, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '135 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('135 Fd Wksp Coy EME', N'১৩৫ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 93, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '139 Fd Wksp Coy  EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('139 Fd Wksp Coy  EME', N'১৩৯ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 94, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '14 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('14 E Bengal', N'১৪ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Baghaihat, Khagrachari', 1, 95, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '14 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('14 Fd Regt Arty', N'১৪ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 96, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '14 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('14 BIR', N'১৪ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 97, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '143 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('143 Fd Wksp Coy EME', N'১৪৩ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'Bandarban Cantt', 1, 98, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '145 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('145 Fd Wksp Coy EME', N'১৪৫ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 99, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '147 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('147 Fd Wksp Coy EME', N'১৪৭ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 100, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 RE Bn', N'১৫  আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 101, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 E Bengal (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 E Bengal (Mech)', N'১৫ ই বেঙ্গল (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 102, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 Indep Armd Sqn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 Indep Armd Sqn', N'১৫ পদাতিক ক্যাভেলারি স্কোয়াড্রন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Hathazari', 1, 103, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 Fd Amb', N'১৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 104, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 BIR (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 BIR (Sp Bn)', N'১৫ বীর (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 105, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '151 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('151 Fd Wksp Coy EME', N'১৫১ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 106, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '153 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('153 Fd Wksp Coy EME', N'১৫৩ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Alikadam Cantt', 1, 107, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '155 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('155 Fd Wksp Coy EME', N'১৫৫ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 108, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '157 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('157 Fd Wksp Coy EME', N'১৫৭ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 109, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '159 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('159 Fd Wksp Coy EME', N'১৫৯ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 110, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 BIR', N'১৬  বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 111, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 E Bengal', N'১৬ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Alikadam Cantt', 1, 112, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 ECB', N'১৬ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Army Camp, Dhaka', 1, 113, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 Cav' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 Cav', N'১৬ ক্যাভেলারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 114, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 Fd Amb', N'১৬ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 115, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '163 Fd Wksp Coy EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('163 Fd Wksp Coy EME', N'১৬৩ ফিল্ড ওয়াঃ কোঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 116, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 IAP' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 IAP', N'১৭ আইএপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 117, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 E Bengal', N'১৭ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Naniarchar', 1, 118, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 FIU', N'১৭ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 119, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 MP Unit', N'১৭ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 120, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 Fd Regt Arty', N'17 ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 121, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 ECB', N'১৭ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Tinkupara Army  Camp, Alikadam', 1, 122, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 E Bengal', N'১৮ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 123, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 Engr Bn', N'১৮ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 124, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 BIR', N'১৮ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 125, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 E Bengal (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 E Bengal (Sp Bn)', N'১৯ ই বেঙ্গল (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 126, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 ECB', N'১৯ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Jajira Cantt (Old Sheikh Russel)', 1, 127, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 FIU', N'১৯ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 128, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 MP Unit', N'১৯ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 129, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 BIR', N'১৯ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 130, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 Med Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 Med Regt Arty', N'১৯ মিডিয়াম রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 131, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 E Bengal', N'২ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 132, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 Engr Bn', N'২ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 133, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 Para Cdo Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 Para Cdo Bn', N'২ প্যারা কমান্ডো ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 134, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 BIR', N'২ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Jurachari', 1, 135, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 Sig Bn', N'২ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 136, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '20 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('20 ECB', N'২০ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Dighinala Cantt', 1, 137, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '20 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('20 E Bengal', N'20 ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 138, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '20 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('20 Fd Regt Arty', N'২০ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Sindukchari', 1, 139, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '20 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('20 BIR', N'২০ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 140, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 E Bengal', N'২১ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 141, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 Engr Bn', N'২১ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 142, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 AD Regt', N'২১ এডি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 143, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 Fd Amb', N'২১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 144, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 BIR', N'২১ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 145, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '22 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('22 Engr Bn', N'২২ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 146, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '22 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('22 Fd Regt Arty', N'২২ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 147, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 222 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 222 Inf Bde', N'২২২ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 148, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '22 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('22 BIR', N'২২ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 149, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '23 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('23 RE Bn', N'২৩ আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Barishal Cantt', 1, 150, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '23 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('23 E Bengal', N'২৩ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 151, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '23 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('23 Fd Regt Arty', N'২৩ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 152, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '23 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('23 BIR', N'২৩ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 153, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 E Bengal', N'২৪ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Bangabandhu Cantt', 1, 154, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 FIU', N'২৪ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 155, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 MP Unit', N'২৪ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 156, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 Fd Regt Arty', N'২৪ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 157, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 BIR', N'২৪ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 158, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 E Bengal', N'২৫ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 159, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 AD Regt', N'২৫ এডি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 160, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 BIR (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 BIR (Sp Bn)', N'২৫ বীর (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 161, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 E Bengal', N'২৬ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 162, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 BIR', N'26 হর্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 163, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 Horse' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 Horse', N'২৬ হর্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 164, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '67 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('67 E Bengal', N'২৭  ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 165, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '27 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('27 RE Bn', N'২৭ আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Bangabandhu Cantt', 1, 166, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '27 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('27 E Bengal', N'২৭ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 167, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '27 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('27 Fd Regt Arty', N'২৭ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 168, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '27 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('27 BIR', N'২৭ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 169, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '28 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('28 E Bengal', N'২৮ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Bandarban Cantt', 1, 170, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '28 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('28 BIR', N'২৮ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 171, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '28 Med Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('28 Med Regt Arty', N'২৮ মিডিয়াম রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 172, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '29 EB (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('29 EB (Sp Bn)', N'২৯ ই বেঙ্গল (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 173, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '29 Div Loc Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('29 Div Loc Bty Arty', N'২৯ ডিভ লোকেটিং ব্যাটারি আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 174, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '29 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('29 BIR', N'২৯ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 175, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 E Bengal', N'৩ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 176, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 Fd Regt Arty', N'৩ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 177, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 BIR', N'৩ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Longadu', 1, 178, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 Sig Bn', N'৩ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 179, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '30 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('30 E Bengal', N'৩০ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 180, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '30 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('30 Fd Regt Arty', N'৩০ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 181, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '30 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('30 BIR', N'৩০ হর্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 182, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 BIR', N'৩১  বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Alikadam Cantt', 1, 183, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 IAP' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 IAP', N'৩১ আইএপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 184, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 ST Bn', N'৩১ এসটি  ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 185, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 Fd Amb', N'৩১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 186, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '32 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('32 Fd Regt Arty', N'৩২  ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Laxmichari', 1, 187, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '32 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('32 E Bengal', N'৩২ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 188, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '32 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('32 ST Bn', N'৩২ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 189, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '32 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('32 BIR', N'৩২ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Belaichari', 1, 190, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '33 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('33 ST Bn', N'৩৩ এসটি  ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 191, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '33 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('33 MP Unit', N'৩৩ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 192, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '33 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('33 FIU', N'৩৩ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 193, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '34 Indep Fd Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('34 Indep Fd Bty Arty', N'৩৪ ইনডিপেন্ডেন্ট ফিল্ড ব্যাটারি আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 194, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '34 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('34 ST Bn', N'৩৪ এসটি  ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 195, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '34 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('34 BIR', N'৩৪ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 196, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 ST Bn', N'৩৫ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 197, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 Div Loc Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 Div Loc Bty Arty', N'৩৫ ডিভ লোকেটিং ব্যাটারি আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 198, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 Fd Amb', N'৩৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 199, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 BIR (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 BIR (Sp Bn)', N'৩৫ বীর (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 200, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '36 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('36 E Bengal', N'৩৬  ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 201, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '36 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('36 AD Regt', N'৩৬ এডি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 202, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '36 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('36 ST Bn', N'৩৬ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 203, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '36 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('36 BIR', N'৩৬ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ruma', 1, 204, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '37 AD Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('37 AD Regt Arty', N'৩৭ এডি রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Bangabandhu Cantt', 1, 205, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '37 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('37 ST Bn', N'৩৭ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 206, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '37 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('37 BIR', N'৩৭ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 207, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '38 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('38 AD Regt', N'৩৮ এডিঃ রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 208, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '38 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('38 E Bengal', N'৩৮ ই  বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Ruma', 1, 209, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '38 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('38 ST Bn', N'৩৮ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 210, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '33 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('33 BIR', N'৩৮ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 211, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '38 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('38 BIR', N'৩৮ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Kaptai Cantt', 1, 212, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '39 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('39 ST Bn', N'৩৯ এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Chokoria Cantt', 1, 213, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '39 Div Loc Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('39 Div Loc Bty Arty', N'৩৯ ডিভ লোকেটিং ব্যাটারি আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 214, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '39 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('39 BIR', N'৩৯ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 215, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 E Bengal', N'৪ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Dighinala', 1, 216, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 Engr Bn', N'৪ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 217, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 Fd Regt Arty', N'৪ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 218, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 BIR', N'৪ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 219, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 Sig Bn', N'৪ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 220, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 Horse' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 Horse', N'৪ হর্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 221, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '40 E Bengal (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('40 E Bengal (Mech)', N'৪০ ই বেঙ্গল (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 222, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '40 ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('40 ST Bn', N'৪০ এটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 223, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '40 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('40 BIR', N'৪০ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 224, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 IAP' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 IAP', N'৪১ আইএপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 225, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 Fd Amb', N'৪১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 226, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 BIR', N'৪১ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Barishal Cantt', 1, 227, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 Med Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 Med Regt Arty', N'৪১ মেড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 228, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '42 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('42 Fd Regt Arty', N'৪২ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 229, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '42 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('42 BIR', N'৪২ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 230, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '43 Indep Fd Coy Engr' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('43 Indep Fd Coy Engr', N'৪৩ স্বতন্ত্র ফিল্ড কোঃ ইঞ্জিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 231, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '43 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('43 BIR', N'৪৩ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 232, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '43 Sta Health OrgRAD Msl Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('43 Sta Health OrgRAD Msl Regt Arty', N'৪৩ শোরাড এমএসএল রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 233, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '44 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('44 BIR', N'৪৪ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 234, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '44 Sta Health OrgRAD Msl Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('44 Sta Health OrgRAD Msl Regt Arty', N'৪৪ শোরাড এমএসএল রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 235, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '45 Indep Fd Engr Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('45 Indep Fd Engr Coy', N'৪৫  স্বতন্ত্র ফিল্ড ইঞ্জিঃ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 236, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '45 MLRS Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('45 MLRS Regt Arty', N'৪৫ এমএলআরএস রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 237, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '45 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('45 Fd Amb', N'৪৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 238, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '46 Div Loc Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('46 Div Loc Bty Arty', N'৪৬ ডিভ লোকেটিং ব্যাটারি আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 239, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '49 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('49 Fd Regt Arty', N'৪৯ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 240, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 RE Bn', N'৫ আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Postogola Cantt', 1, 241, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 AD Regt', N'৫ এডি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 242, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 Sig Bn', N'৫ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 243, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '50 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('50 Fd Regt Arty', N'৫০ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 244, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '501 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('501 DOC', N'৫০১ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 245, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '502 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('502 DOC', N'৫০২ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 246, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '503 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('503 DOC', N'৫০৩ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 247, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '504 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('504 DOC', N'৫০৪ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 248, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '509 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('509 DOC', N'৫০৫ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Chokoria Army Camp, Ramu Cantt', 1, 249, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '505 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('505 DOC', N'৫০৫ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 250, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '506 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('506 DOC', N'৫০৬ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 251, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '507 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('507 DOC', N'৫০৭ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 252, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '508 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('508 DOC', N'৫০৮ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 253, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '51 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('51 Fd Amb', N'৫১  ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 254, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '510 DOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('510 DOC', N'৫১০ ডিওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 255, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '52 Indep MLRS Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('52 Indep MLRS Bty Arty', N'৫২ স্বতন্ত্র এমএলআরএস ব্যাটারি আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 256, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '55 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('55 Fd Amb', N'৫৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 257, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '55 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('55 FIU', N'৫৫ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 258, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '55 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('55 MP Unit', N'৫৫ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 259, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '56 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('56 E Bengal', N'৫৬ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Kaptai', 1, 260, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '56 Indep Med AD Bty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('56 Indep Med AD Bty', N'৫৬ স্বতন্ত্র মিডিঃ এডি ব্যাটারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 261, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '57 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('57 E Bengal', N'৫৭ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 262, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '57 Engr Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('57 Engr Coy', N'৫৭ ইঞ্জিঃ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 263, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '58 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('58 E Bengal', N'৫৮ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 264, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '59 E Bengal (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('59 E Bengal (Sp Bn)', N'৫৯ ই বেঙ্গল (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 265, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 Fd Amb', N'৫ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 266, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 BIR (Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 BIR (Sp Bn)', N'৫ বীর (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 267, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 E Bengal', N'৬ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 268, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 Engr Bn', N'৬ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 269, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 Cav' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 Cav', N'৬ ক্যাভেলারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 270, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 Fd Regt Arty', N'৬ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 271, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 BIR', N'৬ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 272, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 Sig Bn', N'৬ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 273, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 Sig Bn', N'৬ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 274, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '60 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('60 E Bengal', N'৬০ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati', 1, 275, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '601 Comb Wksp EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('601 Comb Wksp EME', N'৬০১ কম্বাইন্ড ওয়াঃ  ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 276, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '61 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('61 E Bengal', N'৬১ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Mohalchari', 1, 277, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '61 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('61 Fd Amb', N'৬১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 278, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '62 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('62 E Bengal', N'৬২ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 279, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '63 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('63 E Bengal', N'৬৩ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 280, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '64 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('64 E Bengal', N'৬৪ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 281, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '65 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('65 E Bengal', N'৬৫ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 282, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '66 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('66 E Bengal', N'৬৬ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 283, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '66 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('66 FIU', N'৬৬ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 284, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '66 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('66 MP Unit', N'৬৬ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 285, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 66 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 66 Inf Div', N'৬৬  পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 286, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 RE Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 RE Bn', N'৭ আরই ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Postogola Cantt', 1, 287, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 E Bengal', N'৭ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 288, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 FIU', N'৭ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 289, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 MP Unit', N'৭ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 290, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 Fd Regt Arty', N'৭ ফিল্ড রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 291, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 BIR', N'৭ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 292, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 Sig Bn', N'৭ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 293, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 Horse' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 Horse', N'৭ হর্স', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 294, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '703 Med Wksp EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('703 Med Wksp EME', N'৭০৩ মিডিঃ ওয়াঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 295, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '71 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('71 Fd Amb', N'৭১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 296, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '79 E Bengal (Div Sp Bn)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('79 E Bengal (Div Sp Bn)', N'৭৯ ই বেঙ্গল (সাপোর্ট ব্যাটাঃ)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 297, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 Fd Amb', N'৭ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Bandarban Cantt', 1, 298, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 E Bengal', N'৮ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 299, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 Engr Bn', N'৮ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 300, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 Fd Regt Arty', N'৮ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 301, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 BIR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 BIR', N'৮ বীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 302, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '81 Fd Amb' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('81 Fd Amb', N'৮১ ফিল্ড এ্যাম্বুঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 303, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 E Bengal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 E Bengal', N'৯ ই বেঙ্গল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 304, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Engr Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Engr Bn', N'৯ ইঞ্জিঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 305, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 FIU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 FIU', N'৯ এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 306, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 MP Unit', N'৯ এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 307, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Fd Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Fd Regt Arty', N'৯ ফিল্ড রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 308, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 BIR (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 BIR (Mech)', N'৯ বীর (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 309, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Bengal Lancers' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Bengal Lancers', N'৯ বেঙ্গল ল্যান্সার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 310, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Sig Bn', N'৯ সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 311, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '901 Central Wksp EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('901 Central Wksp EME', N'৯০১ সেন্ট্রাল  ওয়াঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 312, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '902 Central Wksp EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('902 Central Wksp EME', N'৯০২ সেন্ট্রাল  ওয়াঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 313, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '99 Indep Div Sp Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('99 Indep Div Sp Coy', N'৯৯ স্বতন্ত্র ডিভ সার্পোট কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 314, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Cox''s Bazar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Cox''s Bazar', N'অর্ডেপ কক্স''স বাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Chokoria Cantt', 1, 315, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Cumilla', N'অর্ডেপ কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 316, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Chattogram', N'অর্ডেপ চিটাগাং', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 317, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Bogura', N'অর্ডেপ বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 318, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Barishal', N'অর্ডেপ বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 319, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Jessore', N'অর্ডেপ যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 320, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ordep Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ordep Sylhet', N'অর্ডেপ সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 321, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 BIR (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 BIR (Mech)', N'১৭ বীর (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 322, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '34 E Bengal (Mech)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('34 E Bengal (Mech)', N'৩৪ ই বেঙ্গল (মেক)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 323, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '51 MLRS Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('51 MLRS Regt Arty', N'৫১ এমএলআরএস রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 324, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '57 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('57 AD Regt', N'৫৭ এডি আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 325, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '60 SAM Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('60 SAM Regt Arty', N'৬০ সাম রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 326, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD Alikadam' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD Alikadam', N'এসএসডি আলিকাদাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Alikadam Cantt', 1, 327, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Mawa-Jajira' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Mawa-Jajira', N'স্টেসন সদর দপ্তর মাওয়া-জাজিরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 328, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Sylhet', N'মিলিটারি ফার্ম সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 329, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 ECB', N'২৫ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Jalshiri AbaSta Health Orgn Area, Dhaka', 1, 330, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 ECB' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 ECB', N'২৬ ইসিবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Dampara, Chattogram', 1, 331, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '47 mm Mor Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('47 mm Mor Regt', N'৪৭ এমএম মর্টার রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 332, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '48 AD Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('48 AD Regt', N'৪৮ এডি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 333, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '67 UAV Regt' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('67 UAV Regt', N'৬৭ ইউএভি রেজিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 334, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army SATCOM Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army SATCOM Unit', N'এ্যাডহক আর্মি স্ট্যাটিক ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 335, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Comp Wksp' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Comp Wksp', N'এ্যাডহক কোঃ ওয়াঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 336, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Det ASU Ramu' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Det ASU Ramu', N'এ্যাডহক ডেট এএসইউ  রামু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 337, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Det ASU Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Det ASU Barishal', N'এ্যাডহক ডেট এএসইউ বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 338, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Det ASU Mawa-Jajira' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Det ASU Mawa-Jajira', N'এ্যাডহক ডেট এএসইউ মাওয়া-জাজিরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 339, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Fd Wksp Coy (For 99 Combde)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Fd Wksp Coy (For 99 Combde)', N'এ্যাডহক ফিল্ড ওয়াঃ কোঃ (ফোর ৯৯ কম্বডে)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Sheikh Russel Cantt', 1, 340, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Khulna' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Khulna', N'বিআরইউ খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 341, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Ghatail', N'বিআরইউ ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 342, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Chattogram', N'বিআরইউ চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 343, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Rangpur', N'বিআরইউ রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 344, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Rajshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Rajshahi', N'বিআরইউ রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 345, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Cox’s Bazar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Cox’s Bazar', N'মিলিটারি ফার্ম কক্স''স বাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 346, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Sharnodip' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Sharnodip', N'মিলিটারি ফার্ম শর্ণদীপ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Noakhali'), 'Sharnodip', 1, 347, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Adhoc Med Bty Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Adhoc Med Bty Arty', N'এ্যাডহক মিড ব্যাটারি  আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 348, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH BUSMS' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH BUSMS', N'সিএমএইচ বিইউএসএমএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 349, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Mirpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Mirpur', N'স্টেশন সদর দপ্তর মিরপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 350, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'IE&I' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('IE&I', N'আইইএন্ড&আই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 351, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'IA&E' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('IA&E', N'আইএএন্ডই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 352, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'IGS&C' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('IGS&C', N'আইজিএসএন্ড&সি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 353, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'IV&EE' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('IV&EE', N'আইভি&এন্ডইই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 354, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RV&F Depot' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RV&F Depot', N'আরভিএন্ড&এফ ডিপাটমেন্ট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 355, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Emb Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Emb Unit', N'আর্মি এম্বুঃ ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Double Mooring, Chattogram', 1, 356, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Avn Gp' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Avn Gp', N'আর্মি এভিয়েশন  জিপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 357, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Avn Maint Wksp' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Avn Maint Wksp', N'আর্মি এভিয়েশন মেইন্ট  ওয়াঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 358, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army MP Unit', N'আর্মি এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 359, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army ST Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army ST Bn', N'আর্মি এসটি ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 360, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AHQ Admin Wg' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AHQ Admin Wg', N'সেনাসদর প্রশাসনিক শাখা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 361, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Cen Library' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Cen Library', N'আর্মি সেন্টার লাইব্রেরি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 362, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Stationary Store (ASS)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Stationary Store (ASS)', N'আর্মি স্টেশনারি স্টোর (এসএস)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 363, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Army Static Sig Bn' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Army Static Sig Bn', N'আর্মি স্ট্যাটিক সিগঃ ব্যাটাঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 364, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'EW Coy' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('EW Coy', N'ই ডব্লিউ কোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 365, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'EMEC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('EMEC&S', N'ইএমইসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 366, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Equitation School & RVFC Record' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Equitation School & RVFC Record', N'ইকোয়েশন স্কুল & আরভিএফসি রেকর্ডস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 367, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'EBRC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('EBRC', N'ইবিআরসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 368, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ECSME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ECSME', N'ইসিএসএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 'Quadirabad Cantt', 1, 369, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AITSO' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AITSO', N'এআইটিএসও', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 370, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AIC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AIC', N'এআইসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 371, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AFMI' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AFMI', N'এএফএমআই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 372, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AFMC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AFMC', N'এএফএমসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 373, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AMCC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AMCC&S', N'এএমসিসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 374, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ASEA' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ASEA', N'এএসইএ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 375, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ASM' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ASM', N'এএসএম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 376, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ASS' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ASS', N'এএসএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 377, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ASPTS' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ASPTS', N'এএসপিটিএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Trishal', 1, 378, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ASCC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ASCC&S', N'এএমসিসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 379, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ATC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ATC', N'এটিসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 380, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AWGC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AWGC', N'এডব্লিউজিসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 381, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'NDC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('NDC', N'এনডিসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 382, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'MIST' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('MIST', N'এমআাইএসটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 383, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Cox’s Bazar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Cox’s Bazar', N'এরিয়া সদর দপ্তর কক্স''বাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 384, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Ghatail', N'এরিয়া সদর দপ্তর ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 385, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Rangpur', N'এরিয়া সদর দপ্তর রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 386, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Savar', N'এরিয়া সদর দপ্তর সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 387, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Sylhet', N'এরিয়া সদর দপ্তর সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 388, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Barishal', N'এরিয়া  সদর দপ্তর বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 389, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Chattogram', N'এরিয়া সদর দপ্তর চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 390, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Jessore', N'এরিয়া সদর দপ্তর যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 391, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Cumilla', N'এরিয়া সদর দপ্তর কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 392, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Area HQ Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Area HQ Bogura', N'এরিয়া সদর দপ্তর বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 393, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SI&T' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SI&T', N'এসআইএন্ডটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 394, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SMI' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SMI', N'এসএমআই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 395, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Cumilla', N'এসএসডি (ক্লাস-১) কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 396, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Ghatail', N'এসএসডি (ক্লাস-১) ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 397, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Bogura', N'এসএসডি (ক্লাস-১) বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 398, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD  (Class-1) Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD  (Class-1) Barishal', N'এসএসডি (ক্লাস-১) বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 399, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Rangpur', N'এসএসডি (ক্লাস-১) রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 400, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Ramu' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Ramu', N'এসএসডি (ক্লাস-১) রামু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 401, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Savar', N'এসএসডি (ক্লাস-১) সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 402, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-1) Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-1) Sylhet', N'এসএসডি (ক্লাস-১) সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 403, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Kaptai' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Kaptai', N'এসএসডি (ক্লাস-২) কাপ্তাই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Kaptai', 1, 404, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Khagrachari' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Khagrachari', N'এসএসডি (ক্লাস-২) খাগরাচারী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 405, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Kholahati' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Kholahati', N'এসএসডি (ক্লাস-২) খোলাহাটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 406, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Jazira' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Jazira', N'এসএসডি (ক্লাস-২) জাজিরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 'Padma Cantt', 1, 407, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Jahanabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Jahanabad', N'এসএসডি (ক্লাস-২) জাহানাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 408, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Bandarban' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Bandarban', N'এসএসডি (ক্লাস-২) বান্দরবন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Bandarban Cantt', 1, 409, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Momenshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Momenshahi', N'এসএসডি (ক্লাস-২) মোমেনশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 410, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Rangamati' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Rangamati', N'এসএসডি (ক্লাস-২) রাঙ্গামাটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati', 1, 411, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Rajendrapur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Rajendrapur', N'এসএসডি (ক্লাস-২) রাজেন্দ্রপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 412, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD (Class-2) Saidpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD (Class-2) Saidpur', N'এসএসডি (ক্লাস-২) সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 413, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD(Class-3) Rajshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD(Class-3) Rajshahi', N'এসএসডি (ক্লাস-৩) রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 414, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SSD(Class-2) Quadirabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SSD(Class-2) Quadirabad', N'এসএসডি(ক্লাস-২) কাদিরাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 'Quadirabad Cantt', 1, 415, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ JaSta Health Orgre' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ JaSta Health Orgre', N'এসটি এরিয়া সদর যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 416, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Wksp EME' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Wksp EME', N'এসটি ওয়াঃ ইএমই', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 417, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Barishal', N'ষ্টেশন সদর দপ্তর বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 418, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Savar', N'ষ্টেশন সদর দপ্তর  সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 419, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Sylhet', N'ষ্টেশন সদর দপ্তর  সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 420, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Jahanabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Jahanabad', N'ষ্টেশন সদর দপ্তর জাহানাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 421, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Bogura', N'ষ্টেশন সদর দপ্তর বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 422, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Rangpur', N'ষ্টেশন সদর দপ্তর রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 423, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Rajshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Rajshahi', N'ষ্টেশন সদর দপ্তর রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 424, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Rajendrapur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Rajendrapur', N'ষ্টেশন সদর দপ্তর রাজেন্দ্রপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 425, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'STC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('STC&S', N'এসটিসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 426, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Saidpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Saidpur', N'ষ্টেশন সদর দপ্তর সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 427, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'AC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('AC&S', N'এসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Halishahor, Chattogram', 1, 428, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'ACC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('ACC&S', N'এসিসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 429, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'War Dog Det Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('War Dog Det Savar', N'ওয়ার ডগ ডেট সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 430, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'OC&S' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('OC&S', N'ওসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 431, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'COD' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('COD', N'সিওডি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 432, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CAD' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CAD', N'সিএডি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 433, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'JNA' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('JNA', N'জেএনএ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 434, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'DGMS' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('DGMS', N'ডিজিএমএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 435, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'POL Depot Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('POL Depot Dhaka', N'পিওল ডিপো ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 436, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PGR' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PGR', N'পিজিআর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 437, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BIRC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BIRC', N'বিআইআরসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 438, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BMA' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BMA', N'বিএমএ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Bhatiary, Chattogram', 1, 439, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSD Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSD Chattogram', N'বিএসডি চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 440, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSD Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSD Dhaka', N'বিএসডি ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 441, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSD Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSD Jessore', N'বিএসডি যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 442, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BOF' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BOF', N'বিওএফ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Gazipur Cantt', 1, 443, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BIPSOT' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BIPSOT', N'বিপসট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 444, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU  Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU  Jessore', N'বিআরইউ  যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 445, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Cumilla', N'বিআরইউ কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 446, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BRU Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BRU Bogura', N'বিআরইউ বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 447, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Bengal Cav' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Bengal Cav', N'বেঙ্গল ক্যাভেলারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 448, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Sylhet', N'এমডিসি সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 449, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Jessore', N'মিলিটারি ফার্ম যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 450, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Alikadam' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Alikadam', N'এমডিসি  আলিকাদাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Alikadam', 1, 451, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Quadirabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Quadirabad', N'এমডিসি  কাদিরাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 'Quadirabad Cantt', 1, 452, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Gazipur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Gazipur', N'এমডিসি  গাজীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Gazipur Cantt', 1, 453, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Guimara' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Guimara', N'এমডিসি  গুইমারা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Guimara', 1, 454, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Ghatail', N'এমডিসি  ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 455, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Chattogram', N'এমডিসি  চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 456, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Jahanabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Jahanabad', N'এমডিসি  জাহানাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 457, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Dhaka', N'এমডিসি  ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 458, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Postagola' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Postagola', N'এমডিসি  পোস্তাগোলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Postagola Cantt', 1, 459, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Bogura', N'এমডিসি  বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 460, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Bhatiary' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Bhatiary', N'এমডিসি  ভাটিয়ারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Bhatiary, Chattogram', 1, 461, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Mirpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Mirpur', N'এমডিসি  মিরপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 462, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Momenshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Momenshahi', N'এমডিসি  মোমেনশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 463, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Rangpur', N'এমডিসি  রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 464, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Rangamati' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Rangamati', N'এমডিসি  রাঙ্গামাটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati', 1, 465, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Rajshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Rajshahi', N'এমডিসি  রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 466, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Rajendrapur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Rajendrapur', N'এমডিসি  রাজেন্দ্রপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 467, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Savar', N'এমডিসি  সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 468, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Saidpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Saidpur', N'এমডিসি  সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 469, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Dental Cen Halishahor' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Dental Cen Halishahor', N'এমডিসি  হালিশহর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Halishahor, Chattogram', 1, 470, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Ishwardi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Ishwardi', N'মিলিটারি ফার্ম ঈশ্বরদী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pabna'), 'Ishwardi', 1, 471, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Cumilla', N'মিলিটারি ফার্ম কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 472, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Chattogram', N'মিলিটারি ফার্ম চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 473, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Trishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Trishal', N'মিলিটারি ফার্ম ত্রিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Trishal', 1, 474, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Lalmonirhat' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Lalmonirhat', N'মিলিটারি ফার্ম লালমনিরহাট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 'Lalmonirhat', 1, 475, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mil Farm Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mil Farm Savar', N'মিলিটারি ফার্ম সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 476, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mujib Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mujib Regt Arty', N'মুজিব রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 477, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mobile Health Team' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mobile Health Team', N'এমএইচটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 478, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Row Sta  Ara Regt Arty' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Row Sta  Ara Regt Arty', N'রওশন আরা রেজিঃ আটিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 479, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Logistics Area FlU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Logistics Area FlU', N'লগ এরিয়া এফআইইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 480, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Logistics Area MP Unit' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Logistics Area MP Unit', N'লগ এরিয়া এমপি ইউনিট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 481, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 10 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 10 Arty Bde', N'সদর দপ্তর ১০ আটিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 482, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 10 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 10 Inf Div', N'সদর দপ্তর ১০ পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 483, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 101 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 101 Inf Bde', N'সদর দপ্তর ১০১ পদাতিক  ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 484, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 105 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 105 Inf Bde', N'সদর দপ্তর ১০৫  পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 485, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 11 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 11 Arty Bde', N'সদর দপ্তর ১১  আর্টিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Jahangirabad Cantt', 1, 486, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 11 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 11 Inf Bde', N'সদর দপ্তর ১১ পদাতিক  ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 487, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 14 Indep Engr Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 14 Indep Engr Bde', N'সদর দপ্তর ১৪ স্বতন্ত্র ইঞ্জিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 488, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 11 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 11 Inf Div', N'সদর দপ্তর ১৬  পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 489, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 16 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 16 Inf Bde', N'সদর দপ্তর ১৬  পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 490, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 17 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 17 Arty Bde', N'সদর দপ্তর ১৭ আর্টিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 491, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 17 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 17 Inf Div', N'সদর দপ্তর ১৭ পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 492, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 19 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 19 Arty Bde', N'সদর দপ্তর ১৯ আর্টিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 493, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 19 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 19 Inf Div', N'সদর দপ্তর ১৯ পদাতিক  ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 494, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 24 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 24 Inf Div', N'সদর দপ্তর ১৯ পদাতিক  ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 495, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 2 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 2 Inf Bde', N'সদর দপ্তর ২ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 496, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 9 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 9 Inf Div', N'সদর দপ্তর 9 পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 497, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 203 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 203 Inf Bde', N'সদর দপ্তর ২০৩ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Khagrachari', 1, 498, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 81 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 81 Inf Bde', N'সদর দপ্তর 81 পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 499, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 21 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 21 Inf Bde', N'সদর দপ্তর ২১  পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 500, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 24 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 24 Arty Bde', N'সদর দপ্তর ২৪ আটিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Guimara', 1, 501, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 26 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 26 Inf Bde', N'সদর দপ্তর ২৬ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 502, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 28 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 28 Inf Bde', N'সদর দপ্তর ২৮ পদাতিক  ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 503, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 30 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 30 Inf Bde', N'সদর দপ্তর ৩০ পদাতিক  ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 504, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 305 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 305 Inf Bde', N'সদর দপ্তর ৩০৫ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati', 1, 505, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 309 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 309 Inf Bde', N'সদর দপ্তর ৩০৯ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 506, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 33 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 33 Inf Div', N'সদর দপ্তর ৩৩ পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 507, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 33 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 33 Arty Bde', N'সদর দপ্তর ৩৩ রেজিঃ আর্টিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 508, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 360 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 360 Inf Bde', N'সদর দপ্তর ৩৬০ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 509, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 403 Battle Gp' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 403 Battle Gp', N'সদর দপ্তর ৪০৩ ব্যাটল গ্রুপ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 510, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 44 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 44 Inf Bde', N'সদর দপ্তর ৪৪ পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 511, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 46 Indep Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 46 Indep Inf Bde', N'সদর দপ্তর ৪৬ স্বতন্ত্র পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 512, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 52 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 52 Inf Bde', N'সদর দপ্তর ৫২ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 513, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 55 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 55 Arty Bde', N'সদর দপ্তর ৫৫ আটিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 514, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 55 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 55 Inf Div', N'সদর দপ্তর ৫৫ পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 515, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 6 Indep ADA Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 6 Indep ADA Bde', N'সদর দপ্তর ৬ স্বতন্ত্র এডিএ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Mirpur Cantt', 1, 516, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 6 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 6 Inf Bde', N'সদর দপ্তর ৬ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 517, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 65 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 65 Inf Bde', N'সদর দপ্তর ৬৫পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 518, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 66 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 66 Arty Bde', N'সদর দপ্তর ৬৬ আর্টিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 519, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 69 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 69 Inf Bde', N'সদর দপ্তর ৬৯ পদাতিক  ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Bandarban Cantt', 1, 520, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 7 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 7 Arty Bde', N'সদর দপ্তর ৭ আটিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 521, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 7 Indep ADA Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 7 Indep ADA Bde', N'সদর দপ্তর ৭ স্বতন্ত্র ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 522, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 71 Mech Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 71 Mech Bde', N'সদর দপ্তর ৭১ মেক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 523, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 72 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 72 Inf Bde', N'সদর দপ্তর ৭২  পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 524, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 77 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 77 Inf Bde', N'সদর দপ্তর ৭৭ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 525, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 7 Inf Div' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 7 Inf Div', N'সদর দপ্তর ৭পদাতিক ডিভ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 526, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 86 Indep Sig Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 86 Indep Sig Bde', N'সদর দপ্তর ৮৬ স্বতন্ত্র  সিগঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 527, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 88 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 88 Inf Bde', N'সদর দপ্তর ৮৮ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 528, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 9 Arty Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 9 Arty Bde', N'সদর দপ্তর ৯ আটিঃ ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 529, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 93 Armd Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 93 Armd Bde', N'সদর দপ্তর ৯৩ আর্মাড ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 530, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 97 Inf Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 97 Inf Bde', N'সদর দপ্তর ৯৭ পদাতিক ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 531, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 98 COM BDE' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 98 COM BDE', N'সদর দপ্তর ৯৮ কম্পজিড ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Bangabandhu Cantt', 1, 532, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ 99 COM BDE' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ 99 COM BDE', N'সদর দপ্তর ৯৯ কম্পজিড ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Jajira Cantt (Old Sheikh Russel)', 1, 533, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ ARTDOC' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ ARTDOC', N'সদর দপ্তর আর্টডক', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 534, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ ASU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ ASU', N'সদর দপ্তর এএসইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 535, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ Coy Logistics Area' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ Coy Logistics Area', N'সদর দপ্তর কোঃ লগ এরিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 536, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ Para Cdo Bde' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ Para Cdo Bde', N'সদর দপ্তর পিসি ব্রিগেড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 537, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'HQ RU' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('HQ RU', N'সদর দপ্তর আর ইউ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 538, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Shamorik Jadughar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Shamorik Jadughar', N'সামরিক জাদুঘর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 539, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Saidpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Saidpur', N'সিএমএইচ সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 540, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Quadirabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Quadirabad', N'সিএমএইচ কাদিরাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 'Quadirabad Cantt', 1, 541, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Ghatail', N'সিএমএইচ ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 542, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Chattogram', N'সিএমএইচ চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 543, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Jahanabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Jahanabad', N'সিএমএইচ জাহানাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 'Jahanabad Cantt', 1, 544, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Dhaka', N'সিএমএইচ ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 545, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Bogura', N'সিএমএইচ বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 546, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Bhatiary' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Bhatiary', N'সিএমএইচ ভাটিয়ারি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Bhatiary, Chattogram', 1, 547, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Jessore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Jessore', N'সিএমএইচ যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 548, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Rangpur', N'সিএমএইচ রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 549, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Rajshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Rajshahi', N'সিএমএইচ রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 'Rajshahi Cantt', 1, 550, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Rajendrapur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Rajendrapur', N'সিএমএইচ রাজেন্দ্রপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 'Rajendrapur Cantt', 1, 551, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Ramu' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Ramu', N'সিএমএইচ রামু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 552, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Alikadam' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Alikadam', N'সিএমএইচ আলিকদম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Alikadam', 1, 553, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Cumilla', N'সিএমএইচ কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 554, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Guimara' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Guimara', N'সিএমএইচ গুইমারা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 'Guimara', 1, 555, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Barishal', N'সিএমএইচ বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 556, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Momenshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Momenshahi', N'সিএমএইচ মোমেনশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 557, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Rangamati' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Rangamati', N'সিএমএইচ রাঙ্গামাটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 'Rangamati Cantt', 1, 558, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Savar', N'সিএমএইচ সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 559, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMH Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMH Sylhet', N'সিএমএইচ সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Jalalabad Cantt', 1, 560, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMTD' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMTD', N'সিএমটিডি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 561, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMP Cen & School' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMP Cen & School', N'সিএমপিসিএন্ডএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 562, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sig Base Wksp' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sig Base Wksp', N'সিগঃ বেস ওয়াঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 563, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sena Kallayan Sangstha (SKS)' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sena Kallayan Sangstha (SKS)', N'সেনা কল্যাণ সংস্থা (এসকেএস)', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), '7 VIP Rd, Mohakhali, Dhaka', 1, 564, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Ghatail', N'স্টেশন সদর দপ্তর  ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 565, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ BUSMS' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ BUSMS', N'স্টেশন সদর দপ্তর বিইউএসএমএস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 'BUSMS (Kholahati)', 1, 566, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Quadirabad' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Quadirabad', N'স্টেশন সদর দপ্তর কাদিরাবাদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 'Quadirabad Cantt', 1, 567, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Cumilla', N'স্টেশন সদর দপ্তর কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 568, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Chattogram', N'স্টেশন সদর দপ্তর চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 569, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Dhaka', N'স্টেশন সদর দপ্তর ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 570, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Momenshahi' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Momenshahi', N'স্টেশন সদর দপ্তর মোমেনশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 'Momenshahi Cantt', 1, 571, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta HQ Ramu' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta HQ Ramu', N'স্টেশন সদর দপ্তর রামু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 'Ramu Cantt', 1, 572, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Cumilla', N'এসএইচও কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 573, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Ghatail', N'এসএইচও ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 574, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Chattogram', N'এসএইচও চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 575, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Dhaka' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Dhaka', N'এসএইচও ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Dhaka Cantt', 1, 576, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Bogura', N'এসএইচও বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 577, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Jassore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Jassore', N'এসএইচও যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'Jahsore Cantt', 1, 578, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Rangpur', N'এসএইচও রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 579, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Savar', N'এসএইচও সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 580, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sta Health Org Saidpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sta Health Org Saidpur', N'এসএইচও সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 'Saidpur Cantt', 1, 581, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Cumilla' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Cumilla', N'এসএসসি কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 'Cumilla Cantt', 1, 582, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Ghatail' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Ghatail', N'এসএসসি  ঘাটাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 'Shaheed Salahuddin Cantt', 1, 583, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Chattogram' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Chattogram', N'এসএসসি  চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 'Chattogram Cantt', 1, 584, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Bogura' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Bogura', N'এসএসসি  বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 'Bogura Cantt', 1, 585, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Barishal' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Barishal', N'এসএসসি  বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 'Sheikh Hasina Cantt', 1, 586, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Jassore' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Jassore', N'এসএসসি  যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 'JaSta Health Orgre Cantt', 1, 587, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Rangpur' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Rangpur', N'এসএসসি  রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 'Rangpur Cantt', 1, 588, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Ramu' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Ramu', N'এসএসসি  রামু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 'Ramu Cantt', 1, 589, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Savar' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Savar', N'এসএসসি  সাভার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 'Savar Cantt', 1, 590, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Static Sig Coy Sylhet' AND ParentOrg = @ArmyId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, LocationEN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Static Sig Coy Sylhet', N'এসএসসি  সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 'Sylhet Cantt', 1, 591, @ArmyId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @ArmyId);
PRINT 'Army MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
