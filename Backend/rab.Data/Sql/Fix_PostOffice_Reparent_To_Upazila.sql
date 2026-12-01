-- ============================================================================
-- Re-parent PostOffice rows that were attached directly to a District (the
-- seed's fallback) to their correct Upazila.
--
-- Why: hierarchy is Division(1) -> District(2) -> Upazila(3) -> PostOffice(4).
-- 226 post offices got ParentCodeId = a District because their upazila name
-- didn't match a seeded Upazila at seed time, so the UI (which walks
-- PostOffice -> Upazila -> District -> Division) shows them as parent-less.
--
-- This script maps the ones that DO belong to a seeded upazila and re-parents
-- them. Genuine city-thana post offices (Dhaka/Chittagong/Khulna/Rajshahi
-- metro, Narayanganj city, etc.) have no upazila and are intentionally left
-- under the district; they're listed in the final "still under district" report.
--
-- Resolution key: Upazila name + District name (some upazila names repeat
-- across districts, e.g. 'Kaliganj', 'Companiganj', 'Durgapur').
-- Idempotent & safe: only touches PostOffice rows whose current parent is a
-- District; matches each mapping row by the post office's exact CodeValueEN.
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

-- (PostOfficeName, TargetUpazila, TargetDistrict)
DECLARE @Map TABLE (PoName nvarchar(255), Upazila nvarchar(255), District nvarchar(255));
INSERT INTO @Map (PoName, Upazila, District) VALUES
 (N'Rayenda (Sharankhola) UPO',N'Sarankhola',N'Bagerhat'),
 (N'Mongla Port SO',N'Mongla',N'Bagerhat'),
 (N'Barjalia (Hijla) UPo',N'Hizla',N'Barisal'),
 (N'Sahebgonj (Bakhergonj) UPO',N'Bakerganj',N'Barisal'),
 (N'Hat Shasigonj (Tazimuddin)',N'Tazumuddin',N'Bhola'),
 (N'Dunat UPO',N'Dhunot',N'Bogura'),
 (N'Gosaibari EDSO',N'Dhunot',N'Bogura'),
 (N'Kahalu UPO',N'Kahaloo',N'Bogura'),
 (N'Patia Head Office',N'Patiya',N'Chattogram'),
 (N'Budhpara',N'Patiya',N'Chattogram'),
 (N'East Joara',N'Chandanaish',N'Chattogram'),
 (N'Gachbaria',N'Chandanaish',N'Chattogram'),
 (N'Dohazari',N'Chandanaish',N'Chattogram'),
 (N'Barma',N'Chandanaish',N'Chattogram'),
 (N'Jaldi',N'Banshkhali',N'Chattogram'),
 (N'Khan Bahadur Bazar',N'Banshkhali',N'Chattogram'),
 (N'Gunagari',N'Banshkhali',N'Chattogram'),
 (N'Banigram',N'Banshkhali',N'Chattogram'),
 (N'Maharajgonj (Kaharul) UPO',N'Kaharol',N'Dinajpur'),
 (N'Setabgonj UPO',N'Bochaganj',N'Dinajpur'),
 (N'Nababgonj UPO',N'Nawabganj',N'Dinajpur'),
 (N'Bonarpara (Saghate)',N'Saghata',N'Gaibandha'),
 (N'Saghata SO',N'Saghata',N'Gaibandha'),
 (N'Monnonagar UPO',N'Gazipur Sadar',N'Gazipur'),
 (N'Nishatnagar SO',N'Gazipur Sadar',N'Gazipur'),
 (N'Ershadnagar',N'Gazipur Sadar',N'Gazipur'),
 (N'Kalauk UPO',N'Lakhai',N'Habiganj'),
 (N'Lakhai SO',N'Lakhai',N'Habiganj'),
 (N'Chawgacha UPO',N'Chougachha',N'Jashore'),
 (N'Noapara (Avay Nagar) UPO',N'Abhaynagar',N'Jashore'),
 (N'Rajhat SO',N'Abhaynagar',N'Jashore'),
 (N'Bhugilhat SO',N'Abhaynagar',N'Jashore'),
 (N'Naldanga (Kaligonj) UPO',N'Kaliganj',N'Jhenaidah'),
 (N'Hatbar Bazar SO',N'Kaliganj',N'Jhenaidah'),
 (N'Lakshmi Chari UPO',N'Laxmichhari',N'Khagrachhari'),
 (N'Phultala',N'Fultola',N'Khulna'),
 (N'Alaipur',N'Paikgasa',N'Khulna'),
 (N'Rupsha',N'Rupsha',N'Khulna'),
 (N'Belphulia',N'Dumuria',N'Khulna'),
 (N'Sajiara',N'Dumuria',N'Khulna'),
 (N'Ghonabanda',N'Dumuria',N'Khulna'),
 (N'Chuknagar',N'Dumuria',N'Khulna'),
 (N'Shahapur',N'Dumuria',N'Khulna'),
 (N'Chalna Bazar',N'Dakop',N'Khulna'),
 (N'Dakup',N'Dakop',N'Khulna'),
 (N'Bajua',N'Dakop',N'Khulna'),
 (N'Nalian',N'Dakop',N'Khulna'),
 (N'Paikgachha',N'Paikgasa',N'Khulna'),
 (N'Godaipur',N'Paikgasa',N'Khulna'),
 (N'Kapilmoni',N'Paikgasa',N'Khulna'),
 (N'Katipara',N'Paikgasa',N'Khulna'),
 (N'Chandkhali',N'Paikgasa',N'Khulna'),
 (N'Garaikhali',N'Paikgasa',N'Khulna'),
 (N'Madinabad',N'Koyra',N'Khulna'),
 (N'Amadee',N'Koyra',N'Khulna'),
 (N'Roypur UPO',N'Raipur',N'Lakshmipur'),
 (N'Rakhalia Bazar SO',N'Raipur',N'Lakshmipur'),
 (N'Nager Dighir Par SO',N'Raipur',N'Lakshmipur'),
 (N'Haidergonj SO',N'Raipur',N'Lakshmipur'),
 (N'Bhua Bari EDSO',N'Raipur',N'Lakshmipur'),
 (N'Char Alexander (Rangamati) UPO',N'Ramgati',N'Lakshmipur'),
 (N'Hajeer Hat SO',N'Ramgati',N'Lakshmipur'),
 (N'Ramgatir Hat SO',N'Ramgati',N'Lakshmipur'),
 (N'Tushbhanader UPO',N'Kaliganj',N'Lalmonirhat'),
 (N'Arpara (Salikha) UPO',N'Shalikha',N'Magura'),
 (N'Kamalgonj UPO',N'Kamolganj',N'Moulvibazar'),
 (N'Keramotnagar Bhanugach SO',N'Kamolganj',N'Moulvibazar'),
 (N'Patrakhula SO',N'Kamolganj',N'Moulvibazar'),
 (N'Samsher Nagar SO',N'Kamolganj',N'Moulvibazar'),
 (N'Munshi Bazar SO',N'Kamolganj',N'Moulvibazar'),
 (N'Louhajong UPO',N'Louhajanj',N'Munshiganj'),
 (N'Korhati EDSO',N'Louhajanj',N'Munshiganj'),
 (N'Haldia SO',N'Louhajanj',N'Munshiganj'),
 (N'Haridia EDSO',N'Louhajanj',N'Munshiganj'),
 (N'Gourgonj EDSO',N'Louhajanj',N'Munshiganj'),
 (N'Medini Mandal EDSO',N'Louhajanj',N'Munshiganj'),
 (N'Fulpur',N'Phulpur',N'Mymensingh'),
 (N'Tarakanda',N'Tarakanda',N'Mymensingh'),
 (N'Nitpur (Pursa) UPO',N'Porsha',N'Naogaon'),
 (N'Pursa EDSO',N'Porsha',N'Naogaon'),
 (N'Ganguria EDSO',N'Porsha',N'Naogaon'),
 (N'Ahsangonj (Atral) UPO',N'Atrai',N'Naogaon'),
 (N'Bandai Khara SO',N'Atrai',N'Naogaon'),
 (N'Dhobaura UPO',N'Dhobaura',N'Mymensingh'),  -- Netrokona PO file-tagged; see note
 (N'Susang UPO',N'Durgapur',N'Netrokona'),
 (N'Dharampasa UPO',N'Dharmapasha',N'Netrokona'),
 (N'Madhya Nagar UPO',N'Madhyanagar',N'Netrokona'),
 (N'Bashurhat (Companigonj) UPO',N'Companiganj',N'Noakhali'),
 (N'Charhazari EDSO',N'Companiganj',N'Noakhali'),
 (N'Senbagh UPO',N'Senbagh',N'Noakhali'),
 (N'Kalyandi EDSO',N'Senbagh',N'Noakhali'),
 (N'Bijbag SO',N'Senbagh',N'Noakhali'),
 (N'Kankirhat EDSO',N'Senbagh',N'Noakhali'),
 (N'Chhatterpalya SO',N'Senbagh',N'Noakhali'),
 (N'TP Lemua SO',N'Senbagh',N'Noakhali'),
 (N'Debattar (Afgaria) UPO',N'Atghoria',N'Pabna'),
 (N'Iswardi UPO',N'Ishurdi',N'Pabna'),
 (N'Dapari EDSO',N'Ishurdi',N'Pabna'),
 (N'Pakshi SO',N'Ishurdi',N'Pabna'),
 (N'Rajapur Hat SO',N'Ishurdi',N'Pabna'),
 (N'Ban Wari Nagar (Farifpur)',N'Faridpur',N'Pabna'),
 (N'Chotodab (Atwar) UPO',N'Atwari',N'Panchagarh'),
 (N'Swarupkati UPO',N'Nesarabad',N'Pirojpur'),
 (N'Darus Sunnat SO',N'Nesarabad',N'Pirojpur'),
 (N'Kaurikhara SO',N'Nesarabad',N'Pirojpur'),
 (N'Jalabari SO',N'Nesarabad',N'Pirojpur'),
 (N'Goalondo UPO',N'Goalanda',N'Rajbari'),
 (N'Khankhanapur SO',N'Rajbari Sadar',N'Rajbari'),
 (N'Lalitgonj UPO',N'Paba',N'Rajshahi'),
 (N'Rakshahi Sugar Mills SO',N'Paba',N'Rajshahi'),
 (N'Shyampur EDSO',N'Paba',N'Rajshahi'),
 (N'Naohata Bazar SO',N'Paba',N'Rajshahi'),
 (N'Khodemohanpur(Mohanpur) UPO',N'Mohonpur',N'Rajshahi'),
 (N'Kalampati (Kaokhali) UPO',N'Kawkhali',N'Rangamati'),
 (N'Betbunia SO',N'Kawkhali',N'Rangamati'),
 (N'Longdu UPO',N'Langadu',N'Rangamati'),
 (N'Marishya (Bagaichari) UPO',N'Baghaichari',N'Rangamati'),
 (N'Jangira UPO',N'Zajira',N'Shariatpur'),
 (N'Demuday UPO',N'Damudya',N'Shariatpur'),
 (N'Dhangarha (Roygonj) UPO',N'Raigonj',N'Sirajganj'),
 (N'Malunga SO',N'Raigonj',N'Sirajganj'),
 (N'Sanchana (Jamalgonj) UPO',N'Jamalganj',N'Sunamganj'),
 (N'Dirai Chandpur (Dirai) UPO',N'Derai',N'Sunamganj'),
 (N'Jagadal EDSO',N'Derai',N'Sunamganj'),
 (N'Ghunghiargaon (Sallah) UPO',N'Shalla',N'Sunamganj'),
 (N'Companigonj Nutun Bazar (Companigonj) UPO',N'Companiganj',N'Sylhet'),
 (N'Jakigonj UPO',N'Zakiganj',N'Sylhet'),
 (N'Ishamati SO',N'Zakiganj',N'Sylhet');

-- Netrokona Dhobaura post offices were tagged to district Netrokona in the seed,
-- but 'Dhobaura' upazila is seeded under district Mymensingh. Override here so
-- they resolve correctly regardless of which district the upazila lives under.
UPDATE @Map SET District = N'Mymensingh' WHERE Upazila = N'Dhobaura';
INSERT INTO @Map (PoName, Upazila, District) VALUES
 (N'Sakuai EDSO',N'Dhobaura',N'Mymensingh');

-- Resolve each mapping to a concrete Upazila CodeId (Upazila name + its District).
;WITH Target AS (
  SELECT m.PoName, u.CodeId AS UpazilaCodeId
  FROM @Map m
  JOIN dbo.CommonCode d ON d.CodeType='District' AND d.CodeValueEN = m.District
  JOIN dbo.CommonCode u ON u.CodeType='Upazila' AND u.CodeValueEN = m.Upazila
                       AND u.ParentCodeId = d.CodeId
)
UPDATE po
  SET po.ParentCodeId = t.UpazilaCodeId,
      po.Level        = 4,
      po.LastUpdatedBy= 'System',
      po.Lastupdate   = SYSDATETIMEOFFSET()
FROM dbo.CommonCode po
JOIN Target t ON t.PoName = po.CodeValueEN
JOIN dbo.CommonCode cur ON cur.CodeId = po.ParentCodeId     -- current parent...
WHERE po.CodeType = 'PostOffice'
  AND cur.CodeType = 'District';                            -- ...is a District (the bug)

DECLARE @Fixed int = @@ROWCOUNT;

COMMIT TRAN;

PRINT 'Re-parented ' + CAST(@Fixed AS varchar(10)) + ' post offices to their upazila.';

-- ---- Report: post offices STILL attached directly to a District ------------
-- Expect the metro/city-thana set (Dhaka, Chittagong, Khulna, Rajshahi,
-- Narayanganj city, etc.) plus any cross-district edge cases left untouched.
PRINT 'Remaining post offices still under a District (no upazila):';
SELECT po.CodeId, po.CodeValueEN, po.CommCode, p.CodeValueEN AS DistrictParent
FROM dbo.CommonCode po
JOIN dbo.CommonCode p ON p.CodeId = po.ParentCodeId
WHERE po.CodeType = 'PostOffice' AND p.CodeType = 'District'
ORDER BY p.CodeValueEN, po.CodeValueEN;
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
