-- ============================================================
-- Restructure: Split "New Posting & Inter-Posting" (Id=11)
-- into two parent menus:
--   (1) "New Posting Order"    (Id=11, repurposed)
--   (2) "Inter-Posting Order"  (new, auto-generated Id)
--
-- Based on ACTUAL database state from menu_script.sql
-- Primary keys are auto-generated (IDENTITY) — no IDENTITY_INSERT
-- ============================================================

DECLARE @InterPostingParentId INT;

-- ──────────────────────────────────────────────────────────────
-- Step 1: Rename parent Id=11 → "New Posting Order"
-- ──────────────────────────────────────────────────────────────
UPDATE dbo.Menu
SET MenuNameEn     = N'New Posting Order',
    MenuNameBangla = N'নতুন পোস্টিং আদেশ',
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 11;

-- ──────────────────────────────────────────────────────────────
-- Step 2: Insert new parent "Inter-Posting Order" (auto Id)
-- ──────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE MenuNameEn = N'Inter-Posting Order' AND ParentMenuId IS NULL)
BEGIN
    INSERT INTO dbo.Menu
        (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES
        (N'Inter-Posting Order', N'আন্তঃপোস্টিং আদেশ', NULL, N'pi-fw pi-arrows-h', 'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL, 12, 1, 1, NULL, 'system', 'system');

    SET @InterPostingParentId = SCOPE_IDENTITY();
END
ELSE
BEGIN
    SELECT @InterPostingParentId = Id FROM dbo.Menu WHERE MenuNameEn = N'Inter-Posting Order' AND ParentMenuId IS NULL;
END

-- ──────────────────────────────────────────────────────────────
-- Step 3: Update existing children under "New Posting Order" (ParentMenuId=11)
-- ──────────────────────────────────────────────────────────────

-- Id=107: "Pending List for Joining" → rename to "Create Draft New Posting List"
-- Router already /supernumerary-list (correct)
UPDATE dbo.Menu
SET MenuNameEn     = N'Create Draft New Posting List',
    MenuNameBangla = N'খসড়া নতুন পোস্টিং তালিকা তৈরি',
    SortOrder      = 1,
    IsVisible      = 1,
    IsActive       = 1,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 107;

-- Id=109: "Draft Notesheet" → rename to "Add Draft New Posting"
-- Router already /posting/add-draft-new-posting (correct)
UPDATE dbo.Menu
SET MenuNameEn     = N'Add Draft New Posting',
    MenuNameBangla = N'খসড়া নতুন পোস্টিং যোগ করুন',
    SortOrder      = 2,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 109;

-- Id=110: "Notesheet Generate" → rename to "Generate New Posting Note-Sheet"
-- Router already /posting/notesheet-generate (correct)
UPDATE dbo.Menu
SET MenuNameEn     = N'Generate New Posting Note-Sheet',
    MenuNameBangla = N'নতুন পোস্টিং নোটশীট তৈরি',
    SortOrder      = 3,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 110;

-- Id=108: "Draft Posting Order Notesheet"
-- Router already /notesheet-list/draft-new-posting (correct)
UPDATE dbo.Menu
SET SortOrder      = 4,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 108;

-- Id=1126: "Posting Order Receive" — keep under New Posting Order, push to end
UPDATE dbo.Menu
SET SortOrder      = 9,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 1126;

-- ──────────────────────────────────────────────────────────────
-- Step 4: Insert NEW notesheet list menus under "New Posting Order" (ParentMenuId=11)
-- ──────────────────────────────────────────────────────────────

-- NOTE: "Pending for Approval" is handled by repurposing Id=108 (see Menu_DraftToApproval_NewPosting.sql)

-- Approved Note-Sheet (New Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/approved-new-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Approved Note-Sheet', N'অনুমোদিত নোটশীট', 11, N'pi-fw pi-check-circle', 'pi', NULL, 1, N'/notesheet-list/approved-new-posting', 0, NULL, 0, NULL, NULL, NULL, 6, 1, 1, NULL, 'system', 'system');

-- Declined Note-Sheet (New Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/declined-new-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Declined Note-Sheet', N'প্রত্যাখ্যাত নোটশীট', 11, N'pi-fw pi-times-circle', 'pi', NULL, 1, N'/notesheet-list/declined-new-posting', 0, NULL, 0, NULL, NULL, NULL, 7, 1, 1, NULL, 'system', 'system');

-- All Note-Sheet (New Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/all-new-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'All Note-Sheet', N'সকল নোটশীট', 11, N'pi-fw pi-list', 'pi', NULL, 1, N'/notesheet-list/all-new-posting', 0, NULL, 0, NULL, NULL, NULL, 8, 1, 1, NULL, 'system', 'system');

-- ──────────────────────────────────────────────────────────────
-- Step 5: Move existing Inter-Posting menus to new parent
-- ──────────────────────────────────────────────────────────────

-- Id=2126: "Add Draft Inter Posting" → move to Inter-Posting Order
UPDATE dbo.Menu
SET MenuNameEn     = N'Create Draft Inter-Posting List',
    MenuNameBangla = N'খসড়া আন্তঃপোস্টিং তালিকা তৈরি',
    ParentMenuId   = @InterPostingParentId,
    SortOrder      = 1,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 2126;

-- Id=111: "Inter Posting Order Note Sheet" → move to Inter-Posting Order
UPDATE dbo.Menu
SET MenuNameEn     = N'Generate Inter-Posting Note-Sheet',
    MenuNameBangla = N'আন্তঃপোস্টিং নোটশীট তৈরি',
    ParentMenuId   = @InterPostingParentId,
    SortOrder      = 2,
    LastUpdatedBy  = 'system',
    Lastupdate     = SYSDATETIMEOFFSET()
WHERE Id = 111;

-- ──────────────────────────────────────────────────────────────
-- Step 6: Insert NEW notesheet list menus under "Inter-Posting Order"
-- ──────────────────────────────────────────────────────────────

-- Draft Inter Posting Notesheet
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/draft-inter-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Draft Inter Posting Notesheet', N'খসড়া আন্তঃপোস্টিং নোটশীট', @InterPostingParentId, N'pi-fw pi-file-edit', 'pi', NULL, 1, N'/notesheet-list/draft-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system');

-- Pending for Approval (Inter Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/pending-inter-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Pending for Approval', N'অনুমোদনের অপেক্ষায়', @InterPostingParentId, N'pi-fw pi-clock', 'pi', NULL, 1, N'/notesheet-list/pending-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 4, 1, 1, NULL, 'system', 'system');

-- Approved Note-Sheet (Inter Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/approved-inter-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Approved Note-Sheet', N'অনুমোদিত নোটশীট', @InterPostingParentId, N'pi-fw pi-check-circle', 'pi', NULL, 1, N'/notesheet-list/approved-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 5, 1, 1, NULL, 'system', 'system');

-- Declined Note-Sheet (Inter Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/declined-inter-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'Declined Note-Sheet', N'প্রত্যাখ্যাত নোটশীট', @InterPostingParentId, N'pi-fw pi-times-circle', 'pi', NULL, 1, N'/notesheet-list/declined-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 6, 1, 1, NULL, 'system', 'system');

-- All Note-Sheet (Inter Posting)
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/notesheet-list/all-inter-posting')
    INSERT INTO dbo.Menu (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
    VALUES (N'All Note-Sheet', N'সকল নোটশীট', @InterPostingParentId, N'pi-fw pi-list', 'pi', NULL, 1, N'/notesheet-list/all-inter-posting', 0, NULL, 0, NULL, NULL, NULL, 7, 1, 1, NULL, 'system', 'system');

-- ──────────────────────────────────────────────────────────────
-- Verify
-- ──────────────────────────────────────────────────────────────
SELECT Id, MenuNameEn, ParentMenuId, RouterName, SortOrder, IsVisible, IsActive
FROM dbo.Menu
WHERE ParentMenuId IN (11, @InterPostingParentId) OR Id IN (11, @InterPostingParentId)
ORDER BY COALESCE(ParentMenuId, Id), SortOrder;
