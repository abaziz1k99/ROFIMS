-- Menu: Pending List for Joining — Transfer Unit (receiving unit's replica page).
-- Members become actionable once their Movement Order is generated.
-- Set @OfficeMgmtId to the Office Management parent menu id before running
-- (same parent as Menu_PendingPostingJoining.sql).

DECLARE @OfficeMgmtId INT = (
    SELECT TOP (1) ParentMenuId
    FROM dbo.Menu
    WHERE RouterName = N'/posting/pending-posting-joining'
);

IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName = N'/posting/pending-joining-transfer-unit')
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
        N'Pending List for Joining — Transfer Unit',
        N'যোগদানের অপেক্ষায় তালিকা — বদলিকৃত ইউনিট',
        @OfficeMgmtId,                                -- ParentMenuId: Office Management
        N'pi-fw pi-sign-in',                          -- IconName
        'pi',                                         -- IconType
        NULL,                                         -- CssClass
        1,                                            -- MenuType: 1 = AngularRoute
        N'/posting/pending-joining-transfer-unit',    -- RouterName
        0,                                            -- ExactMatch
        NULL,                                         -- RouterOutlet
        0,                                            -- IsExternal
        NULL,                                         -- Url
        NULL,                                         -- Target
        NULL,                                         -- RouteParamsJson
        11,                                           -- SortOrder (right after the HQ pending list)
        1,                                            -- IsVisible
        1,                                            -- IsActive
        NULL,                                         -- PermissionKey
        'system',                                     -- CreatedBy
        SYSDATETIMEOFFSET(),                          -- CreatedDate
        'system',                                     -- LastUpdatedBy
        SYSDATETIMEOFFSET()                           -- Lastupdate
    );
END
