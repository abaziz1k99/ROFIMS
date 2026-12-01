-- Menu: Pending List for Joining — Transfer Unit (Inter Posting).
-- Receiving unit's replica of the pending inter-posting list; members become
-- actionable once their Movement Order is generated.
-- Parent is resolved from the existing HQ inter pending menu row.

DECLARE @OfficeMgmtId INT = (
    SELECT TOP (1) ParentMenuId
    FROM dbo.Menu
    WHERE RouterName = N'/posting/pending-inter-posting-joining'
);

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/posting/pending-inter-joining-transfer-unit')
BEGIN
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
        N'Pending List for Joining — Transfer Unit (Inter)',
        N'যোগদানের অপেক্ষায় তালিকা — বদলিকৃত ইউনিট (ইন্টার)',
        @OfficeMgmtId,                                      -- ParentMenuId: Office Management
        N'pi-fw pi-sign-in',                                -- IconName
        'pi',                                               -- IconType
        NULL,                                               -- CssClass
        1,                                                  -- MenuType: 1 = AngularRoute
        N'/posting/pending-inter-joining-transfer-unit',    -- RouterName
        0,                                                  -- ExactMatch
        NULL,                                               -- RouterOutlet
        0,                                                  -- IsExternal
        NULL,                                               -- Url
        NULL,                                               -- Target
        NULL,                                               -- RouteParamsJson
        13,                                                 -- SortOrder (after the inter pending list)
        1,                                                  -- IsVisible
        1,                                                  -- IsActive
        NULL,                                               -- PermissionKey
        'system',                                           -- CreatedBy
        SYSDATETIMEOFFSET(),                                -- CreatedDate
        'system',                                           -- LastUpdatedBy
        SYSDATETIMEOFFSET()                                 -- Lastupdate
    );
END
