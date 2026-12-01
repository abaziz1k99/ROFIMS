-- 1. Fix "Pending List for Joining" (Id=107) → router should be /supernumerary-list
UPDATE dbo.Menu
SET RouterName    = N'/supernumerary-list',
    LastUpdatedBy = 'system',
    Lastupdate    = SYSDATETIMEOFFSET()
WHERE Id = 107;

-- 2. Fix "Draft Posting" (Id=108) → rename to "Draft Posting Order Notesheet"
--    Route: /notesheet-list/draft-new-posting (shows only NewPosting type draft notesheets)
UPDATE dbo.Menu
SET MenuNameEn    = N'Draft Posting Order Notesheet',
    MenuNameBangla = N'খসড়া পোস্টিং আদেশ নোটশীট',
    RouterName    = N'/notesheet-list/draft-new-posting',
    LastUpdatedBy = 'system',
    Lastupdate    = SYSDATETIMEOFFSET()
WHERE Id = 108;

-- Verify
SELECT Id, MenuNameEn, MenuNameBangla, RouterName, SortOrder, IsVisible, IsActive
FROM dbo.Menu
WHERE ParentMenuId = 11
ORDER BY SortOrder;
