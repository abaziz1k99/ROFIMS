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
        N'Pending List for Joining — New Posting',
        N'যোগদানের অপেক্ষায় তালিকা — নতুন পোস্টিং',
        @OfficeMgmtId,                         -- ParentMenuId: Office Management
        N'pi-fw pi-hourglass',                 -- IconName
        'pi',                                  -- IconType
        NULL,                                  -- CssClass
        1,                                     -- MenuType: 1 = AngularRoute
        N'/posting/pending-posting-joining',   -- RouterName
        0,                                     -- ExactMatch
        NULL,                                  -- RouterOutlet
        0,                                     -- IsExternal
        NULL,                                  -- Url
        NULL,                                  -- Target
        NULL,                                  -- RouteParamsJson
        10,                                     -- SortOrder
        1,                                     -- IsVisible
        1,                                     -- IsActive
        NULL,                                  -- PermissionKey
        'system',                              -- CreatedBy
        SYSDATETIMEOFFSET(),                   -- CreatedDate
        'system',                              -- LastUpdatedBy
        SYSDATETIMEOFFSET()                    -- Lastupdate
    );