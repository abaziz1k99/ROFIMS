-- ============================================================
-- 1. Rename Id=108 "Draft Posting Order Notesheet" → "Pending for Approval"
--    Route: /notesheet-list/draft-new-posting → /notesheet-list/pending-new-posting
-- 2. Remove the separate "Pending for Approval" menu if it was already inserted
-- ============================================================

-- Repurpose Id=108
UPDATE dbo.Menu
SET MenuNameEn     = N'Pending for Approval',
    MenuNameBangla = N'অনুমোদনের অপেক্ষায়',
    RouterName     = N'/notesheet-list/pending-new-posting',
    IconName       = N'pi-fw pi-clock',
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 108;

-- Delete duplicate if migration already inserted a separate "Pending for Approval" row
DELETE FROM dbo.Menu
WHERE RouterName = N'/notesheet-list/pending-new-posting'
  AND Id <> 108;
