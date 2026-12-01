-- ============================================================================
-- Seed Bangladesh Police mother organization + units into dbo.MotherOrg
--   Root org 'Police' (ParentOrg = NULL) with child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
-- Source: MO_Unit_Police.xlsx (Ser, Unit Name EN/BN, Location District)
-- District-name normalization applied to match Seed_CommonCode_Division_District_Upazila.sql:
--   Narayangang->Narayanganj | Cox's Bazar->Coxsbazar | Khagrachari->Khagrachhari
--   Cumilla->Comilla | Sirajgang->Sirajganj | Bagura->Bogura | Habigang->Habiganj
--   Sunamgang->Sunamganj | Moulovibazar->Moulvibazar | Barishal->Barisal
--   Jhalokathi->Jhalakathi | Dinazpur->Dinajpur | Panchagar->Panchagarh
--   Mymensing->Mymensingh | Netrakuna->Netrokona | Kishorgang->Kishoreganj
--   Sayedpur->Nilphamari (Saidpur upazila) | Pakshi->Pabna (Pakshi/Ishwardi upazila)
-- Idempotent: re-runnable; existence checked by OrgNameEN under the Police parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: Police ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Police' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Police', N'বাংলাদেশ পুলিশ', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @PolId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Police' AND ParentOrg IS NULL);

-- ---------- Police units (children of Police) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Police Headquarters' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Police Headquarters', N'পুলিশ হেডকোয়ার্টার্স, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 1, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Dhaka Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Dhaka Range', N'ঢাকা রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 2, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Distict Police Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Distict Police Dhaka', N'জেলা পুলিশ, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 3, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Narayangang' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Narayangang', N'জেলা পুলিশ, নারায়নগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 4, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Gazipur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Gazipur', N'জেলা পুলিশ, গাজীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 5, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Manikganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Manikganj', N'জেলা পুলিশ, মানিকগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Manikganj'), 1, 6, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Munshiganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Munshiganj', N'জেলা পুলিশ, মুন্সিগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Munshiganj'), 1, 7, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Narsingdi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Narsingdi', N'জেলা পুলিশ, নরসিংদি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narsingdi'), 1, 8, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Tangail' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Tangail', N'জেলা পুলিশ, টাঙ্গাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 9, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Kishoreganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Kishoreganj', N'জেলা পুলিশ, কিশোরগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kishoreganj'), 1, 10, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Faridpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Faridpur', N'জেলা পুলিশ, ফরিদপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Faridpur'), 1, 11, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police  Gopalganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police  Gopalganj', N'জেলা পুলিশ, গোপালগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gopalganj'), 1, 12, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Madaripur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Madaripur', N'জেলা পুলিশ, মাদারীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Madaripur'), 1, 13, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Rajbari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Rajbari', N'জেলা পুলিশ, রাজবাড়ী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajbari'), 1, 14, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Shariatpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Shariatpur', N'জেলা পুলিশ, শরিয়তপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Shariatpur'), 1, 15, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Dhaka', N'আরআরএফ, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 16, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chattogram Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chattogram Range', N'চট্টগ্রাম রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 17, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Chattogram' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Chattogram', N'জেলা পুলিশ, চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 18, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Cox''s Bazar' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Cox''s Bazar', N'জেলা পুলিশ, কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 19, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Rangamati' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Rangamati', N'জেলা পুলিশ, রাঙ্গামাটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 20, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Bandarban' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Bandarban', N'জেলা পুলিশ, বান্দরবান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 21, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Khagrachari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Khagrachari', N'জেলা পুলিশ, খাগড়াছড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 22, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Cumilla' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Cumilla', N'জেলা পুলিশ,কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 23, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Chandpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Chandpur', N'জেলা পুলিশ, চাঁদপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chandpur'), 1, 24, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Brahmanbaria' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Brahmanbaria', N'জেলা পুলিশ, বাক্ষ্মণবাড়িয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Brahmanbaria'), 1, 25, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Noakhali' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Noakhali', N'জেলা পুলিশ,নোয়াখালী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Noakhali'), 1, 26, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Lakshmipur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Lakshmipur', N'জেলা পুলিশ, লক্ষ্মীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lakshmipur'), 1, 27, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Feni' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Feni', N'জেলা পুলিশ, ফেনী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Feni'), 1, 28, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Chattogram' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Chattogram', N'আরআরএফ, চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 29, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rajshahi Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rajshahi Range', N'রাজশাহী রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 30, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Rajshahi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Rajshahi', N'জেলা পুলিশ,রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 31, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Chapainawabganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Chapainawabganj', N'জেলা পুলিশ, চাঁপাইনবাবগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chapainawabganj'), 1, 32, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Naogaon' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Naogaon', N'জেলা পুলিশ, নওগাঁ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Naogaon'), 1, 33, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Natore' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Natore', N'জেলা পুলিশ, নাটোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Natore'), 1, 34, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Pabna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Pabna', N'জেলা পুলিশ, পাবনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pabna'), 1, 35, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Sirajganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Sirajganj', N'জেলা পুলিশ, সিরাজগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sirajganj'), 1, 36, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Bagura' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Bagura', N'জেলা পুলিশ, বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 37, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Joypurhat' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Joypurhat', N'জেলা পুলিশ, জয়পুরহাট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Joypurhat'), 1, 38, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Rajshahi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Rajshahi', N'আরআরএফ, রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 39, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khulna Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khulna Range', N'খুলনা রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 40, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Khulna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Khulna', N'জেলা পুলিশ,খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 41, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police  Jashore' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police  Jashore', N'জেলা পুলিশ,যশোর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jashore'), 1, 42, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Magura' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Magura', N'জেলা পুলিশ,মাগুরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Magura'), 1, 43, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Jhenaidah' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Jhenaidah', N'জেলা পুলিশ,ঝিনাইদহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jhenaidah'), 1, 44, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Chuadanga' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Chuadanga', N'জেলা পুলিশ চুয়াডাঙ্গা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chuadanga'), 1, 45, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Narail' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Narail', N'জেলা পুলিশ,নড়াইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narail'), 1, 46, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Satkhira' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Satkhira', N'জেলা পুলিশ,সাতক্ষীরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 47, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Bagerhat' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Bagerhat', N'জেলা পুলিশ,বাগেরহাট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 48, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Kushtia' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Kushtia', N'জেলা পুলিশ,কুষ্টিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kushtia'), 1, 49, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Meherpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Meherpur', N'জেলা পুলিশ,মেহেরপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Meherpur'), 1, 50, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Khulna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Khulna', N'আরআরএফ,খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 51, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sylhet Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sylhet Range', N'সিলেট রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 52, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Sylhet', N'জেলা পুলিশ,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 53, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Habiganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Habiganj', N'জেলা পুলিশ,হবিগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Habiganj'), 1, 54, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Sunamganj' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Sunamganj', N'জেলা পুলিশ,সুনামগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sunamganj'), 1, 55, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Moulovibazar' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Moulovibazar', N'জেলা পুলিশ,মৌলভীবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Moulvibazar'), 1, 56, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Sylhet', N'আরআরএফ,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 57, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Barishal Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Barishal Range', N'বরিশাল রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 58, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Barishal' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Barishal', N'জেলা পুলিশ,বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 59, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Jhalokathi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Jhalokathi', N'জেলা পুলিশ,ঝালকাঠী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jhalakathi'), 1, 60, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Bhola' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Bhola', N'জেলা পুলিশ,ভোলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bhola'), 1, 61, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Patuakhali' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Patuakhali', N'জেলা পুলিশ,পটুয়াখালী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Patuakhali'), 1, 62, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Pirojpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Pirojpur', N'জেলা পুলিশ,পিরোজপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pirojpur'), 1, 63, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Barguna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Barguna', N'জেলা পুলিশ,বরগুণা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barguna'), 1, 64, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Barishal' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Barishal', N'আরআরএফ,বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 65, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rangpur Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rangpur Range', N'রংপুর রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 66, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Rangpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Rangpur', N'জেলা পুলিশ,রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 67, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Gaibandha' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Gaibandha', N'জেলা পুলিশ,গাইবান্ধা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gaibandha'), 1, 68, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Nilphamari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Nilphamari', N'জেলা পুলিশ,নীলফামারী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 1, 69, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Kurigram' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Kurigram', N'জেলা পুলিশ,কুড়িগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kurigram'), 1, 70, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Lalmonirhat' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Lalmonirhat', N'জেলা পুলিশ,লালমনিরহাট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 71, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Dinajpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Dinajpur', N'জেলা পুলিশ,দিনাজপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 72, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Thakurgaon' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Thakurgaon', N'জেলা পুলিশ,ঠাকুরগাঁও', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 73, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Panchagar' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Panchagar', N'জেলা পুলিশ,পঞ্চগড়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Panchagarh'), 1, 74, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police RRF Rangpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police RRF Rangpur', N'আরআরএফ,রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 75, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mymensing Range' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mymensing Range', N'ময়মনসিংহ রেঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 76, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Mymensing' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Mymensing', N'জেলা পুলিশ,ময়মনসিংহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 77, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Netrakuna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Netrakuna', N'জেলা পুলিশ,নেত্রকোনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Netrokona'), 1, 78, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Sherpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Sherpur', N'জেলা পুলিশ,শেরপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sherpur'), 1, 79, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'District Police Jamalpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('District Police Jamalpur', N'জেলা পুলিশ,জামালপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jamalpur'), 1, 80, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RRF Mymensing' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RRF Mymensing', N'আরআরএফ,ময়মনসিংহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 81, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'DMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('DMP', N'ডিএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 82, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CMP', N'সিএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 83, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RMP', N'আরএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 84, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'KMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('KMP', N'কেএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 85, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SMP', N'সএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 86, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BMP', N'বিএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 87, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'RPMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('RPMP', N'আরপিএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 88, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'GMP' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('GMP', N'জিএমপি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 89, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police HQ', N'ইন্ডাস্ট্রিয়াল হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 90, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -01 Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -01 Dhaka', N'ইন্ডাস্ট্রিয়াল পুলিশ -০১, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 91, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -02 Gazipur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -02 Gazipur', N'ইন্ডাস্ট্রিয়াল পুলিশ -০২,গাজীৗপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 92, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -03 Chattogram' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -03 Chattogram', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৩,চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 93, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -04 Narayangang' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -04 Narayangang', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৪,নারায়নগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 94, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -05 Mymensing' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -05 Mymensing', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৫,ময়মনসিংহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 95, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -06 Khulna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -06 Khulna', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৬,খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 96, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -07 Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -07 Sylhet', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৭,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 97, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Industrial Police -08 Cumilla' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Industrial Police -08 Cumilla', N'ইন্ডাস্ট্রিয়াল পুলিশ -০৮,কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 98, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police HQ', N'হাইওয়ে পুলিশ হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 99, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police Cumilla' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police Cumilla', N'হাইওয়ে পুলিশ রিজিয়ন,কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 100, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police Gazipur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police Gazipur', N'হাইওয়ে পুলিশ রিজিয়ন,গাজীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 101, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police Bogura' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police Bogura', N'হাইওয়ে পুলিশ রিজিয়ন,বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 102, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police Madaripur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police Madaripur', N'হাইওয়ে পুলিশ রিজিয়ন,মাদারীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Faridpur'), 1, 103, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Highway Police Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Highway Police Sylhet', N'হাইওয়ে পুলিশ রিজিয়ন,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 104, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway Police HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway Police HQ', N'রেলওয়ে পুলিশ হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 105, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Dhaka', N'রেলওয়ে জেলা,ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 106, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Chattogram' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Chattogram', N'রেলওয়ে জেলা,চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 107, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Sayedpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Sayedpur', N'রেলওয়ে জেলা,সৈয়দপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 1, 108, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Pakshi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Pakshi', N'রেলওয়ে জেলা,পাকশী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pabna'), 1, 109, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Sylhet', N'রেলওয়ে জেলা,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 110, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Railway District Khulna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Railway District Khulna', N'রেলওয়ে জেলা,খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 111, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SB' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SB', N'এসবি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 112, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CID' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CID', N'সিআইডি,', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 113, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI HQ', N'পিবিআই,হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 114, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Dhaka Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Dhaka Division', N'পিবিআই,ঢাকা ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 115, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Chattogram Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Chattogram Division', N'পিবিআই,চট্টগ্রাম ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 116, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Rajshahi Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Rajshahi Division', N'পিবিআই,রাজশাহী ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 117, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Khulna Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Khulna Division', N'পিবিআই,খুলনা ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 118, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Sylhet Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Sylhet Division', N'পিবিআই,সিলেট ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 119, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Barishal Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Barishal Division', N'পিবিআই,বরিশাল ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 120, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Rangpur Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Rangpur Division', N'পিবিআই,রংপুর ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 121, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PBI Mymensing Division' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PBI Mymensing Division', N'পিবিআই,ময়মনসিংহ ডিভিশন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 122, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'River Police HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('River Police HQ', N'নৌপুলিশ হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 123, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Dhaka Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Dhaka Region River Police', N'নৌপুলিশ  ঢাকা অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 124, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Narayangang Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Narayangang Region River Police', N'নৌপুলিশ  নারায়নগঞ্জ অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 125, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Faridpur Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Faridpur Region River Police', N'নৌপুলিশ  ফরিদপুর অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Faridpur'), 1, 126, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tangail Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tangail Region River Police', N'নৌপুলিশ  টাঙ্গাইল অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 127, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Kishorgang Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Kishorgang Region River Police', N'নৌপুলিশ  কিশোরগঞ্জ অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kishoreganj'), 1, 128, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chandpur Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chandpur Region River Police', N'নৌপুলিশ  চাঁদপুর অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chandpur'), 1, 129, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khulna Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khulna Region River Police', N'নৌপুলিশ  খুলনা অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 130, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Barishal Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Barishal Region River Police', N'নৌপুলিশ  বরিশাল অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 131, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chattogram Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chattogram Region River Police', N'নৌপুলিশ  চট্টগ্রাম অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 132, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Rajshahi Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Rajshahi Region River Police', N'নৌপুলিশ  রাজশাহী অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 133, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Sylhet Region River Police' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Sylhet Region River Police', N'নৌপুলিশ  সিলেট অঞ্চল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 134, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police HQ', N'ট্যুরিস্ট পুলিশ হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 135, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Dhaka Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Dhaka Region', N'ট্যুরিস্ট পুলিশ ঢাকা রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 136, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Mymensing Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Mymensing Region', N'ট্যুরিস্ট পুলিশ ময়মনসিংহ রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 137, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Sylhet Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Sylhet Region', N'ট্যুরিস্ট পুলিশ সিলেট রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 138, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Khulna Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Khulna Region', N'ট্যুরিস্ট পুলিশ খুলনা রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 139, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Barishal Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Barishal Region', N'ট্যুরিস্ট পুলিশ বরিশাল রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 140, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Chattogram Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Chattogram Region', N'ট্যুরিস্ট পুলিশ চট্টগ্রাম রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 141, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Rangamati Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Rangamati Region', N'ট্যুরিস্ট পুলিশ রাঙ্গামাটি রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 142, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Cox''s Bazar Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Cox''s Bazar Region', N'ট্যুরিস্ট পুলিশ কক্সবাজার রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 143, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Rajshahi Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Rajshahi Region', N'ট্যুরিস্ট পুলিশ রাজশাহী রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 144, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Tourist Police Rangpur Region' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Tourist Police Rangpur Region', N'ট্যুরিস্ট পুলিশ রংপুর রিজিয়ন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 145, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN HQ', N'এপিবিএন হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 146, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 01' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 01', N'এপিবিএন -০১ উত্তরা, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 147, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 02' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 02', N'এপিবিএন -০২মুক্তাগাছা, ময়মনসিংহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 148, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 03' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 03', N'এপিবিএন -০৩ খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 149, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 04' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 04', N'এপিবিএন -০৪ বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 150, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 05' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 05', N'এপিবিএন -০৫,উত্তরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 151, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 06' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 06', N'এপিবিএন-০৬,মহলছড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 152, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 07' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 07', N'এপিবিএন -০৭,সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 153, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 08' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 08', N'এপিবিএন -০৮  উত্তরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 154, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 09' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 09', N'এপিবিএন -০৯,চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 155, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 10' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 10', N'এপিবিএন -১০,বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 156, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 11' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 11', N'এপিবিএন -১১,উত্তরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 157, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 12' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 12', N'এপিবিএন -১২,উত্তরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 158, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Airport APBN- 13' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Airport APBN- 13', N'এপিবিএন -১৩ এয়ারপোর্ট,ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 159, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBN- 14' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBN- 14', N'এপিবিএন -১৪,কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 160, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SPBN HQ' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SPBN HQ', N'এসপিবিএন হেঃকোঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 161, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SPBN-01' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SPBN-01', N'এসপিবিএন-০১', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 162, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SPBN-02' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SPBN-02', N'এসপিবিএন-০২', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 163, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Police Telecom' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Police Telecom', N'পুলিশ টেলিকম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 164, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BPA Sardah' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BPA Sardah', N'বিপিএ,সারদা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 165, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Police Staff College Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Police Staff College Dhaka', N'পুলিশ স্টাফ কলেজ,ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 166, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Gazipur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Gazipur', N'ইনসার্ভিস ট্রেনিং সেন্টার,গাজীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gazipur'), 1, 167, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Tangail' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Tangail', N'ইনসার্ভিস ট্রেনিং সেন্টার,টাঙ্গাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 168, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Madaripur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Madaripur', N'ইনসার্ভিস ট্রেনিং সেন্টার,মাদারীপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Madaripur'), 1, 169, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Mymensing' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Mymensing', N'ইনসার্ভিস ট্রেনিং সেন্টার,ময়মনসিংহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Mymensingh'), 1, 170, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Netrokona' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Netrokona', N'ইনসার্ভিস ট্রেনিং সেন্টার,নেত্রকোনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Netrokona'), 1, 171, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Jamalpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Jamalpur', N'ইনসার্ভিস ট্রেনিং সেন্টার,জামালপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jamalpur'), 1, 172, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Sherpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Sherpur', N'ইনসার্ভিস ট্রেনিং সেন্টার,শেরপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sherpur'), 1, 173, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Cox''s Bazar' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Cox''s Bazar', N'ইনসার্ভিস ট্রেনিং সেন্টার,কক্সবাজার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 174, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Bandarban' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Bandarban', N'ইনসার্ভিস ট্রেনিং সেন্টার,বান্দরবান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bandarban'), 1, 175, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Noakhali' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Noakhali', N'ইনসার্ভিস ট্রেনিং সেন্টার,নোয়াখালী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Noakhali'), 1, 176, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Cumilla' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Cumilla', N'ইনসার্ভিস ট্রেনিং সেন্টার,কুমিল্লা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Comilla'), 1, 177, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Khagrachari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Khagrachari', N'ইনসার্ভিস ট্রেনিং সেন্টার,খাগড়াছড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 178, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Rajshahi' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Rajshahi', N'ইনসার্ভিস ট্রেনিং সেন্টার,রাজশাহী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rajshahi'), 1, 179, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Naogaon' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Naogaon', N'ইনসার্ভিস ট্রেনিং সেন্টার,নওগাঁ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Naogaon'), 1, 180, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Bogura' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Bogura', N'ইনসার্ভিস ট্রেনিং সেন্টার,বগুড়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bogura'), 1, 181, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Sirajgang' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Sirajgang', N'ইনসার্ভিস ট্রেনিং সেন্টার,সিরাজগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sirajganj'), 1, 182, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Gaibandha' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Gaibandha', N'ইনসার্ভিস ট্রেনিং সেন্টার,গাইবান্ধা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Gaibandha'), 1, 183, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Lalmonirhat' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Lalmonirhat', N'ইনসার্ভিস ট্রেনিং সেন্টার,লালমনিরহাট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Lalmonirhat'), 1, 184, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre, Nilphamari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre, Nilphamari', N'ইনসার্ভিস ট্রেনিং সেন্টার,নীলফামারী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Nilphamari'), 1, 185, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Dinazpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Dinazpur', N'ইনসার্ভিস ট্রেনিং সেন্টার, দিনাজপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dinajpur'), 1, 186, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Thakurgaon' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Thakurgaon', N'ইনসার্ভিস ট্রেনিং সেন্টার, ঠাকুরগাঁও', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Thakurgaon'), 1, 187, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Satkhira' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Satkhira', N'ইনসার্ভিস ট্রেনিং সেন্টার, সাতক্ষীরা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Satkhira'), 1, 188, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Jhenaidah' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Jhenaidah', N'ইনসার্ভিস ট্রেনিং সেন্টার, ঝিনাইদহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jhenaidah'), 1, 189, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Kushtia' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Kushtia', N'ইনসার্ভিস ট্রেনিং সেন্টার, কুষ্টিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Kushtia'), 1, 190, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Habigang' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Habigang', N'ইনসার্ভিস ট্রেনিং সেন্টার, হবিগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Habiganj'), 1, 191, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Sunamgang' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Sunamgang', N'ইনসার্ভিস ট্রেনিং সেন্টার, সুনামগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sunamganj'), 1, 192, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Sylhet' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Sylhet', N'ইনসার্ভিস ট্রেনিং সেন্টার, সিলেট', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Sylhet'), 1, 193, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Barishal' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Barishal', N'ইনসার্ভিস ট্রেনিং সেন্টার, বরিশাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Barisal'), 1, 194, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'In-Service Training Centre Pirojpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('In-Service Training Centre Pirojpur', N'ইনসার্ভিস ট্রেনিং সেন্টার, পিরোজপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Pirojpur'), 1, 195, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PTC Tangail' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PTC Tangail', N'পিটিসি, টাঙ্গাইল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Tangail'), 1, 196, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PTC Khulna' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PTC Khulna', N'পুলিশ ট্রেনিং সেন্টার, খুলনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 197, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PTC Noakhali' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PTC Noakhali', N'পুলিশ ট্রেনিং সেন্টার, নোয়াখালী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Noakhali'), 1, 198, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PTC Rangpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PTC Rangpur', N'পুলিশ ট্রেনিং সেন্টার, রংপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangpur'), 1, 199, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'APBn STC Khagrachari' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('APBn STC Khagrachari', N'এপিবিএন বিশেষায়িত ট্রেনিং সেন্টার, খাগড়াছড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 200, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'PSTS Betbunia' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('PSTS Betbunia', N'পিএসটিএস, বেতবুনিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khagrachhari'), 1, 201, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'TDS Dhaka' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('TDS Dhaka', N'টিডিএস, ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 202, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'TDS Jamalpur' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('TDS Jamalpur', N'টিডিএস, জামালপুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Jamalpur'), 1, 203, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'CPH Rajarbag' AND ParentOrg = @PolId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('CPH Rajarbag', N'সিপিএইচ রাজারবাগ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 204, @PolId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @PolId);
PRINT 'Police MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
