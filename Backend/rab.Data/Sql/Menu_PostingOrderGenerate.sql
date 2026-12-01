-- ============================================================
-- Add Menu Item: Posting Order / Force Order
-- Parent: New Posting Order (Id = 11)
-- Route: /posting/posting-order-generate
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/posting/posting-order-generate')
    INSERT INTO dbo.Menu (
        MenuNameEn,
        MenuNameBangla,
        ParentMenuId,
        IconName,
        IconType,
        CssClass,
        MenuType,
        RouterName,
        ExactMatch,
        RouterOutlet,
        IsExternal,
        Url,
        Target,
        RouteParamsJson,
        SortOrder,
        IsVisible,
        IsActive,
        PermissionKey,
        CreatedBy,
        CreatedDate,
        LastUpdatedBy,
        Lastupdate
    )
    VALUES (
        N'Posting Order / Force Order',             -- MenuNameEn
        N'বদলি আদেশ / ফোর্স অর্ডার',                 -- MenuNameBangla
        11,                                          -- ParentMenuId: New Posting Order
        N'pi-fw pi-file-export',                     -- IconName
        'pi',                                        -- IconType
        NULL,                                        -- CssClass
        1,                                           -- MenuType: AngularRoute
        N'/posting/posting-order-generate',           -- RouterName
        0,                                           -- ExactMatch
        NULL,                                        -- RouterOutlet
        0,                                           -- IsExternal
        NULL,                                        -- Url
        NULL,                                        -- Target
        NULL,                                        -- RouteParamsJson
        10,                                          -- SortOrder (after Posting Order Receive = 9)
        1,                                           -- IsVisible
        1,                                           -- IsActive
        NULL,                                        -- PermissionKey
        'system',                                    -- CreatedBy
        SYSDATETIMEOFFSET(),                          -- CreatedDate
        'system',                                    -- LastUpdatedBy
        SYSDATETIMEOFFSET()                           -- Lastupdate
    );

-- Verify
SELECT Id, MenuNameEn, RouterName, SortOrder
FROM dbo.Menu
WHERE ParentMenuId = 11
ORDER BY SortOrder;
