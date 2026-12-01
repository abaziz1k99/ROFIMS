-- ============================================================================
-- Seed Bangladesh Navy mother organization + units into dbo.MotherOrg
--   Root org 'Navy' (ParentOrg = NULL) with child units.
--   DistrictId resolved by name lookup against dbo.CommonCode (CodeType='District').
-- Source: MO_Unit_Nevy.xlsx (Ser, Unit Name EN/BN, Location District)
-- District-name normalization applied to match Seed_CommonCode_Division_District_Upazila.sql:
--   Cox's Bazar -> Coxsbazar | Potuakhali -> Patuakhali
-- Idempotent: re-runnable; existence checked by OrgNameEN under the Navy parent.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- ---------- Root mother org: Navy ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Navy' AND ParentOrg IS NULL)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Navy', N'বাংলাদেশ নৌবাহিনী', 1, 0, NULL, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

DECLARE @NavId int = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Navy' AND ParentOrg IS NULL);

-- ---------- Navy units (children of Navy) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNDB Gangchil' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNDB Gangchil', N'বিএনডিবি গাংচিল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 1, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'DEW Narayangang' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('DEW Narayangang', N'ডিইডব্লিউ নারায়ণগঞ্জ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Narayanganj'), 1, 2, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Haji Mohsin' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Haji Mohsin', N'বানৌজা হাজী মহসীন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 3, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Dhaka' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Dhaka', N'বানৌজা ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 4, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'NSSD Dhaka' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('NSSD Dhaka', N'এনএসএসডি ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 5, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BSD(N) Dhaka' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BSD(N) Dhaka', N'বিএসডি(নৌ) ঢাকা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Dhaka'), 1, 6, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Khalid Bin Walid' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Khalid Bin Walid', N'বানৌজা খালিদ বিন ওয়ালিদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 7, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Somudra Avijan' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Somudra Avijan', N'বানৌজা সমুদ্র অভিযান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 8, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Prottoy' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Prottoy', N'বানৌজা প্রত্যয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 9, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Prottasha' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Prottasha', N'বানৌজা প্রত্যাশা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 10, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shadhinota' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shadhinota', N'বানৌজা স্বাধীনতা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 11, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Sagor' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Sagor', N'বানৌজা সাগর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 12, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shapla' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shapla', N'বানৌজা শাপলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 13, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Madhumati' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Madhumati', N'বানৌজা মধুমতি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 14, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Durjoy' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Durjoy', N'বানৌজা দূর্জয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 15, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Nirmul' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Nirmul', N'বানৌজা নির্মূল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 16, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Atandra' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Atandra', N'বানৌজা অতন্দ্র', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 17, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Durdanta' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Durdanta', N'বানৌজা দুর্দান্ত', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 18, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Anirban' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Anirban', N'বানৌজা অর্নিবান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 19, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Khan Jahan Ali' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Khan Jahan Ali', N'বানৌজা খান জাহান আলী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 20, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Khadem' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Khadem', N'বানৌজা খাদেম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 21, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Surma' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Surma', N'বানৌজা সুরমা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 22, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaheed Farid' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaheed Farid', N'বানৌজা শহীদ ফরিদ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 23, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaheed Daulat' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaheed Daulat', N'বানৌজা শহীদ দৌলত', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 24, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaheed Mohibullah' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaheed Mohibullah', N'বানৌজা শহীদ মহিবুল্লাহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 25, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Dhanshiri' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Dhanshiri', N'বানৌজা ধানসিঁড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 26, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Durdharsha' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Durdharsha', N'বানৌজা দুর্ধর্ষ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 27, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Dordanda' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Dordanda', N'বানৌজা দোর্দণ্ড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 28, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Somudra Joy' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Somudra Joy', N'বানৌজা সমুদ্র জয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 29, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shongram' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shongram', N'বানৌজা সংগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 30, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNT Shibsha' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNT Shibsha', N'বানৌটা শিবসা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 31, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNT Sebak' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNT Sebak', N'বানৌটা সেবক', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 32, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Hatia' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Hatia', N'বানৌজা হাতিয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 33, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Tuna' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Tuna', N'বানৌজা টুনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 34, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Dolphin' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Dolphin', N'বানৌজা ডলফিন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 35, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Penguin' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Penguin', N'বানৌজা পেঙ্গুইন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 36, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Sondip' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Sondip', N'বানৌজা সন্দীপ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 37, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Timi' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Timi', N'বানৌজা তিমি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 38, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNDB Masranga' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNDB Masranga', N'বানৌজা মাছরাঙ্গা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 39, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'LCVP-012' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('LCVP-012', N'এলসিভিপি-০১২', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 40, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'LCVP-013' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('LCVP-013', N'এলসিভিপি-০১৩', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 41, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNT Rupsha' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNT Rupsha', N'বানৌটা রূপসা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 42, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Tallashi' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Tallashi', N'বানৌজা তল্লাশি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 43, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Kushiyara' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Kushiyara', N'বানৌজা কুশিয়ারা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 44, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Surovi' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Surovi', N'বানৌজা সুরভী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 45, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNDB Pankhouri' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNDB Pankhouri', N'বিএনডিবি পানকৌড়ি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 46, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Umar Farooq' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Umar Farooq', N'বানৌজা ওমর ফারুক', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 47, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Abu Ubaidah' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Abu Ubaidah', N'বানৌজা আবু উবাইদাহ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 48, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Ali Haider' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Ali Haider', N'বানৌজা আলী হায়দার', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 49, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Abu Bakar' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Abu Bakar', N'বানৌজা আবু বকর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 50, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Dhaleshwari' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Dhaleshwari', N'বানৌজা ধলেশ্বরী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 51, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Bijoy' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Bijoy', N'বানৌজা বিজয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 52, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Kapatakhaya' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Kapatakhaya', N'বানৌজা কপোতাক্ষ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 53, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Gomati' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Gomati', N'বানৌজা গোমতি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 54, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Karotoa' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Karotoa', N'বানৌজা করতোয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 55, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Durgam' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Durgam', N'বানৌজা দুর্গম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 56, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Nishan' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Nishan', N'বানৌজা নিশান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 57, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Barkat' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Barkat', N'বানৌজা বরকত', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 58, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Salam' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Salam', N'বানৌজা সালাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 59, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Turag' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Turag', N'বানৌজা তুরাগ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 60, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Sangu' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Sangu', N'বানৌজা সাংগু', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 61, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Jamuna' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Jamuna', N'বানৌজা যমুনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 62, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Meghna' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Meghna', N'বানৌজা মেঘনা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 63, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Chitra' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Chitra', N'বানৌজা চিত্রা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 64, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Titas' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Titas', N'বানৌজা তিতাস', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 65, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'LCVP-011' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('LCVP-011', N'এলসিভিপি-০১১', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 66, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'LCT-105' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('LCT-105', N'এলসিটি-১০৫', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 67, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaheed Akhtaruddin' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaheed Akhtaruddin', N'বানৌজা শহীদ আখতার উদ্দিন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 68, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Padma' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Padma', N'বানৌজা পদ্মা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 69, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Aparajeya' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Aparajeya', N'বানৌজা অপরাজেয়', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 70, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Biskhali' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Biskhali', N'বানৌজা বিষখালী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 71, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Adomya' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Adomya', N'বানৌজা অদম্য', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 72, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaikat' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaikat', N'বানৌজা সৈকত', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 73, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'LCT-103' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('LCT-103', N'এলসিটি-১০৩', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 74, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNFD Sundarban' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNFD Sundarban', N'বিএনএফডি সুন্দরবন', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 75, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNFC Balaban' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNFC Balaban', N'বিএনএফসি বলবান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 76, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaibal' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaibal', N'বানৌজা শৈবাল', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 77, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Anushandhan' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Anushandhan', N'বানৌজা অনুসন্ধান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 78, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Darshak' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Darshak', N'বানৌজা দর্শক', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 79, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Nabajatra' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Nabajatra', N'বানৌজা নবযাত্রা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 80, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Joyjatra' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Joyjatra', N'বানৌজা জয়যাত্রা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 81, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNT Halda' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNT Halda', N'বানৌটা হালদা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 82, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNT Passur' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNT Passur', N'বানৌটা পশুর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 83, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Pekua' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Pekua', N'বানৌজা পেকুয়া', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Coxsbazar'), 1, 84, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Issa Khan' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Issa Khan', N'বানৌজা ঈসা খান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 85, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Patenga' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Patenga', N'বানৌজা পতেঙ্গা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 86, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Nirvik' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Nirvik', N'বানৌজা নির্ভীক', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 87, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Ulka' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Ulka', N'বানৌজা উল্কা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 88, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Bhatiary' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Bhatiary', N'বানৌজা ভাটিয়ারী', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 89, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Bangladesh Naval Academy' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Bangladesh Naval Academy', N'বাংলাদেশ নেভাল একাডেমি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 90, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Mongla' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Mongla', N'বানৌজা মোংলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 91, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Sher-E-Bangla' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Sher-E-Bangla', N'বানৌজা শের-ই-বাংলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Patuakhali'), 1, 92, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SOLAM' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SOLAM', N'সোলাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 93, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Titumir' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Titumir', N'বানৌজা তিতুমীর', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 94, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Khulna Shipyard Ltd' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Khulna Shipyard Ltd', N'খুলনা শিপইয়ার্ড লিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 95, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Upasham' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Upasham', N'বানৌজা উপশম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Khulna'), 1, 96, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chattogram Drydock Ltd' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chattogram Drydock Ltd', N'চট্টগ্রাম ড্রাইডক লিঃ', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 97, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNHOC' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNHOC', N'বিএনএইচওসি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 98, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNS Shaheed Moazzem' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNS Shaheed Moazzem', N'বানৌজা শহীদ মোয়াজ্জম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Rangamati'), 1, 99, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Chattogram Port Authority' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Chattogram Port Authority', N'চট্টগ্রাম পোর্ট অথরিটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 100, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Paira Port Authority' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Paira Port Authority', N'পাইরা পোর্ট অথরিটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Patuakhali'), 1, 101, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'Mongla port Authority' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('Mongla port Authority', N'মোংলা পোর্ট অথরিটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 102, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BN Dockyard' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BN Dockyard', N'বিএন ডকইয়ার্ড', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 103, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'NSSD Chattogram' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('NSSD Chattogram', N'এনএসএসডি চট্টগ্রাম', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 104, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'SMWT' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('SMWT', N'এসএমডব্লিউটি', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 105, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BN Dockyard Mongla' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BN Dockyard Mongla', N'বিএন ডকইয়ার্ড মোংলা', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Bagerhat'), 1, 106, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrg WHERE OrgNameEN = 'BNFC Boliyan' AND ParentOrg = @NavId)
  INSERT INTO dbo.MotherOrg (OrgNameEN, OrgNameBN, DistrictId, Status, SortOrder, ParentOrg, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
  VALUES ('BNFC Boliyan', N'বিএনএফসি বলিয়ান', (SELECT TOP 1 CodeId FROM dbo.CommonCode WHERE CodeType='District' AND CodeValueEN='Chattogram'), 1, 107, @NavId, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET());

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.MotherOrg WHERE ParentOrg = @NavId);
PRINT 'Navy MotherOrg seed completed. Child units now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
