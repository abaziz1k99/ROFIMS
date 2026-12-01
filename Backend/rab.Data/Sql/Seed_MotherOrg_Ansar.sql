-- ============================================================================
-- Seed Bangladesh Ansar & VDP mother organization + units into dbo.MotherOrg
--   Root org 'Ansar' (ParentOrg = NULL) with child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
-- Source: MO_Unit_Ansar.xlsx (Ser, Unit Name EN/BN, Location District)
-- District-name normalization applied to match Seed_CommonCode_Division_District_Upazila.sql:
--   Cox's Bazar->Coxsbazar | Gopalgonj->Gopalganj | Khagrachari->Khagrachhari
--   Chattagong/Chattagram->Chattogram | Mowlobibazar->Moulvibazar | Chudangha->Chuadanga
--   Shatkhira->Satkhira | Bandorban->Bandarban | Loxmipur->Lakshmipur
--   Jessore->Jashore | Manikgonj->Manikganj
-- Idempotent: re-runnable; existence checked by OrgNameEN under the Ansar parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: Ansar ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ansar' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ansar', N'বাংলাদেশ আনসার ও ভিডিপি', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @AnsId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Ansar' AND ParentOrg IS NULL);

-- ---------- Ansar units (children of Ansar) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Ansar Battalion', N'১ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 1, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 Ansar Battalion', N'২ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gopalganj'), 1, 2, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '3 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('3 Ansar Battalion', N'৩ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 3, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '4 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('4 Ansar Battalion', N'৪ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 4, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '5 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('5 Ansar Battalion', N'৫ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 5, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '6 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('6 Ansar Battalion', N'৬ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 6, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '7 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('7 Ansar Battalion', N'৭ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 7, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '8 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('8 Ansar Battalion', N'৮ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 8, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '9 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('9 Ansar Battalion', N'৯ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chuadanga'), 1, 9, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '10 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('10 Ansar Battalion', N'১০ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 10, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '11 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('11 Ansar Battalion', N'১১ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 11, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '12 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('12 Ansar Battalion', N'১২ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 12, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '13 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('13 Ansar Battalion', N'১৩ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 13, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '14 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('14 Ansar Battalion', N'১৪ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 14, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '15 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('15 Ansar Battalion', N'১৫ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 15, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '16 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('16 Ansar Battalion', N'১৬ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 16, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '17 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('17 Ansar Battalion', N'১৭ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 17, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '18 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('18 Ansar Battalion', N'১৮ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lakshmipur'), 1, 18, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '19 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('19 Ansar Battalion', N'১৯ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 19, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '20 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('20 Ansar Battalion', N'২০ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 20, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '21 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('21 Ansar Battalion', N'২১ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 21, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '22 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('22 Ansar Battalion', N'২২ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 22, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '23 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('23 Ansar Battalion', N'২৩ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 23, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '24 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('24 Ansar Battalion', N'২৪ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 24, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '25 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('25 Ansar Battalion', N'২৫ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Madaripur'), 1, 25, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '26 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('26 Ansar Battalion', N'২৬ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Netrokona'), 1, 26, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '27 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('27 Ansar Battalion', N'২৭ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 27, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '28 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('28 Ansar Battalion', N'২৮ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 28, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '29 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('29 Ansar Battalion', N'২৯ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 29, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '30 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('30 Ansar Battalion', N'৩০ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 30, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '31 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('31 Ansar Battalion', N'৩১ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Patuakhali'), 1, 31, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '32 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('32 Ansar Battalion', N'৩২ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 32, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '33 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('33 Ansar Battalion', N'৩৩ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 33, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '34 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('34 Ansar Battalion', N'৩৪ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 34, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '35 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('35 Ansar Battalion', N'৩৫ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 35, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '36 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('36 Ansar Battalion', N'৩৬ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Manikganj'), 1, 36, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '37 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('37 Ansar Battalion', N'৩৭ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 37, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '38 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('38 Ansar Battalion', N'৩৮ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sherpur'), 1, 38, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '39 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('39 Ansar Battalion', N'৩৯ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 39, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '40 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('40 Ansar Battalion', N'৪০ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pabna'), 1, 40, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '41 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('41 Ansar Battalion', N'৪১ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 41, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '42 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('42 Ansar Battalion', N'৪২ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 42, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '43 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('43 Ansar Battalion', N'৪৩ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 43, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '44 Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('44 Ansar Battalion', N'৪৪ আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 44, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Ansar Guard Battalion (ABG)' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Ansar Guard Battalion (ABG)', N'আনসার গার্ড ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 45, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '1 Female Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('1 Female Ansar Battalion', N'১ মহিলা আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 46, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = '2 Female Ansar Battalion' AND ParentOrg = @AnsId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('2 Female Ansar Battalion', N'২ মহিলা আনসার ব্যাটালিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 47, @AnsId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @AnsId);
PRINT 'Ansar MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
