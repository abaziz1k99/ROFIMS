-- ============================================================
-- Add Menu Item: Onulipi (Copy-To) Config under Basic Setup
-- Parent: Basic Setup (Id = 8)
-- Route: /basic-setup/onulipi-config
-- ============================================================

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
    N'Office Order Onulipi',
    N'অনুলিপি কনফিগারেশন',
    8,                                                  -- ParentMenuId: Basic Setup
    N'pi-fw pi-copy',                                   -- Icon
    'pi',                                               -- IconType
    NULL,                                               -- CssClass
    1,                                                  -- MenuType: AngularRoute
    N'/basic-setup/onulipi-config',                     -- RouterName
    0,                                                  -- ExactMatch
    NULL,                                               -- RouterOutlet
    0,                                                  -- IsExternal
    NULL,                                               -- Url
    NULL,                                               -- Target
    NULL,                                               -- RouteParamsJson
    58,                                                 -- SortOrder (after Posting Order Number Config = 57)
    1,                                                  -- IsVisible
    1,                                                  -- IsActive
    NULL,                                               -- PermissionKey
    'system',                                           -- CreatedBy
    SYSDATETIMEOFFSET(),                                -- CreatedDate
    'system',                                           -- LastUpdatedBy
    SYSDATETIMEOFFSET()                                 -- Lastupdate
);

-- Verify
SELECT Id, MenuNameEn, RouterName, SortOrder
FROM dbo.Menu
WHERE ParentMenuId = 8
ORDER BY SortOrder;
