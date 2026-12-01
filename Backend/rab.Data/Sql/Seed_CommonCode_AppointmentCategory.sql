-- ============================================================================
-- Seed Appointment Category values into dbo.CommonCode
--   CodeType = 'AppointmentCategory'  (CodeValueEN / CodeValueBN / SortOrder / Status)
--   SortOrder = Seniority (1 = most senior). Values repeat across peer appointments.
-- Source: Appointment.xlsx -> sheet 'Appoinment' (118 rows)
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId int = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT N'Director General',                         N'মহাপরিচালক',                                        1 UNION ALL
  SELECT N'Addl Director General (Ops)',              N'অতিঃ মহাপরিচালক (অপারেশন)',                         2 UNION ALL
  SELECT N'Addl Director General (Admin)',            N'অতিঃ মহাপরিচালক (প্রশাসন)',                         2 UNION ALL
  SELECT N'Director (R & D)',                         N'পরিচালক (আরএন্ডডি)',                                3 UNION ALL
  SELECT N'Director (Ops)',                           N'পরিচালক (অপস্)',                                    3 UNION ALL
  SELECT N'Director (Int)',                           N'পরিচালক (ইন্ট)',                                    3 UNION ALL
  SELECT N'Director (Admin & Finance)',               N'পরিচালক (প্রশাসন ও অর্থ)',                          3 UNION ALL
  SELECT N'Director (L & M)',                         N'পরিচালক (লিঃ এন্ড মিঃ)',                            3 UNION ALL
  SELECT N'Director (Comm & MIS)',                    N'পরিচালক (যোগাযোগ এন্ড এমআইএস)',                     3 UNION ALL
  SELECT N'Director (Inv & Forensic)',                N'পরিচালক (ইনভেষ্টিগেশন এন্ড ফরেনসিক)',               3 UNION ALL
  SELECT N'Director (Trg & Orientation)',             N'পরিচালক (ট্রেনিং এন্ড ওরিয়েন্টেশন)',                3 UNION ALL
  SELECT N'Commandant (Trg School)',                  N'কমান্ড্যান্ট (ট্রেনিং স্কুল)',                      3 UNION ALL
  SELECT N'Director (Air Wg)',                        N'পরিচালক (এয়ার উইং)',                                3 UNION ALL
  SELECT N'Director (CO)',                            N'পরিচালক (অধিনায়ক)',                                 3 UNION ALL
  SELECT N'Deputy Director (R & D Crime)',            N'উপপরিচালক (আর এন্ড ডি ক্রাইম)',                     4 UNION ALL
  SELECT N'Deputy Director (R & D Legal & Trg)',      N'উপপরিচালক (আর এন্ড ডি লিগ্যাল এন্ড ট্রেনিং)',       4 UNION ALL
  SELECT N'Deputy Director (R & D Internal)',         N'উপপরিচালক (আর এন্ড ডি ইন্টারন্যাল)',                4 UNION ALL
  SELECT N'Deputy Director (Arms, Ammo & Eqpt)',      N'উপপরিচালক (আর্মস, এ্যামো এন্ড ইকুইপমেন্ট)',         4 UNION ALL
  SELECT N'Deputy Director (Cen Ops)',                N'উপপরিচালক (সেন্ট্রাল অপস্)',                        4 UNION ALL
  SELECT N'Deputy Director (Planning & Monitoring)',  N'উপপরিচালক (প্লানিং এন্ড মনিটরিং)',                  4 UNION ALL
  SELECT N'Deputy Director (ATO)',                    N'উপপরিচালক (এটিও)',                                  4 UNION ALL
  SELECT N'Deputy Director (Int & Counter Int)',      N'উপপরিচালক (ইন্ট এন্ড কাউন্টার ইন্ট)',               4 UNION ALL
  SELECT N'Deputy Director (Interrogation)',          N'উপপরিচালক (ইন্টেরোগেশন)',                           4 UNION ALL
  SELECT N'Deputy Director (Information & Monitoring)',N'উপপরিচালক (ইনফরমেশন এন্ড মনিটরিং)',                 4 UNION ALL
  SELECT N'Deputy Director (Data & Record)',          N'উপপরিচালক (ডাটা এন্ড রেকর্ড)',                      4 UNION ALL
  SELECT N'Deputy Director (Admin)',                  N'উপপরিচালক (প্রশাসন)',                               4 UNION ALL
  SELECT N'Deputy Director (HQ)',                     N'উপপরিচালক (সদর দপ্তর)',                             4 UNION ALL
  SELECT N'Deputy Director (Finance)',                N'উপপরিচালক (অর্থ)',                                  4 UNION ALL
  SELECT N'Deputy Director (EME)',                    N'উপপরিচালক (ইএমই)',                                  4 UNION ALL
  SELECT N'Deputy Director (Law)',                    N'উপপরিচালক (আইন)',                                   4 UNION ALL
  SELECT N'Deputy Director (Media)',                  N'উপপরিচালক (মিডিয়া)',                                4 UNION ALL
  SELECT N'Deputy Director (Comm)',                   N'উপপরিচালক (যোগাযোগ)',                               4 UNION ALL
  SELECT N'Deputy Director (Investigation)',          N'উপপরিচালক (ইনভেষ্টিগেশন)',                          4 UNION ALL
  SELECT N'Deputy Director (Forensic)',               N'উপপরিচালক (ফরেনসিক)',                               4 UNION ALL
  SELECT N'Deputy Director (Trg & Orientation)',      N'উপপরিচালক (ট্রেনিং এন্ড ওরিয়েন্টেশন)',              4 UNION ALL
  SELECT N'Deputy Director (Dy Comdt)',               N'উপপরিচালক (ডেপুটি কমান্ড্যান্ট)',                   4 UNION ALL
  SELECT N'Deputy Director (Air)',                    N'উপপরিচালক (এয়ার ক্রূ)',                             4 UNION ALL
  SELECT N'Deputy Director (OIC Flight Line)',        N'উপপরিচালক (ওআইসি ফ্লাইট লাইন)',                     4 UNION ALL
  SELECT N'Deputy Director (2IC)',                    N'উপপরিচালক (উপ অধিনায়ক)',                            4 UNION ALL
  SELECT N'Deputy Director (Coy Comd)',               N'উপপরিচালক (কোম্পানী কমান্ডার)',                     4 UNION ALL
  SELECT N'Senior Asst Dir (DG Office)',              N'সিনিঃ সহঃ পরিচালক (মহাপরিচালকের অফিস)',             5 UNION ALL
  SELECT N'Senior Asst Dir (R & D Crime)',            N'সিনিঃ সহঃ পরিচালক (আরএন্ডডি ক্রাইম)',               5 UNION ALL
  SELECT N'Senior Asst Dir (R & D Legal & Trg)',      N'সিনিঃ সহঃপরিচালক (আরএন্ডডি লিগ্যাল এন্ড ট্রেনিং)',  5 UNION ALL
  SELECT N'Senior Asst Dir (R & D Internal)',         N'সিনিঃ সহঃপরিচালক (আরএন্ডডি ইন্টারন্যাল)',           5 UNION ALL
  SELECT N'Senior Asst Dir (Arms, Ammo & Eqpt)',      N'সিনিঃ সহঃপরিচালক (আর্মস, এ্যামো এন্ড ইকুপমেন্ট)',   5 UNION ALL
  SELECT N'Senior Asst Dir (Cen Ops)',                N'সিনিঃ সহঃ পরিচালক (সেন্ট্রাল অপস্)',                5 UNION ALL
  SELECT N'Senior Asst Dir (Planning & Monitoring)',  N'সিনিঃ সহঃ পরিচালক (প্লানিং এন্ড মনিটরিং)',          5 UNION ALL
  SELECT N'Senior Asst Dir (Dog Squard)',             N'সিনিঃ সহঃ পরিচালক (ডগ স্কোয়ার্ড)',                  5 UNION ALL
  SELECT N'Senior Asst Dir (ATO)',                    N'সিনিঃ সহঃ পরিচালক (এটিও)',                          5 UNION ALL
  SELECT N'Senior Asst Dir (Transport)',              N'সিনিঃ সহঃ পরিচালক (ট্রান্সপোর্ট)',                  5 UNION ALL
  SELECT N'Senior Asst Dir (Planning)',               N'সিনিঃ সহঃ পরিচালক (প্লানিং)',                       5 UNION ALL
  SELECT N'Senior Asst Dir (Monitoring)',             N'সিনিঃ সহঃ পরিচালক (মনিটরিং)',                       5 UNION ALL
  SELECT N'Senior Asst Dir (Int)',                    N'সিনিঃ সহঃ পরিচালক (ইন্ট)',                          5 UNION ALL
  SELECT N'Senior Asst Dir (Interrogation)',          N'সিনিঃ সহঃপরিচালক (ইন্টোরোগেশন)',                   5 UNION ALL
  SELECT N'Senior Asst Dir (Information & Monitoring)',N'সিনিঃ সহঃ পরিচালক (ইনফরমেশন এন্ড মনিটরিং)',         5 UNION ALL
  SELECT N'Senior Asst Dir (Data & Record)',          N'সিনিঃ সহঃ পরিচালক (ডাটা এন্ড রেকর্ড)',              5 UNION ALL
  SELECT N'Senior Asst Dir (Psychology)',             N'সিনিঃ সহঃ পরিচালক (সাইকোলোজি)',                     5 UNION ALL
  SELECT N'Senior Asst Dir (Cen Log)',                N'সিনিঃ সহঃ পরিচালক (সেন্ট্রাল লজিষ্টিক)',            5 UNION ALL
  SELECT N'Senior Asst Dir (Pers)',                   N'সিনিঃ সহঃ পরিচালক (পার্সোনেল)',                     5 UNION ALL
  SELECT N'Senior Asst Dir (General)',                N'সিনিঃ সহঃপরিচালক (জেনারেল)',                        5 UNION ALL
  SELECT N'Senior Asst Dir (MO)',                     N'সিনিঃ সহঃ পরিচালক (এমও)',                           5 UNION ALL
  SELECT N'Senior Asst Dir (Admin)',                  N'সিনিঃ সহঃ পরিচালক (এ্যাডমিন)',                      5 UNION ALL
  SELECT N'Senior Asst Dir (Proquerment)',            N'সিনিঃ সহঃ পরিচালক (প্রকিউরমেন্ট)',                  5 UNION ALL
  SELECT N'Senior Asst Dir (Development)',            N'সিনিঃ সহঃ পরিচালক (উন্নয়ন)',                        5 UNION ALL
  SELECT N'Senior Asst Dir (Legal)',                  N'সিনিঃ সহঃ পরিচালক (লিগ্যাল)',                       5 UNION ALL
  SELECT N'Senior Asst Dir (Media)',                  N'সিনিঃ সহঃ পরিচালক (মিডিয়া)',                        5 UNION ALL
  SELECT N'Senior Asst Dir (Switching Cen)',          N'সিনিঃ সহঃ পরিচালক (সুইচিং সেন্টার)',                5 UNION ALL
  SELECT N'Senior Asst Dir (Forensic)',               N'সিনিঃ সহঃ পরিচালক (ফরেনসিক)',                       5 UNION ALL
  SELECT N'Senior Asst Dir (DNA Spl)',                N'সিনিঃ সহঃ পরিচালক (ডিএনএ বিশেষজ্ঞ)',                5 UNION ALL
  SELECT N'Senior Asst Dir (Consaltent)',             N'সিনিঃ সহঃ পরিচালক (কনসালটেন্ট)',                    5 UNION ALL
  SELECT N'Senior Asst Dir (Scientific)',             N'সিনিঃ সহঃ পরিচালক (সাইন্টিফিক)',                    5 UNION ALL
  SELECT N'Senior Asst Dir (Chemical Spl)',           N'সিনিঃ সহঃ পরিচালক (রাসায়নিক বিশেষজ্ঞ)',             5 UNION ALL
  SELECT N'Senior Asst Dir (Chemical Tester)',        N'সিনিঃ সহঃ পরিচালক (রাসায়নিক পরীক্ষক)',              5 UNION ALL
  SELECT N'Senior Asst Dir (Finger & Footprint Spl)', N'সিনিঃ সহঃ পরিচালক (ফিংগার এন্ড ফুটপ্রিন্ট বিশেষজ্ঞ)',5 UNION ALL
  SELECT N'Senior Asst Dir (Micro Analysis Spl)',     N'সিনিঃ সহঃ পরিচালক (মাইক্রো এনালাইসিস বিশেষজ্ঞ)',    5 UNION ALL
  SELECT N'Senior Asst Dir (Handwriting Spl)',        N'সিনিঃ সহঃ পরিচালক (হ্যান্ড রাইটিং বিশেষজ্ঞ)',       5 UNION ALL
  SELECT N'Senior Asst Dir (Ballistic Spl)',          N'সিনিঃ সহঃ পরিচালক (ব্যালেস্টিক বিশেষজ্ঞ)',          5 UNION ALL
  SELECT N'Senior Asst Dir (Photography Spl)',        N'সিনিঃ সহঃ পরিচালক (ফটোগ্রাফি বিশেষজ্ঞ)',            5 UNION ALL
  SELECT N'Senior Asst Dir (Document Spl)',           N'সিনিঃ সহঃ পরিচালক (ডকুমেন্ট বিশেষজ্ঞ)',             5 UNION ALL
  SELECT N'Senior Asst Dir (Narcotics and Drugs Spl)',N'সিনিঃ সহঃ পরিচালক (নারকোটিক এন্ড ড্রাগ বিশেষজ্ঞ)',  5 UNION ALL
  SELECT N'Senior Asst Dir (Chemical Examiner)',      N'সিনিঃ সহঃ পরিচালক (রাসায়নিক পরীক্ষক)',              5 UNION ALL
  SELECT N'Senior Asst Dir (Training & Orientation)', N'সিনিঃ সহঃ পরিচালক (ট্রেনিং এন্ড ওরিয়েন্টেশন)',      5 UNION ALL
  SELECT N'Senior Asst Dir (Internal Training)',      N'সিনিঃ সহঃ পরিচালক (ইন্টারনাল ট্রেনিং)',             5 UNION ALL
  SELECT N'Senior Asst Dir (External Training)',      N'সিনিঃ সহঃ পরিচালক (এক্সটারনাল ট্রেনিং)',            5 UNION ALL
  SELECT N'Senior Asst Dir (Evaluation & Publication)',N'সিনিঃ সহঃ পরিচালক (ইভালুয়েশন এন্ড পাবলিকেশন)',      5 UNION ALL
  SELECT N'Senior Asst Dir (Training Coordinator)',   N'সিনিঃ সহঃ পরিচালক (ট্রেনিং কোঅর্ডিনেটর)',           5 UNION ALL
  SELECT N'Senior Asst Dir (OIC)',                    N'সিনিঃ সহঃ পরিচালক (ওআইসি)',                         5 UNION ALL
  SELECT N'Senior Asst Dir (Engr)',                   N'সিনিঃ সহঃ পরিচালক (ইঞ্জিনিয়ার্স)',                  5 UNION ALL
  SELECT N'Senior Asst Dir (Adjt)',                   N'সিনিঃ সহঃ পরিচালক (এ্যাডজুটেন্ট)',                  5 UNION ALL
  SELECT N'Senior Asst Dir (Ops & Plan)',             N'সিনিঃ সহঃ পরিচালক (অপস্ এন্ড প্লান)',               5 UNION ALL
  SELECT N'Senior Asst Dir (Int & Media)',            N'সিনিঃ সহঃ পরিচালক (ইন্ট এন্ড মিডিয়া)',              5 UNION ALL
  SELECT N'Senior Asst Dir (Trg Cell)',               N'সিনিঃ সহঃ পরিচালক (ট্রেনিং সেল)',                   5 UNION ALL
  SELECT N'Asst Dir (R&D Crime)',                     N'সহকারী পরিচালক (আরএন্ডডি ক্রাইম)',                  6 UNION ALL
  SELECT N'Asst Dir (R&D Legal & Training)',          N'সহকারী পরিচালক (আরএন্ডডি লিগ্যাল এন্ড ট্রেনিং)',    6 UNION ALL
  SELECT N'Asst Dir (R&D Internal)',                  N'সহকারী পরিচালক (আরএন্ডডি ইন্টারন্যাল)',             6 UNION ALL
  SELECT N'Asst Dir (Arms, Ammo and Eqpt)',           N'সহকারী পরিচালক (আর্মস, এ্যামো এন্ড ইকুপমেন্ট)',     6 UNION ALL
  SELECT N'Asst Dir (Central Ops)',                   N'সহকারী পরিচালক (সেন্ট্রাল অপস্)',                   6 UNION ALL
  SELECT N'Asst Dir (Transport)',                     N'সহকারী পরিচালক (ট্রান্সপোর্ট)',                     6 UNION ALL
  SELECT N'Asst Dir (Physiology)',                    N'সহকারী পরিচালক (সাইকোলোজি)',                        6 UNION ALL
  SELECT N'Asst Dir (Record)',                        N'সহকারী পরিচালক (রেকর্ড)',                           6 UNION ALL
  SELECT N'Asst Dir (Procurement)',                   N'সহকারী পরিচালক (প্রকিউরমেন্ট)',                     6 UNION ALL
  SELECT N'Asst Dir (Development)',                   N'সহকারী পরিচালক (উন্নয়ন)',                           6 UNION ALL
  SELECT N'Asst Dir (Electrical)',                    N'সহকারী পরিচালক (ইলেক্ট্রিক্যাল)',                   6 UNION ALL
  SELECT N'Asst Dir (EME)',                           N'সহকারী পরিচালক (ইএমই)',                             6 UNION ALL
  SELECT N'Asst Dir (Legal)',                         N'সহকারী পরিচালক (লিগ্যাল)',                          6 UNION ALL
  SELECT N'Asst Dir (Media)',                         N'সহকারী পরিচালক (মিডিয়া)',                           6 UNION ALL
  SELECT N'Asst Dir (Switching Center)',              N'সহকারী পরিচালক (সুইচিং সেন্টার)',                   6 UNION ALL
  SELECT N'Asst Dir (Inv)',                           N'সহকারী পরিচালক (ইনভেস্টিগেশন)',                     6 UNION ALL
  SELECT N'Asst Dir (Asst Chemical Examiner)',        N'সহকারী পরিচালক (সহকারী রাসায়নিক পরীক্ষক)',          6 UNION ALL
  SELECT N'Asst Dir (Sports & Leisure)',              N'সহকারী পরিচালক (স্পোর্টস এন্ড লিয়াজোন)',            6 UNION ALL
  SELECT N'Asst Dir (Law Trainer)',                   N'সহকারী পরিচালক (আইন প্রশিক্ষক)',                    6 UNION ALL
  SELECT N'Asst Dir (Trainer)',                       N'সহকারী পরিচালক (প্রশিক্ষক)',                        6 UNION ALL
  SELECT N'Asst Dir (RMO)',                           N'সহকারী পরিচালক (আরএমও)',                            6 UNION ALL
  SELECT N'Asst Dir (Adjt)',                          N'সহকারী পরিচালক (এ্যাডজুটেন্ট)',                     6 UNION ALL
  SELECT N'Asst Dir (Ops & Plan)',                    N'সহকারী পরিচালক (অপস্ এন্ড প্লান)',                  6 UNION ALL
  SELECT N'Asst Dir (Int & Media)',                   N'সহকারী পরিচালক (ইন্ট এন্ড মিডিয়া)',                 6 UNION ALL
  SELECT N'Asst Dir (Training Cell)',                 N'সহকারী পরিচালক (ট্রেনিং সেল)',                      6 UNION ALL
  SELECT N'Asst Dir (MO)',                            N'সহকারী পরিচালক (এমও)',                              6
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'AppointmentCategory', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.CodeType = 'AppointmentCategory' AND c.CodeValueEN = s.CodeValueEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'AppointmentCategory');
PRINT 'AppointmentCategory seed completed. Rows now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
