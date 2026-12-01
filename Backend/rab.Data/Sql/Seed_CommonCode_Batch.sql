-- ============================================================================
-- Seed Batch values into dbo.CommonCode  (CodeType = 'Batch')
-- Source: AIR Force.xlsx, Army.xlsx, Navy.xlsx (Batch Setup sheet)
-- OrgId resolved from dbo.MotherOrg root org (ParentOrg IS NULL).
-- Idempotent: re-runnable; existence checked by (OrgId, CodeType, CodeValueEN).
-- CodeId is IDENTITY (auto). SortOrder = seniority (source row order).
-- Totals: Air Force=34, Army=189, Navy=147, ALL=370
-- ============================================================================

SET NOCOUNT ON;
BEGIN TRY
BEGIN TRAN;

DECLARE @OrgId int;

-- ---------------- Air Force (34 batches) ----------------
SET @OrgId = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Air Force' AND ParentOrg IS NULL);
IF @OrgId IS NULL
  THROW 50000, 'MotherOrg root "Air Force" not found. Run Seed_MotherOrg_AirForce.sql first.', 1;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT '55 FCC',      N'৫৫ এফসিসি'                             , 1 UNION ALL
  SELECT '56 FCC',      N'৫৬ এফসিসি'                             , 2 UNION ALL
  SELECT '57 FCC',      N'৫৭ এফসিসি'                             , 3 UNION ALL
  SELECT '58 FCC',      N'৫৮ এফসিসি'                             , 4 UNION ALL
  SELECT '59 FCC',      N'৫৯ এফসিসি'                             , 5 UNION ALL
  SELECT '60 FCC',      N'৬০ এফসিসি'                             , 6 UNION ALL
  SELECT '61 FCC',      N'৬১ এফসিসি'                             , 7 UNION ALL
  SELECT '62 FCC',      N'৬২ এফসিসি'                             , 8 UNION ALL
  SELECT '63 FCC',      N'৬৩ এফসিসি'                             , 9 UNION ALL
  SELECT '64 FCC',      N'৬৪ এফসিসি'                             , 10 UNION ALL
  SELECT '65 FCC',      N'৬৫ এফসিসি'                             , 11 UNION ALL
  SELECT '66 FCC',      N'৬৬ এফসিসি'                             , 12 UNION ALL
  SELECT '67 FCC',      N'৬৭ এফসিসি'                             , 13 UNION ALL
  SELECT '68 FCC',      N'৬৮ এফসিসি'                             , 14 UNION ALL
  SELECT '69 FCC',      N'৬৯ এফসিসি'                             , 15 UNION ALL
  SELECT '70 FCC',      N'৭০ এফসিসি'                             , 16 UNION ALL
  SELECT '71 FCC',      N'৭১ এফসিসি'                             , 17 UNION ALL
  SELECT '72 FCC',      N'৭২ এফসিসি'                             , 18 UNION ALL
  SELECT '73 FCC',      N'৭৩ এফসিসি'                             , 19 UNION ALL
  SELECT '74 FCC',      N'৭৪ এফসিসি'                             , 20 UNION ALL
  SELECT '75 BAFA',     N'৭৫ বাফা'                               , 21 UNION ALL
  SELECT '76 BAFA',     N'৭৬ বাফা'                               , 22 UNION ALL
  SELECT '77 BAFA',     N'৭৭ বাফা'                               , 23 UNION ALL
  SELECT '78 BAFA',     N'৭৮ বাফা'                               , 24 UNION ALL
  SELECT '79 BAFA',     N'৭৯ বাফা'                               , 25 UNION ALL
  SELECT '80 BAFA',     N'৮০ বাফা'                               , 26 UNION ALL
  SELECT '81 BAFA',     N'৮১ বাফা'                               , 27 UNION ALL
  SELECT '82 BAFA',     N'৮২ বাফা'                               , 28 UNION ALL
  SELECT '83 BAFA',     N'৮৩ বাফা'                               , 29 UNION ALL
  SELECT '84 BAFA',     N'৮৪ বাফা'                               , 30 UNION ALL
  SELECT '85 BAFA',     N'৮৫ বাফা'                               , 31 UNION ALL
  SELECT '86 BAFA',     N'৮৬ বাফা'                               , 32 UNION ALL
  SELECT '87 BAFA',     N'৮৭ বাফা'                               , 33 UNION ALL
  SELECT '88 BAFA',     N'৮৮ বাফা'                               , 34
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'Batch', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.OrgId = @OrgId AND c.CodeType = 'Batch' AND c.CodeValueEN = s.CodeValueEN
);

-- ---------------- Army (189 batches) ----------------
SET @OrgId = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Army' AND ParentOrg IS NULL);
IF @OrgId IS NULL
  THROW 50000, 'MotherOrg root "Army" not found. Run Seed_MotherOrg_Army.sql first.', 1;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT '40 BMA L/C',                                       N'৪০ বিএমএ লং কোর্স'                     , 1 UNION ALL
  SELECT '26 DSSC-GL (40 BMA L/C)',                          N'২৬ ডিএসএসসি-জিএল (৪০ বিএমএ)'           , 2 UNION ALL
  SELECT '41 BMA L/C',                                       N'৪১ বিএমএ লং কোর্স'                     , 3 UNION ALL
  SELECT '27 DSSC-GL (41 BMA L/C)',                          N'২৭ ডিএসএসসি-জিএল (৪১ বিএমএ)'           , 4 UNION ALL
  SELECT '42 BMA L/C',                                       N'৪২ বিএমএ লং কোর্স'                     , 5 UNION ALL
  SELECT '28 DSSC-GL (42 BMA L/C)',                          N'২৮ ডিএসএসসি-জিএল (৪২ বিএমএ)'           , 6 UNION ALL
  SELECT '16 BMA Spl-AEC (42 BMA L/C)',                      N'১৬ বিএমএ স্পেশাল-এইসি (৪২ বিএমএ)'      , 7 UNION ALL
  SELECT '43 BMA L/C',                                       N'৪৩ বিএমএ লং কোর্স'                     , 8 UNION ALL
  SELECT '29 DSSC-GL (43 BMA L/C)',                          N'২৯ ডিএসএসসি-জিএল (৪৩ বিএমএ)'           , 9 UNION ALL
  SELECT '17 BMA Spl-AEC (43 BMA L/C)',                      N'১৭ বিএমএ স্পেশাল-এইসি (৪৩ বিএমএ)'      , 10 UNION ALL
  SELECT '24 DSSC- RV&FC (43 BMA L/C)',                      N'২৪ ডিএসএসসি-আরভিএন্ডএফসি (৪৩ বিএমএ)'   , 11 UNION ALL
  SELECT '25 DSSC- RV&FC (43 BMA L/C)',                      N'২৫ ডিএসএসসি-আরভিএন্ডএফসি (৪৩ বিএমএ)'   , 12 UNION ALL
  SELECT '3 DSSC (Spl Purpose)- AEC (Sr to 44 LC)',          N'৩ ডিএসএসসি স্পেশাল-এইসি (৪৪ বিএমএ)'    , 13 UNION ALL
  SELECT '44 BMA L/C',                                       N'৪৪ বিএমএ লং কোর্স'                     , 14 UNION ALL
  SELECT '30 DSSC-GL (44 BMA L/C)',                          N'৩০ ডিএসএসসি-জিএল (৪৪ বিএমএ)'           , 15 UNION ALL
  SELECT '18 BMA Spl-AEC (44 BMA L/C)',                      N'১৮ বিএমএ স্পেশাল-এইসি (৪৪ বিএমএ)'      , 16 UNION ALL
  SELECT '25 DSSC-RV&FC (44 BMA L/C)',                       N'২৫ ডিএসএসসি-আরভিএন্ডএফসি (৪৪ বিএমএ)'   , 17 UNION ALL
  SELECT '1 DSSC-Spl Purpose (Sr to 45 LC)',                 N'১ ডিএসএসসি স্পেশাল (৪৫ বিএমএ)'         , 18 UNION ALL
  SELECT '45 BMA L/C',                                       N'৪৫ বিএমএ লং কোর্স'                     , 19 UNION ALL
  SELECT '19 BMA Spl-AEC (45 BMA L/C)',                      N'১৯ বিএমএ স্পেশাল-এইসি (৪৫ বিএমএ)'      , 20 UNION ALL
  SELECT '26 DSSC-RV&FC (45 BMA L/C)',                       N'২৬ ডিএসএসসি-আরভিএন্ডএফসি (৪৫ বিএমএ)'   , 21 UNION ALL
  SELECT '11 DSSC-AEC-JAG (45 BMA L/C)',                     N'১১ ডিএসএসসি-এইসি-জেএজি (৪৫ বিএমএ)'     , 22 UNION ALL
  SELECT '2 DSSC Spl (Sr to 46 LC)',                         N'২ ডিএসএসসি স্পেশাল (৪৫ বিএমএ)'         , 23 UNION ALL
  SELECT '46 BMA L/C',                                       N'৪৬ বিএমএ লং কোর্স'                     , 24 UNION ALL
  SELECT '20 BMA Spl-AEC (46 BMA L/C)',                      N'২০ বিএমএ স্পেশাল-এইসি (৪৬ বিএমএ)'      , 25 UNION ALL
  SELECT '27 DSSC-RV&FC (46 BMA L/C)',                       N'২৭ ডিএসএসসি-আরভিএন্ডএফসি (৪৬ বিএমএ)'   , 26 UNION ALL
  SELECT '47 BMA L/C',                                       N'৪৭ বিএমএ লং কোর্স'                     , 27 UNION ALL
  SELECT '21 BMA Spl-AEC (47 BMA L/C)',                      N'২১ বিএমএ স্পেশাল-এইসি (৪৭ বিএমএ)'      , 28 UNION ALL
  SELECT '3 DSSC (Spl Purpose) (Sr to 48 LC)',               N'৩ ডিএসএসসি স্পেশাল (৪৭ বিএমএ)'         , 29 UNION ALL
  SELECT '48 BMA L/C',                                       N'৪৮ বিএমএ লং কোর্স'                     , 30 UNION ALL
  SELECT '22 BMA Spl-AEC (48 BMA L/C)',                      N'২২ বিএমএ স্পেশাল-এইসি (৪৮ বিএমএ)'      , 31 UNION ALL
  SELECT '29 DSSC-RV&FC (48 BMA L/C)',                       N'২৯ ডিএসএসসি-আরভিএন্ডএফসি (৪৮ বিএমএ)'   , 32 UNION ALL
  SELECT '4 DSSC Spl Purpose (Sr to 49 LC)',                 N'৪ ডিএসএসসি স্পেশাল (৪৯বিএমএ)'          , 33 UNION ALL
  SELECT '5 DSSC (Spl Pupose) (Sr to 49 LC)',                N'৫ ডিএসএসসি স্পেশাল (৪৯বিএমএ)'          , 34 UNION ALL
  SELECT '49 BMA L/C',                                       N'৪৯ বিএমএ লং কোর্স'                     , 35 UNION ALL
  SELECT '23 BMA Spl-AEC (49 BMA L/C)',                      N'২৩ বিএমএ স্পেশাল-এইসি (৪৯ বিএমএ)'      , 36 UNION ALL
  SELECT '30 DSSC-RV&FC (49 BMA L/C)',                       N'৩০ ডিএসএসসি-আরভিএন্ডএফসি (৪৯ বিএমএ)'   , 37 UNION ALL
  SELECT '12 DSSC-AEC-JAG (49 BMA L/C)',                     N'১২ ডিএসএসসি-এইসি-জেএজি (৪৯ বিএমএ)'     , 38 UNION ALL
  SELECT '50 BMA L/C',                                       N'৫০ বিএমএ লং কোর্স'                     , 39 UNION ALL
  SELECT '26 BMA Spl-Engrs/Sigs/EME (50 BMA L/C)',           N'২৬ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫০ বিএমএ)' , 40 UNION ALL
  SELECT '31 DSSC-RV&FC (50 BMA L/C)',                       N'৩১ ডিএসএসসি-আরভিএন্ডএফসি (৫০ বিএমএ)'   , 41 UNION ALL
  SELECT '24 BMA Spl-AEC (50 BMA L/C)',                      N'২৪ বিএমএ স্পেশাল-এইসি (৫০ বিএমএ)'      , 42 UNION ALL
  SELECT '51 BMA L/C',                                       N'৫১ বিএমএ লং কোর্স'                     , 43 UNION ALL
  SELECT '27 BMA Spl-Engr/Sigs/EME (51 BMA L/C)',            N'২৭ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫১ বিএমএ)' , 44 UNION ALL
  SELECT '25 BMA Spl-AEC (51 BMA L/C)',                      N'২৫ বিএমএ স্পেশাল-এইসি (৫১ বিএমএ)'      , 45 UNION ALL
  SELECT '32 DSSC-RV&FC (51 BMA L/C)',                       N'৩২ ডিএসএসসি-আরভিএন্ডএফসি (৫১ বিএমএ)'   , 46 UNION ALL
  SELECT '13 DSSC-AEC-JAG (51 BMA L/C)',                     N'১৩ ডিএসএসসি-এইসি-জেএজি (৫১ বিএমএ)'     , 47 UNION ALL
  SELECT '52 BMA L/C',                                       N'৫২ বিএমএ লং কোর্স'                     , 48 UNION ALL
  SELECT '28 BMA Spl-Engrs/Sigs/EME (52 BMA L/C)',           N'২৮ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫২ বিএমএ)' , 49 UNION ALL
  SELECT '26 BMA Spl-AEC (52 BMA L/C)',                      N'২৬ বিএমএ স্পেশাল-এইসি (৫২ বিএমএ)'      , 50 UNION ALL
  SELECT '14 DSSC-AEC-JAG (52 BMA L/C)',                     N'১৪ ডিএসএসসি-এইসি-জেএজি (৫২ বিএমএ)'     , 51 UNION ALL
  SELECT '53 BMA L/C',                                       N'৫৩ বিএমএ লং কোর্স'                     , 52 UNION ALL
  SELECT '27 BMA Spl-AEC (53 BMA L/C)',                      N'২৭ বিএমএ স্পেশাল-এইসি (৫৩ বিএমএ)'      , 53 UNION ALL
  SELECT '29 BMA Spl-Engrs/Sigs/EME (53 BMA L/C)',           N'২৯ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫৩ বিএমএ)' , 54 UNION ALL
  SELECT '34 DSSC-RV&FC (53 BMA L/C)',                       N'৩৪ ডিএসএসসি-আরভিএন্ডএফসি (৫৩ বিএমএ)'   , 55 UNION ALL
  SELECT '15 DSSC-JAG (53 BMA L/C)',                         N'১৫ ডিএসএসসি-জেএজি (৫৩ বিএমএ)'          , 56 UNION ALL
  SELECT '16 DSSC-AEC-JAG (53 BMA L/C)',                     N'১৬ ডিএসএসসি-এইসি-জেএজি (৫৩ বিএমএ)'     , 57 UNION ALL
  SELECT '54 BMA L/C',                                       N'৫৪ বিএমএ লং কোর্স'                     , 58 UNION ALL
  SELECT '28 BMA Spl-AEC (54 BMA L/C)',                      N'২৮ বিএমএ স্পেশাল-এইসি (৫৪ বিএমএ)'      , 59 UNION ALL
  SELECT '16 DSSC- AEC-JAG (54 BMA L/C)',                    N'১৭ ডিএসএসসি-এইসি-জেএজি (৫৪ বিএমএ)'     , 60 UNION ALL
  SELECT '17 DSSC- AEC-JAG (54 BMA L/C)',                    N'১৭ ডিএসএসসি-এইসি-জেএজি (৫৪ বিএমএ)'     , 61 UNION ALL
  SELECT '30 BMA Spl-Engrs/Sigs/EME (54 BMA L/C)',           N'৩০ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫৪ বিএমএ)' , 62 UNION ALL
  SELECT '55 BMA L/C',                                       N'৫৫ বিএমএ লং কোর্স'                     , 63 UNION ALL
  SELECT '29 BMA Spl-AEC (55 BMA L/C)',                      N'২৯ বিএমএ স্পেশাল-এইসি (৫৫ বিএমএ)'      , 64 UNION ALL
  SELECT '35 DSSC-RV&FC (55 BMA L/C)',                       N'৩৫ ডিএসএসসি-আরভিএন্ডএফসি (৫৫ বিএমএ)'   , 65 UNION ALL
  SELECT '31 BMA Spl-Engrs/Sigs/EME (55 BMA L/C)',           N'৩১ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫৫ বিএমএ)' , 66 UNION ALL
  SELECT '56 BMA L/C',                                       N'৫৬ বিএমএ লং কোর্স'                     , 67 UNION ALL
  SELECT '32 DSSC-GL (56 BMA L/C)',                          N'৩২ ডিএসএসসি-জিএল (৫৬ বিএমএ)'           , 68 UNION ALL
  SELECT '36 DSSC-RV&FC (56 BMA L/C)',                       N'৩৬ ডিএসএসসি-আরভিএন্ডএফসি (৫৬ বিএমএ)'   , 69 UNION ALL
  SELECT '30 BMA Spl-AEC (56 BMA L/C)',                      N'৩০ বিএমএ স্পেশাল-এইসি (৫৬ বিএমএ)'      , 70 UNION ALL
  SELECT '32 BMA Spl-Engrs/Sigs/EME (56 BMA L/C)',           N'৩২ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫৬ বিএমএ)' , 71 UNION ALL
  SELECT '57 BMA L/C',                                       N'৫৭ বিএমএ লং কোর্স'                     , 72 UNION ALL
  SELECT '33 DSSC-GL (57 BMA L/C)',                          N'৩৩ ডিএসএসসি-জিএল (৫৭ বিএমএ)'           , 73 UNION ALL
  SELECT '33 BMA Spl-Engrs/Sigs/EME (57 BMA L/C)',           N'৩৩ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৫৭ বিএমএ)' , 74 UNION ALL
  SELECT '37 DSSC-RV&FC (57 BMA L/C)',                       N'৩৭ ডিএসএসসি-আরভিএন্ডএফসি (৫৭ বিএমএ)'   , 75 UNION ALL
  SELECT '31 BMA Spl-AEC (57 BMA L/C)',                      N'৩১ বিএমএ স্পেশাল-এইসি (৫৭ বিএমএ)'      , 76 UNION ALL
  SELECT '58 BMA L/C',                                       N'৫৮ বিএমএ লং কোর্স'                     , 77 UNION ALL
  SELECT '34 DSSC-GL (58 BMA L/C)',                          N'৩৪ ডিএসএসসি-জিএল (৫৮ বিএমএ)'           , 78 UNION ALL
  SELECT '20 DSSC-JAG (58 BMA L/C)',                         N'২০ ডিএসএসসি-এইসি-জেএজি (৫৮ বিএমএ)'     , 79 UNION ALL
  SELECT '32 BMA Spl-AEC (58 BMA L/C)',                      N'৩২ বিএমএ স্পেশাল-এইসি (৫৮ বিএমএ)'      , 80 UNION ALL
  SELECT '59 BMA L/C',                                       N'৫৯ বিএমএ লং কোর্স'                     , 81 UNION ALL
  SELECT '35 BMA Spl-Sigs (59 BMA L/C)',                     N'৩৫ বিএমএ স্পেশাল-সিগঃ (৫৯ বিএমএ)'      , 82 UNION ALL
  SELECT '21 DSSC-AEC-JAG (59 BMA L/C)',                     N'২১ ডিএসএসসি-এইসি-জেএজি (৫৯ বিএমএ)'     , 83 UNION ALL
  SELECT '33 BMA Spl-AEC (59 BMA L/C)',                      N'৩৩ বিএমএ স্পেশাল-এইসি (৫৯ বিএমএ)'      , 84 UNION ALL
  SELECT '60 BMA L/C',                                       N'৬০ বিএমএ লং কোর্স'                     , 85 UNION ALL
  SELECT '35 DSSC-GL (60 BMA L/C)',                          N'৩৫ ডিএসএসসি-জিএল (৬০ বিএমএ)'           , 86 UNION ALL
  SELECT '22 DSSC-AEC-JAG (60 BMA L/C)',                     N'২২ ডিএসএসসি-এইসি-জেএজি (৬০ বিএমএ)'     , 87 UNION ALL
  SELECT '36 BMA Spl-Engrs/Sigs/EME (60 BMA L/C)',           N'৩৬ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬০ বিএমএ)' , 88 UNION ALL
  SELECT '61 BMA L/C',                                       N'৬১ বিএমএ লং কোর্স'                     , 89 UNION ALL
  SELECT '36 DSSC-GL (61 BMA L/C)',                          N'৩৬ ডিএসএসসি-জিএল (৬১ বিএমএ)'           , 90 UNION ALL
  SELECT '37 BMA Spl-Engrs/Sigs/EME (61 BMA L/C)',           N'৩৭ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬১ বিএমএ)' , 91 UNION ALL
  SELECT '62 BMA L/C',                                       N'৬২ বিএমএ লং কোর্স'                     , 92 UNION ALL
  SELECT '37 DSSC-GL (62 BMA L/C)',                          N'৩৭ ডিএসএসসি-জিএল (৬২ বিএমএ)'           , 93 UNION ALL
  SELECT '38 BMA Spl-Engrs/Sigs/EME (62 BMA L/C)',           N'৩৮ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬২ বিএমএ)' , 94 UNION ALL
  SELECT '36 BMA Spl-AEC (62 BMA L/C)',                      N'৩৬ বিএমএ স্পেশাল-এইসি (৬২ বিএমএ)'      , 95 UNION ALL
  SELECT '63 BMA L/C',                                       N'৬৩ বিএমএ লং কোর্স'                     , 96 UNION ALL
  SELECT '38 DSSC-GL (63 BMA L/C)',                          N'৩৮ ডিএসএসসি-জিএল (৬৩ বিএমএ)'           , 97 UNION ALL
  SELECT '38 DSSC-RV&FC (63 BMA L/C)',                       N'৩৮ ডিএসএসসি-আরভিএন্ডএফসি (৬৩ বিএমএ)'   , 98 UNION ALL
  SELECT '39 BMA SPL-Engrs/Sigs/EME (63 BMA L/C)',           N'৩৯ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬৩ বিএমএ)' , 99 UNION ALL
  SELECT '37 BMA Spl-AEC (63 BMA L/C)',                      N'৩৭ বিএমএ স্পেশাল-এইসি (৬৩ বিএমএ)'      , 100 UNION ALL
  SELECT '57 DSSC-ADC (63 BMA L/C)',                         N'৫৭ ডিএসএসসি-এডিসি (৬৩ বিএমএ)'          , 101 UNION ALL
  SELECT '64 BMA L/C',                                       N'৬৪ বিএমএ লং কোর্স'                     , 102 UNION ALL
  SELECT '39 DSSC-GL (64 BMA L/C)',                          N'৩৯ ডিএসএসসি-জিএল (৬৪ বিএমএ)'           , 103 UNION ALL
  SELECT '38 BMA Spl-AEC (64 BMA L/C)',                      N'৩৮ বিএমএ স্পেশাল-এইসি (৬৪ বিএমএ)'      , 104 UNION ALL
  SELECT '40 BMA Spl (64 BMA L/C)',                          N'৪০ বিএমএ স্পেশাল-(৬৪ বিএমএ)'           , 105 UNION ALL
  SELECT '65 BMA L/C',                                       N'৬৫ বিএমএ লং কোর্স'                     , 106 UNION ALL
  SELECT '40 DSSC-GL (65 BMA L/C)',                          N'৪০ ডিএসএসসি-জিএল (৬৫ বিএমএ)'           , 107 UNION ALL
  SELECT '39 BMA SPL-AEC (65 BMA L/C)',                      N'৩৯ বিএমএ স্পেশাল-এইসি (৬৫ বিএমএ)'      , 108 UNION ALL
  SELECT '27 DSSC-JAG (65 BMA L/C)',                         N'২৭ ডিএসএসসি-জেএজি (৬৫ বিএমএ)'          , 109 UNION ALL
  SELECT '41 BMA Spl Course (65 BMA L/C)',                   N'৪১ বিএমএ স্পেশাল (৬৫ বিএমএ)'           , 110 UNION ALL
  SELECT '1 SSC Spl Course (Sr to 66 LC)',                   N'১ এসএসসি স্পেশাল (৬৬ বিএমএ)'           , 111 UNION ALL
  SELECT '66 BMA L/C',                                       N'৬৬ বিএমএ লং কোর্স'                     , 112 UNION ALL
  SELECT '41 DSSC-GL (66 BMA L/C)',                          N'৪১ ডিএসএসসি-জিএল (৬৬ বিএমএ)'           , 113 UNION ALL
  SELECT '28 DSSC-JAG (66 BMA L/C)',                         N'২৮ ডিএসএসসি-জেএজি (৬৬ বিএমএ)'          , 114 UNION ALL
  SELECT '42 BMA Spl-Engrs/Sigs/EME (66 BMA L/C)',           N'৪২ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬৬ বিএমএ)' , 115 UNION ALL
  SELECT '40 BMA Spl-AEC (66 BMA L/C)',                      N'৪০ বিএমএ স্পেশাল-এইসি (৬৬ বিএমএ)'      , 116 UNION ALL
  SELECT '2 SSC Spl Course (Sr to 67 LC)',                   N'২ এসএসসি স্পেশাল (৬৭ বিএমএ)'           , 117 UNION ALL
  SELECT '67 BMA L/C',                                       N'৬৭ বিএমএ লং কোর্স'                     , 118 UNION ALL
  SELECT '43 BMA Spl-Engrs/Sigs/EME (67 BMA L/C)',           N'৪৩ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬৭ বিএমএ)' , 119 UNION ALL
  SELECT '29 DSSC-JAG (67 BMA L/C)',                         N'২৯ ডিএসএসসি-জেএজি (৬৭ বিএমএ)'          , 120 UNION ALL
  SELECT '41 BMA Spl-AEC (67 BMA L/C)',                      N'৪১ বিএমএ স্পেশাল-এইসি (৬৭ বিএমএ)'      , 121 UNION ALL
  SELECT '3 SSC Spl Course (67 BMA L/C)',                    N'৩ এসএসসি স্পেশাল (৬৭ বিএমএ)'           , 122 UNION ALL
  SELECT '68 BMA L/C',                                       N'৬৮ বিএমএ লং কোর্স'                     , 123 UNION ALL
  SELECT '43 DSSC-GL (68 BMA L/C)',                          N'৪৩ ডিএসএসসি-জিএল (৬৮ বিএমএ)'           , 124 UNION ALL
  SELECT '30 DSSC-JAG & 39-RVFC (68 BMA L/C)',               N'৩০ ডিএসএসসি- জেএজি/৩৯ আরভিএন্ডএফসি (৬৮ বিএমএ)' , 125 UNION ALL
  SELECT '40 DSSC-RV&FC (68 BMA L/C)',                       N'৪০ ডিএসএসসি- আরভিএন্ডএফসি (৬৮ বিএমএ)'  , 126 UNION ALL
  SELECT '42 BMA Spl-AEC (68 BMA L/C)',                      N'৪২ বিএমএ স্পেশাল-এইসি (৬৮ বিএমএ)'      , 127 UNION ALL
  SELECT '44 BMA Spl-Engrs/Sigs/EME (68 BMA L/C)',           N'৪৪ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬৮ বিএমএ)' , 128 UNION ALL
  SELECT '4 SSC Spl Course (Sr to 69 LC)',                   N'৪ এসএসসি স্পেশাল (৬৯ বিএমএ)'           , 129 UNION ALL
  SELECT '69 BMA L/C',                                       N'৬৯ বিএমএ লং কোর্স'                     , 130 UNION ALL
  SELECT '45 BMA Spl-Engrs/Sigs/EME (69 BMA L/C)',           N'৪৫ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৬৯ বিএমএ)' , 131 UNION ALL
  SELECT '44 DSSC-GL (69 BMA L/C)',                          N'৪৪ ডিএসএসসি-জিএল (৬৯ বিএমএ)'           , 132 UNION ALL
  SELECT '40 DSSC-RV&FC (69 BMA L/C)',                       N'৪০ ডিএসএসসি-আরভিএন্ডএফসি (৬৯ বিএমএ)'   , 133 UNION ALL
  SELECT '70 BMA L/C',                                       N'৭০ তম বিএমএ লং কোর্স'                  , 134 UNION ALL
  SELECT '46 BMA Spl-Engrs/Sigs/EME (70 BMA L/C)',           N'৪৬ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭০ বিএমএ)' , 135 UNION ALL
  SELECT '41 DSSC-RV&FC (70 BMA L/C)',                       N'৪১ ডিএসএসসি-আরভিএন্ডএফসি (৭০ বিএমএ)'   , 136 UNION ALL
  SELECT '31 DSSC –AEC-JAG (70 BMA L/C)',                    N'৩১ ডিএসএসসি-এইসি-জেএজি (৭০ বিএমএ)'     , 137 UNION ALL
  SELECT '71 BMA L/C',                                       N'৭১ বিএমএ লং কোর্স'                     , 138 UNION ALL
  SELECT '47 BMA Spl-Engrs/Sigs/EME (71 BMA L/C)',           N'৪৭ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭১ বিএমএ)' , 139 UNION ALL
  SELECT '42 DSSC-RV&FC (71 BMA L/C)',                       N'৪২ ডিএসএসসি-আরভিএন্ডএফসি (৭১ বিএমএ)'   , 140 UNION ALL
  SELECT '46 DSSC-GL (71 BMA L/C)',                          N'৪৬ ডিএসএসসি-জিএল (৭১ বিএমএ)'           , 141 UNION ALL
  SELECT '72 BMA L/C',                                       N'৭২ বিএমএ লং কোর্স'                     , 142 UNION ALL
  SELECT '48 BMA Spl-Engrs/Sigs/EME (72 BMA L/C)',           N'৪৮ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭২ বিএমএ)' , 143 UNION ALL
  SELECT '47 DSSC-GL (72 BMA L/C)',                          N'৪৭ ডিএসএসসি-জিএল (৭২ বিএমএ)'           , 144 UNION ALL
  SELECT '67 DSSC-AEC (72 BMA Spl)',                         N'৬৭ ডিএসএসসি-এইসি (৭২ বিএমএ)'           , 145 UNION ALL
  SELECT '68 DSSC-AEC (72 BMA Spl)',                         N'৬৮ ডিএসএসসি-এইসি (৭২ বিএমএ)'           , 146 UNION ALL
  SELECT '73 BMA L/C',                                       N'৭৩ বিএমএ লং কোর্স'                     , 147 UNION ALL
  SELECT '48 DSSC-GL (73 BMA L/C)',                          N'৪৮ ডিএসএসসি-জিএল (৭৩ বিএমএ)'           , 148 UNION ALL
  SELECT '49 BMA Spl-Engrs/Sigs/EME (73 BMA L/C)',           N'৪৯ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৩ বিএমএ)' , 149 UNION ALL
  SELECT '74 BMA L/C',                                       N'৭৪ বিএমএ লং কোর্স'                     , 150 UNION ALL
  SELECT '50 BMA Spl-Engrs/Sigs/EME (74 BMA L/C)',           N'৫০ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৪ বিএমএ)' , 151 UNION ALL
  SELECT '49 DSSC-GL (74 BMA L/C)',                          N'৪৯ ডিএসএসসি-জিএল (৭৪ বিএমএ)'           , 152 UNION ALL
  SELECT '50 DSSC-GL (74 BMA L/C)',                          N'৫০ ডিএসএসসি-জিএল (৭৪ বিএমএ)'           , 153 UNION ALL
  SELECT '51 BMA Spl-Engrs/Sigs/EME (74 BMA L/C)',           N'৫১ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৪ বিএমএ)' , 154 UNION ALL
  SELECT '75 BMA L/C',                                       N'৭৫ বিএমএ লং কোর্স'                     , 155 UNION ALL
  SELECT '44 DSSC-RV&FC (75 BMA L/C)',                       N'৪৪ ডিএসএসসি-আরভিএন্ডএফসি (৭৫ বিএমএ)'   , 156 UNION ALL
  SELECT '51 BMA Spl-AEC (75 BMA L/C)',                      N'৫১ বিএমএ স্পেশাল-এইসি (৭৫ বিএমএ)'      , 157 UNION ALL
  SELECT '53 BMA Spl-Engrs/Sigs/EME (75 BMA L/C)',           N'৫৩ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৫ বিএমএ)' , 158 UNION ALL
  SELECT '45 DSSC-RV&FC (75 BMA L/C)',                       N'৪৫ ডিএসএসসি-আরভিএন্ডএফসি (৭৫ বিএমএ)'   , 159 UNION ALL
  SELECT '32 DSSC-JAG (75 BMA L/C)',                         N'৩২ ডিএসএসসি-জেএজি (৭৫ বিএমএ)'          , 160 UNION ALL
  SELECT '52 BMA Spl-AEC (75 BMA L/C)',                      N'৫২ বিএমএ স্পেশাল-এইসি (৭৫ বিএমএ)'      , 161 UNION ALL
  SELECT '51 DSSC-GL (75 BMA L/C)',                          N'৫১ ডিএসএসসি-জিএল (৭৫ বিএমএ)'           , 162 UNION ALL
  SELECT '54 BMA Spl-Engrs/Sigs/EME (75 BMA L/C)',           N'৫৪ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৫ বিএমএ)' , 163 UNION ALL
  SELECT '76 BMA L/C',                                       N'৭৬ বিএমএ লং কোর্স'                     , 164 UNION ALL
  SELECT '46 DSSC-RV&FC (76 BMA L/C)',                       N'৪৬ ডিএসএসসি-আরভিএন্ডএফসি (৭৬ বিএমএ)'   , 165 UNION ALL
  SELECT '53 BMA Spl-AEC (76 BMA L/C)',                      N'৫৩ বিএমএ স্পেশাল-এইসি (৭৬ বিএমএ)'      , 166 UNION ALL
  SELECT '55 BMA Spl Course-Engrs/Sig/EME (76 BMA L/C)',     N'৫৫ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৬ বিএমএ)' , 167 UNION ALL
  SELECT '53 DSSC-GL (76 BMA L/C)',                          N'৫৩ ডিএসএসসি-জিএল (৭৬ বিএমএ)'           , 168 UNION ALL
  SELECT '56 BMA Spl Course-Engrs/Sig (76 BMA L/C)',         N'৫৬ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৬ বিএমএ)' , 169 UNION ALL
  SELECT '54 BMA Spl-AEC (76 BMA L/C)',                      N'৫৪ বিএমএ স্পেশাল-এইসি (৭৬ বিএমএ)'      , 170 UNION ALL
  SELECT '47 DSSC-RV&FC (76 BMA L/C)',                       N'৪৭ ডিএসএসসি-আরভিএন্ডএফসি (৭৬ বিএমএ)'   , 171 UNION ALL
  SELECT '33 DSSC-JAG (76 BMA L/C)',                         N'৩৩ ডিএসএসসি-জেএজি (৭৬ বিএমএ)'          , 172 UNION ALL
  SELECT '77 BMA L/C',                                       N'৭৭ বিএমএ লং কোর্স'                     , 173 UNION ALL
  SELECT '57 BMA Spl Engrs/Sigs/EME (77 BMA L/C)',           N'৫৭ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৭ বিএমএ)' , 174 UNION ALL
  SELECT '54 DSSC-GL (77 BMA L/C)',                          N'৫৪ ডিএসএসসি-জিএল (৭৭ বিএমএ)'           , 175 UNION ALL
  SELECT '55 BMA Spl-AEC (77 BMA L/C)',                      N'৫৫ বিএমএ স্পেশাল-এইসি (৭৭ বিএমএ)'      , 176 UNION ALL
  SELECT '78 BMA L/C',                                       N'৭৮ বিএমএ লং কোর্স'                     , 177 UNION ALL
  SELECT '49 DSSC-RV&FC (78 BMA L/C)',                       N'৪৯ ডিএসএসসি-আরভিএন্ডএফসি (৭৮ বিএমএ)'   , 178 UNION ALL
  SELECT '34 DSSC-JAG (78 BMA L/C)',                         N'৩৪ ডিএসএসসি-জেএজি (৭৮ বিএমএ)'          , 179 UNION ALL
  SELECT '56 BMA Spl-AEC (78 BMA L/C)',                      N'৫৬ বিএমএ স্পেশাল-এইসি (৭৮ বিএমএ)'      , 180 UNION ALL
  SELECT '55 DSSC-GL (78 BMA L/C)',                          N'৫৫ ডিএসএসসি-জিএল (৭৮ বিএমএ)'           , 181 UNION ALL
  SELECT '79 BMA L/C',                                       N'৭৯ বিএমএ লং কোর্স'                     , 182 UNION ALL
  SELECT '58 BMA Spl-Engrs/Sigs (79 BMA L/C)',               N'৫৮ বিএমএ স্পেশাল-ইঞ্জিঃ/সিগঃ/ইএমই (৭৯ বিএমএ)' , 183 UNION ALL
  SELECT '57 BMA Spl Course-AEC (79 BMA L/C)',               N'৫৭ বিএমএ স্পেশাল-এইসি (৭৯ বিএমএ)'      , 184 UNION ALL
  SELECT '50 DSSC-RV&FC (79 BMA L/C)',                       N'৫০ ডিএসএসসি-আরভিএন্ডএফসি (৭৯ বিএমএ)'   , 185 UNION ALL
  SELECT '35 DSSC-JAG (79 BMA L/C)',                         N'৩৫ ডিএসএসসি-জেএজি (৭৯ বিএমএ)'          , 186 UNION ALL
  SELECT '56 DSSC-GL (79 BMA L/C)',                          N'৫৬ ডিএসএসসি-জিএল (৭৯ বিএমএ)'           , 187 UNION ALL
  SELECT '80 BMA L/C',                                       N'৮০ বিএমএ লং কোর্স'                     , 188 UNION ALL
  SELECT '57 DSSC-GL (80 BMA L/C)',                          N'৫৭ ডিএসএসসি-জিএল (৮০ বিএমএ)'           , 189
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'Batch', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.OrgId = @OrgId AND c.CodeType = 'Batch' AND c.CodeValueEN = s.CodeValueEN
);

-- ---------------- Navy (147 batches) ----------------
SET @OrgId = (SELECT TOP 1 OrgId FROM dbo.MotherOrg WHERE OrgNameEN = 'Navy' AND ParentOrg IS NULL);
IF @OrgId IS NULL
  THROW 50000, 'MotherOrg root "Navy" not found. Run Seed_MotherOrg_Navy.sql first.', 1;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT '95A (35 BMA L/C)',           N'৯৫এ (৩৫ বিএমএ)'                        , 1 UNION ALL
  SELECT '96A (37 BMA L/C)',           N'৯৬এ (৩৭ বিএমএ)'                        , 2 UNION ALL
  SELECT '97A (39 BMA L/C)',           N'৯৭এ (৩৯ বিএমএ)'                        , 3 UNION ALL
  SELECT '98A (41 BMA L/C)',           N'৯৮এ (৪১ বিএমএ)'                        , 4 UNION ALL
  SELECT '99A (43 BMA L/C)',           N'৯৯এ (৪৩ বিএমএ)'                        , 5 UNION ALL
  SELECT '2000A (45 BMA L/C)',         N'২০০০এ (৪৫ বিএমএ)'                      , 6 UNION ALL
  SELECT '2001A (47 BMA L/C)',         N'২০০১এ (৪৭ বিএমএ)'                      , 7 UNION ALL
  SELECT '2002A (49 BMA L/C)',         N'২০০২এ (৪৯ বিএমএ)'                      , 8 UNION ALL
  SELECT '2003A (51 BMA L/C)',         N'২০০৩এ (৫১ বিএমএ)'                      , 9 UNION ALL
  SELECT '2004A (53 BMA L/C)',         N'২০০৪এ (৫৩ বিএমএ)'                      , 10 UNION ALL
  SELECT '2005A (55 BMA L/C)',         N'২০০৫এ (৫৫ বিএমএ)'                      , 11 UNION ALL
  SELECT '2006A (57 BMA L/C)',         N'২০০৬এ (৫৭ বিএমএ)'                      , 12 UNION ALL
  SELECT '2007A (59 BMA L/C)',         N'২০০৭এ (৫৯ বিএমএ)'                      , 13 UNION ALL
  SELECT '2008A (61 BMA L/C)',         N'২০০৮এ (৬১ বিএমএ)'                      , 14 UNION ALL
  SELECT '2009A (63 BMA L/C)',         N'২০০৯এ (৬৩ বিএমএ)'                      , 15 UNION ALL
  SELECT '2010A (65 BMA L/C)',         N'২০১০এ (৬৫ বিএমএ)'                      , 16 UNION ALL
  SELECT '2011A (67 BMA L/C)',         N'২০১১এ (৬৭ বিএমএ)'                      , 17 UNION ALL
  SELECT '2012A (69 BMA L/C)',         N'২০১২এ (৬৯ বিএমএ)'                      , 18 UNION ALL
  SELECT '2013A (71 BMA L/C)',         N'২০১৩এ (৭১ বিএমএ)'                      , 19 UNION ALL
  SELECT '2014A (73 BMA L/C)',         N'২০১৪এ (৭৩ বিএমএ)'                      , 20 UNION ALL
  SELECT '2015A (75 BMA L/C)',         N'২০১৫এ (৭৫ বিএমএ)'                      , 21 UNION ALL
  SELECT '2016A (76 BMA L/C)',         N'২০১৬এ (৭৬ বিএমএ)'                      , 22 UNION ALL
  SELECT '2017A (77 BMA L/C)',         N'২০১৭এ (৭৭ বিএমএ)'                      , 23 UNION ALL
  SELECT '2018A (79 BMA L/C)',         N'২০১৮এ (৭৯ বিএমএ)'                      , 24 UNION ALL
  SELECT '2019A (81 BMA L/C)',         N'২০১৯এ (৮১ বিএমএ)'                      , 25 UNION ALL
  SELECT '2020A (83 BMA L/C)',         N'২০২০এ (৮৩ বিএমএ)'                      , 26 UNION ALL
  SELECT '2021A (85 BMA L/C)',         N'২০২১এ (৮৫ বিএমএ)'                      , 27 UNION ALL
  SELECT '2022A (87 BMA L/C)',         N'২০২২এ (৮৭ বিএমএ)'                      , 28 UNION ALL
  SELECT '2023A (89 BMA L/C)',         N'২০২৩এ (৮৯ বিএমএ)'                      , 29 UNION ALL
  SELECT '2024A (91 BMA L/C)',         N'২০২৪এ (৯১ বিএমএ)'                      , 30 UNION ALL
  SELECT '2025A (93 BMA L/C)',         N'২০২৫এ (৯৩বিএমএ)'                       , 31 UNION ALL
  SELECT '2026A (95 BMA L/C)',         N'২০২৬এ (৯৫ বিএমএ)'                      , 32 UNION ALL
  SELECT '95B (36 BMA L/C)',           N'৯৫বি (৩৬ বিএমএ)'                       , 33 UNION ALL
  SELECT '96B (38 BMA L/C)',           N'৯৬বি (৩৮ বিএমএ)'                       , 34 UNION ALL
  SELECT '97B (40 BMA L/C)',           N'৯৭বি (৪০ বিএমএ)'                       , 35 UNION ALL
  SELECT '98B (42 BMA L/C)',           N'৯৮বি (৪২ বিএমএ)'                       , 36 UNION ALL
  SELECT '99B (44 BMA L/C)',           N'৯৯বি (৪৪ বিএমএ)'                       , 37 UNION ALL
  SELECT '2000B (46 BMA L/C)',         N'২০০০বি (৪৬ বিএমএ)'                     , 38 UNION ALL
  SELECT '2001B (48 BMA L/C)',         N'২০০১বি (৪৮ বিএমএ)'                     , 39 UNION ALL
  SELECT '2002B (50 BMA L/C)',         N'২০০২বি (৫০ বিএমএ)'                     , 40 UNION ALL
  SELECT '2003B (52 BMA L/C)',         N'২০০৩বি (৫২ বিএমএ)'                     , 41 UNION ALL
  SELECT '2004B (54 BMA L/C)',         N'২০০৪বি (৫৪ বিএমএ)'                     , 42 UNION ALL
  SELECT '2005B (56 BMA L/C)',         N'২০০৫বি (৫৬ বিএমএ)'                     , 43 UNION ALL
  SELECT '2006B (58 BMA L/C)',         N'২০০৬বি (৫৮ বিএমএ)'                     , 44 UNION ALL
  SELECT '2007B (60 BMA L/C)',         N'২০০৭বি (৬০ বিএমএ)'                     , 45 UNION ALL
  SELECT '2008B (62 BMA L/C)',         N'২০০৮বি (৬২ বিএমএ)'                     , 46 UNION ALL
  SELECT '2009B (64 BMA L/C)',         N'২০০৯বি (৬৪ বিএমএ)'                     , 47 UNION ALL
  SELECT '2010B (66 BMA L/C)',         N'২০১০বি (৬৬ বিএমএ)'                     , 48 UNION ALL
  SELECT '2011B (68 BMA L/C)',         N'২০১১বি (৬৮ বিএমএ)'                     , 49 UNION ALL
  SELECT '2012B (70 BMA L/C)',         N'২০১২বি (৭০ বিএমএ)'                     , 50 UNION ALL
  SELECT '2013B (72 BMA L/C)',         N'২০১৩বি (৭২ বিএমএ)'                     , 51 UNION ALL
  SELECT '2014B (74 BMA L/C)',         N'২০১৪বি (৭৪ বিএমএ)'                     , 52 UNION ALL
  SELECT '2015B (75 BMA L/C)',         N'২০১৫বি (৭৫ বিএমএ)'                     , 53 UNION ALL
  SELECT '2016B (76 BMA L/C)',         N'২০১৬বি (৭৬ বিএমএ)'                     , 54 UNION ALL
  SELECT '2017B (78 BMA L/C)',         N'২০১৭বি (৭৮ বিএমএ)'                     , 55 UNION ALL
  SELECT '2018B (80 BMA L/C)',         N'২০১৮বি (৮০ বিএমএ)'                     , 56 UNION ALL
  SELECT '2019B (82 BMA L/C)',         N'২০১৯বি (৮২ বিএমএ)'                     , 57 UNION ALL
  SELECT '2020B (84 BMA L/C)',         N'২০২০বি (৮৪ বিএমএ)'                     , 58 UNION ALL
  SELECT '2021B (86 BMA L/C)',         N'২০২১বি (৮৬ বিএমএ)'                     , 59 UNION ALL
  SELECT '2022B (88 BMA L/C)',         N'২০২২বি (৮৮ বিএমএ)'                     , 60 UNION ALL
  SELECT '2023B (90 BMA L/C)',         N'২০২৩বি (৯০ বিএমএ)'                     , 61 UNION ALL
  SELECT '2024B (92 BMA L/C)',         N'২০২৪বি (৯২ বিএমএ)'                     , 62 UNION ALL
  SELECT '2025B (94 BMA L/C)',         N'২০২৫বি (৯৪ বিএমএ)'                     , 63 UNION ALL
  SELECT '2026B (96 BMA L/C)',         N'২০২৬বি (৯৬ বিএমএ)'                     , 64 UNION ALL
  SELECT 'Edn-2000A (45 BMA L/C)',     N'ইডিএন-২০০০এ (৪৫ বিএমএ)'                , 65 UNION ALL
  SELECT 'Edn-2002A (49 BMA L/C)',     N'ইডিএন-২০০২এ (৪৯ বিএমএ)'                , 66 UNION ALL
  SELECT 'Edn-2005A (55 BMA L/C)',     N'ইডিএন-২০০৫এ (৫৫ বিএমএ)'                , 67 UNION ALL
  SELECT 'Edn-2003B (52 BMA L/C)',     N'ইডিএন-২০০৩বি (৫২ বিএমএ)'               , 68 UNION ALL
  SELECT 'Edn-2006B (58 BMA L/C)',     N'ইডিএন-২০০৬বি (৫৮ বিএমএ)'               , 69 UNION ALL
  SELECT 'Edn-2007A (59 BMA L/C)',     N'ইডিএন-২০০৭এ (৫৯ বিএমএ)'                , 70 UNION ALL
  SELECT 'Edn-2007B (60 BMA L/C)',     N'ইডিএন-২০০৭বি (৬০ বিএমএ)'               , 71 UNION ALL
  SELECT 'Edn-2008A (61 BMA L/C)',     N'ইডিএন-২০০৮এ (৬১ বিএমএ)'                , 72 UNION ALL
  SELECT 'Edn-2008B (62 BMA L/C)',     N'ইডিএন-২০০৮বি (৬২ বিএমএ)'               , 73 UNION ALL
  SELECT 'Edn-2009A (63 BMA L/C)',     N'ইডিএন-২০০৯এ (৬৩ বিএমএ)'                , 74 UNION ALL
  SELECT 'Edn-2009B (64 BMA L/C)',     N'ইডিএন-২০০৯বি (৬৪ বিএমএ)'               , 75 UNION ALL
  SELECT 'Edn-2010A (65 BMA L/C)',     N'ইডিএন-২০১০এ (৬৫ বিএমএ)'                , 76 UNION ALL
  SELECT 'Edn-2010B (66 BMA L/C)',     N'ইডিএন-২০১০বি (৬৬ বিএমএ)'               , 77 UNION ALL
  SELECT 'Edn-2011A (67 BMA L/C)',     N'ইডিএন-২০১১এ (৬৭ বিএমএ)'                , 78 UNION ALL
  SELECT 'Edn-2011B (68 BMA L/C)',     N'ইডিএন-২০১১বি (৬৮বিএমএ)'                , 79 UNION ALL
  SELECT 'Edn-2012A (69 BMA L/C)',     N'ইডিএন-২০১২এ (৬৯ বিএমএ)'                , 80 UNION ALL
  SELECT 'Edn-2012B (70 BMA L/C)',     N'ইডিএন-২০১২বি (৭০ বিএমএ)'               , 81 UNION ALL
  SELECT 'Edn-2013A (71 BMA L/C)',     N'ইডিএন-২০১৩এ (৭১ বিএমএ)'                , 82 UNION ALL
  SELECT 'Edn-2013B (72 BMA L/C)',     N'ইডিএন-২০১৩বি (৭২ বিএমএ)'               , 83 UNION ALL
  SELECT 'Edn-2014A (73 BMA L/C)',     N'ইডিএন-২০১৪এ (৭৩ বিএমএ)'                , 84 UNION ALL
  SELECT 'Edn-2014B (74 BMA L/C)',     N'ইডিএন-২০১৪বি (৭৪ বিএমএ)'               , 85 UNION ALL
  SELECT 'Edn-2015A (75 BMA L/C)',     N'ইডিএন-২০১৫এ (৭৫ বিএমএ)'                , 86 UNION ALL
  SELECT 'Edn-2015B (75 BMA L/C)',     N'ইডিএন-২০১৫বি (৭৫ বিএমএ)'               , 87 UNION ALL
  SELECT 'Edn-2016A (76 BMA L/C)',     N'ইডিএন-২০১৬এ (৭৬ বিএমএ)'                , 88 UNION ALL
  SELECT 'Edn-2016B (76 BMA L/C)',     N'ইডিএন-২০১৬বি (৭৬ বিএমএ)'               , 89 UNION ALL
  SELECT 'Edn-2017A (77 BMA L/C)',     N'ইডিএন-২০১৭এ (৭৭ বিএমএ)'                , 90 UNION ALL
  SELECT 'Edn-2017B (78 BMA L/C)',     N'ইডিএন-২০১৭বি (৭৮ বিএমএ)'               , 91 UNION ALL
  SELECT 'Edn-2018A (79 BMA L/C)',     N'ইডিএন-২০১৮এ (৭৯ বিএমএ)'                , 92 UNION ALL
  SELECT 'Edn-2018B (80 BMA L/C)',     N'ইডিএন-২০১৮বি (৮০ বিএমএ)'               , 93 UNION ALL
  SELECT 'Edn-2019A (81 BMA L/C)',     N'ইডিএন-২০১৯এ (৮১ বিএমএ)'                , 94 UNION ALL
  SELECT 'Edn-2019B (82 BMA L/C)',     N'ইডিএন-২০১৯বি (৮২ বিএমএ)'               , 95 UNION ALL
  SELECT 'Edn-2020A (83 BMA L/C)',     N'ইডিএন-২০২০এ (৮৩ বিএমএ)'                , 96 UNION ALL
  SELECT 'Edn-2020B (84 BMA L/C)',     N'ইডিএন-২০২০বি (৮৪ বিএমএ)'               , 97 UNION ALL
  SELECT 'Edn-2021A (85 BMA L/C)',     N'ইডিএন-২০২১এ (৮৫ বিএমএ)'                , 98 UNION ALL
  SELECT 'Edn-2021B (86 BMA L/C)',     N'ইডিএন-২০২১বি (৮৬ বিএমএ)'               , 99 UNION ALL
  SELECT 'Edn-2022A (87 BMA L/C)',     N'ইডিএন-২০২২এ (৮৭ বিএমএ)'                , 100 UNION ALL
  SELECT 'Edn-2022B (88 BMA L/C)',     N'ইডিএন-২০২২বি (৮৮ বিএমএ)'               , 101 UNION ALL
  SELECT 'Edn-2023A (89 BMA L/C)',     N'ইডিএন-২০২৩এ (৮৯ বিএমএ)'                , 102 UNION ALL
  SELECT 'Edn-2023B (90 BMA L/C)',     N'ইডিএন-২০২৩বি (৯০ বিএমএ)'               , 103 UNION ALL
  SELECT 'Edn-2024A (91 BMA L/C)',     N'ইডিএন-২০২৪এ (৯১ বিএমএ)'                , 104 UNION ALL
  SELECT 'Edn-2024B (92 BMA L/C)',     N'ইডিএন-২০২৪বি (৯২ বিএমএ)'               , 105 UNION ALL
  SELECT 'Dir-2004A (53 BMA L/C)',     N'ডিআইআর-২০০৪এ (৫৩ বিএমএ)'               , 106 UNION ALL
  SELECT 'Dir-2004B (54BMA L/C)',      N'ডিআইআর-২০০৪বি (৫৪ বিএমএ)'              , 107 UNION ALL
  SELECT 'Dir-2005A (55 BMA L/C)',     N'ডিআইআর-২০০৫এ (৫৫ বিএমএ)'               , 108 UNION ALL
  SELECT 'Dir-2005B (56 BMA L/C)',     N'ডিআইআর-২০০৫বি (৫৬ বিএমএ)'              , 109 UNION ALL
  SELECT 'Dir-2006A (57 BMA L/C)',     N'ডিআইআর-২০০৬এ (৫৭ বিএমএ)'               , 110 UNION ALL
  SELECT 'Dir-2006B (58 BMA L/C)',     N'ডিআইআর-২০০৬বি (৫৮ বিএমএ)'              , 111 UNION ALL
  SELECT 'Dir-2007A (59 BMA L/C)',     N'ডিআইআর-২০০৭এ (৫৯ বিএমএ)'               , 112 UNION ALL
  SELECT 'Dir-2007B (60 BMA L/C)',     N'ডিআইআর-২০০৭বি (৬০ বিএমএ)'              , 113 UNION ALL
  SELECT 'Dir-2008A (61 BMA L/C)',     N'ডিআইআর-২০০৮এ (৬১ বিএমএ)'               , 114 UNION ALL
  SELECT 'Dir-2008B (62 BMA L/C)',     N'ডিআইআর-২০০৮বি (৬২ বিএমএ)'              , 115 UNION ALL
  SELECT 'Dir-2009A (63 BMA L/C)',     N'ডিআইআর-২০০৯এ (৬৩ বিএমএ)'               , 116 UNION ALL
  SELECT 'Dir-2009B (64 BMA L/C)',     N'ডিআইআর-২০০৯বি (৬৪ বিএমএ)'              , 117 UNION ALL
  SELECT 'Dir-2010A (65 BMA L/C)',     N'ডিআইআর-২০১০এ (৬৫ বিএমএ)'               , 118 UNION ALL
  SELECT 'Dir-2010B (66 BMA L/C)',     N'ডিআইআর-২০১০বি (৬৬ বিএমএ)'              , 119 UNION ALL
  SELECT 'Dir-2011A (67 BMA L/C)',     N'ডিআইআর-২০১১এ (৬৭ বিএমএ)'               , 120 UNION ALL
  SELECT 'Dir-2011B (68 BMA L/C)',     N'ডিআইআর-২০১১বি (৬৮ বিএমএ)'              , 121 UNION ALL
  SELECT 'Dir-2012A (69 BMA L/C)',     N'ডিআইআর-২০১২এ (৬৯ বিএমএ)'               , 122 UNION ALL
  SELECT 'Dir-2012B (70 BMA L/C)',     N'ডিআইআর-২০১২বি (৭০ বিএমএ)'              , 123 UNION ALL
  SELECT 'Dir-2013A (71 BMA L/C)',     N'ডিআইআর-২০১৩এ (৭১ বিএমএ)'               , 124 UNION ALL
  SELECT 'Dir-2013B (72 BMA L/C)',     N'ডিআইআর-২০১৩বি (৭২ বিএমএ)'              , 125 UNION ALL
  SELECT 'Dir-2014A (73 BMA L/C)',     N'ডিআইআর-২০১৪এ (৭৩ বিএমএ)'               , 126 UNION ALL
  SELECT 'Dir-2014B (74 BMA L/C)',     N'ডিআইআর-২০১৪বি (৭৪ বিএমএ)'              , 127 UNION ALL
  SELECT 'Dir-2015A (75 BMA L/C)',     N'ডিআইআর-২০১৫এ (৭৫ বিএমএ)'               , 128 UNION ALL
  SELECT 'Dir-2015B (75 BMA L/C)',     N'ডিআইআর-২০১৫বি (৭৫ বিএমএ)'              , 129 UNION ALL
  SELECT 'Dir-2016A (76 BMA L/C)',     N'ডিআইআর-২০১৬এ (৭৬ বিএমএ)'               , 130 UNION ALL
  SELECT 'Dir-2016B (76 BMA L/C)',     N'ডিআইআর-২০১৬বি (৭৬ বিএমএ)'              , 131 UNION ALL
  SELECT 'Dir-2017A (77 BMA L/C)',     N'ডিআইআর-২০১৭এ (৭৭ বিএমএ)'               , 132 UNION ALL
  SELECT 'Dir-2017B (78 BMA L/C)',     N'ডিআইআর-২০১৭বি (৭৮ বিএমএ)'              , 133 UNION ALL
  SELECT 'Dir-2018A (79 BMA L/C)',     N'ডিআইআর-২০১৮এ (৭৯ বিএমএ)'               , 134 UNION ALL
  SELECT 'Dir-2018B (80 BMA L/C)',     N'ডিআইআর-২০১৮বি (৮০ বিএমএ)'              , 135 UNION ALL
  SELECT 'Dir-2019A (81 BMA L/C)',     N'ডিআইআর-২০১৯এ (৮১ বিএমএ)'               , 136 UNION ALL
  SELECT 'Dir-2019B (82 BMA L/C)',     N'ডিআইআর-২০১৯বি (৮২ বিএমএ)'              , 137 UNION ALL
  SELECT 'Dir-2020A (83 BMA L/C)',     N'ডিআইআর-২০২০এ (৮৩ বিএমএ)'               , 138 UNION ALL
  SELECT 'Dir-2020B (84 BMA L/C)',     N'ডিআইআর-২০২০বি (৮৪ বিএমএ)'              , 139 UNION ALL
  SELECT 'Dir-2021A (85 BMA L/C)',     N'ডিআইআর-২০২১এ (৮৫ বিএমএ)'               , 140 UNION ALL
  SELECT 'Dir-2021B (86 BMA L/C)',     N'ডিআইআর-২০২১বি (৮৬ বিএমএ)'              , 141 UNION ALL
  SELECT 'Dir-2022A (87 BMA L/C)',     N'ডিআইআর-২০২২এ (৮৭ বিএমএ)'               , 142 UNION ALL
  SELECT 'Dir-2022B (88 BMA L/C)',     N'ডিআইআর-২০২২বি (৮৮ বিএমএ)'              , 143 UNION ALL
  SELECT 'Dir-2023A (89 BMA L/C)',     N'ডিআইআর-২০২৩এ (৮৯ বিএমএ)'               , 144 UNION ALL
  SELECT 'Dir-2023B (90 BMA L/C)',     N'ডিআইআর-২০২৩বি (৯০ বিএমএ)'              , 145 UNION ALL
  SELECT 'Dir-2024A (91 BMA L/C)',     N'ডিআইআর-২০২৪এ (৯১ বিএমএ)'               , 146 UNION ALL
  SELECT 'Dir-2024B (92 BMA L/C)',     N'ডিআইআর-২০২৪বি (৯২ বিএমএ)'              , 147
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'Batch', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.OrgId = @OrgId AND c.CodeType = 'Batch' AND c.CodeValueEN = s.CodeValueEN
);

COMMIT TRAN;
DECLARE @Cnt int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'Batch');
PRINT 'Batch seed completed. Total Batch rows now: ' + CAST(@Cnt AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
