-- ============================================================================
-- Seed Occupation values into dbo.CommonCode
--   CodeType = 'Occupation'  (CodeValueEN / CodeValueBN / Status)
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- Adds 20 occupations (skips any already present, e.g. Business/Housewife/Student).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId int = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  SELECT N'Private Job',         N'বেসরকারি চাকরি',        5  UNION ALL
  SELECT N'Doctor',              N'ডাক্তার',               6  UNION ALL
  SELECT N'Engineer',            N'প্রকৌশলী',              7  UNION ALL
  SELECT N'Teacher',             N'শিক্ষক',                8  UNION ALL
  SELECT N'Farmer',              N'কৃষক',                  9  UNION ALL
  SELECT N'Lawyer',              N'আইনজীবী',               10 UNION ALL
  SELECT N'Nurse',               N'নার্স',                 11 UNION ALL
  SELECT N'Banker',              N'ব্যাংকার',              12 UNION ALL
  SELECT N'Accountant',          N'হিসাবরক্ষক',            13 UNION ALL
  SELECT N'Driver',              N'চালক',                  14 UNION ALL
  SELECT N'Police',              N'পুলিশ',                 15 UNION ALL
  SELECT N'Army',                N'সেনাবাহিনী',            16 UNION ALL
  SELECT N'Journalist',          N'সাংবাদিক',              17 UNION ALL
  SELECT N'Shopkeeper',          N'দোকানদার',              18 UNION ALL
  SELECT N'Day Labourer',        N'দিনমজুর',               19 UNION ALL
  SELECT N'Fisherman',           N'জেলে',                  20 UNION ALL
  SELECT N'Garments Worker',     N'গার্মেন্টস কর্মী',       21 UNION ALL
  SELECT N'Imam',                N'ইমাম',                  22 UNION ALL
  SELECT N'Retired',             N'অবসরপ্রাপ্ত',           23 UNION ALL
  SELECT N'Unemployed',          N'বেকার',                 24
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'Occupation', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.CodeType = 'Occupation' AND c.CodeValueEN = s.CodeValueEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'Occupation');
PRINT 'Occupation seed completed. Rows now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
