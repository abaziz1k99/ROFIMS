-- View: DraftPostingMaster + DraftPostingDetail + vw_EmployeeList + CommonCode (TransferRabUnit)
-- Includes both EN and BN columns for bilingual support.
-- নিজ জেলা, স্পাউস জেলা & পূর্ববতী কর্মস্থল columns show the RAB unit name(s) covering that area (via RABUnitAOR).
-- AOR lookups use STRING_AGG to return ALL matching RAB units (comma-separated).
--
-- নিজ জেলা = Permanent address, স্পাউস জেলা = SpousePermanent/WifePermanent address
-- OPTIMIZATIONS over previous version:
--   1. Combined address OUTER APPLYs → 1 (AddressInfo scanned once per employee)
--   2. Combined AOR OUTER APPLYs → 1 (RABUnitAOR scanned once per employee)
--   3. Reuse vw_EmployeeList columns (SendingRemark, MotherUnitName) instead of redundant EmployeeInfo reads

CREATE OR ALTER VIEW [dbo].[vw_DraftPostingWithEmployees] AS
SELECT
    dm.[Id]                     AS DraftPostingMasterId,
    dm.[DraftPostingNo],
    dm.[DraftPostingDate],
    dm.[DraftPostingStatus],

    dd.[Id]                     AS DraftPostingDetailId,
    dd.[EmployeeId],
    dd.[TransferRabUnitId],
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    dd.[Remarks],
    dd.[SendingRemark],
        dd.[SendingRemarkType],

    el.[IsSendingNotesheetStatus],
    el.[ServiceId],
    el.[PrefixName],
    el.[PrefixNameBN],
    el.[FullNameEN],
    el.[FullNameBN],
    el.[RABID]                  AS RabID,
    el.[RankName],
    el.[RankNameBN],
    el.[CorpsName],
    el.[CorpsNameBN],
    el.[TradeName],
    el.[TradeNameBN],
    e_mo.[TradeMark]                AS TradeRemarks,
    spec_qual.QualNamesEN           AS SpecialQualifications,
    spec_qual.QualNamesBN           AS SpecialQualificationsBN,
    el.[MotherUnitName],
    el.[MotherUnitNameBN],
    el.[JoiningDateInRAB],
    el.[RankSortOrder],
    el.[MotherOrgSortOrder],

    -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
    CASE
        WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_all.OwnUnitsEN IS NOT NULL
            THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_all.OwnUnitsEN + ')'
        WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
        ELSE NULL
    END AS PermanentDistrictName,
    CASE
        WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_all.OwnUnitsBN IS NOT NULL
            THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_all.OwnUnitsBN + ')'
        WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
        ELSE NULL
    END AS PermanentDistrictNameBN,

    -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
    CASE
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_all.SpUnitsEN IS NOT NULL
            THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_all.SpUnitsEN + ')'
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
        ELSE NULL
    END AS SpousePermanentDistrictName,
    CASE
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_all.SpUnitsBN IS NOT NULL
            THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_all.SpUnitsBN + ')'
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
        ELSE NULL
    END AS SpousePermanentDistrictNameBN,

    -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
    aor_all.MoUnitsEN               AS MotherOrgLocationName,
    aor_all.MoUnitsBN               AS MotherOrgLocationNameBN,

    dm.[CreatedBy],
    dm.[CreatedDate]
FROM [dbo].[DraftPostingMaster] dm
INNER JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = dm.[Id]
INNER JOIN [dbo].[vw_EmployeeList] el
    ON el.[EmployeeID] = dd.[EmployeeId]

-- EmployeeInfo: only needed for TradeMark, SpecialQualifications, LastMotherUnitDistrictId
LEFT JOIN [dbo].[EmployeeInfo] e_mo
    ON e_mo.[EmployeeID] = dd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo_direct
    ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]

-- ── Addresses: Permanent + SpousePermanent ──
OUTER APPLY (
    SELECT
        MAX(CASE WHEN LocationType = N'Permanent' THEN DistrictType END) AS PermDistrictId,
        MAX(CASE WHEN LocationType = N'Permanent' THEN ThanaType    END) AS PermThanaId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN DistrictType END) AS SpDistrictId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN ThanaType    END) AS SpThanaId
    FROM (
        SELECT [LocationType], [DistrictType], [ThanaType],
               ROW_NUMBER() OVER (PARTITION BY [LocationType] ORDER BY [AddressId] DESC) AS rn
        FROM [dbo].[AddressInfo]
        WHERE [EmployeeID] = dd.[EmployeeId]
          AND [Active] = 1
          AND [LocationType] IN (N'Permanent', N'SpousePermanent', N'WifePermanent')
    ) t WHERE rn = 1
) addr

LEFT JOIN [dbo].[CommonCode] cc_perm
    ON cc_perm.[CodeId] = addr.[PermDistrictId] AND cc_perm.[CodeType] = N'District'
LEFT JOIN [dbo].[CommonCode] cc_sp_dist
    ON cc_sp_dist.[CodeId] = addr.[SpDistrictId] AND cc_sp_dist.[CodeType] = N'District'

-- ── AOR: single scan of RABUnitAOR instead of 3 separate lookups ──
OUTER APPLY (
    SELECT
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_en END, ', ') AS OwnUnitsEN,
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_bn END, ', ') AS OwnUnitsBN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_en END, ', ') AS SpUnitsEN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_bn END, ', ') AS SpUnitsBN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_en END, ', ') AS MoUnitsEN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_bn END, ', ') AS MoUnitsBN
    FROM (
        SELECT
            cc_u.[CodeValueEN] AS unit_en,
            COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS unit_bn,
            CASE WHEN (
                (addr.[PermThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[PermThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[PermThanaId] IS NULL AND addr.[PermDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[PermDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_own,
            CASE WHEN (
                (addr.[SpThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[SpThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[SpThanaId] IS NULL AND addr.[SpDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[SpDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_sp,
            CASE WHEN (
                COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
                AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) AS NVARCHAR(20)) + ',%'
            ) THEN 1 ELSE 0 END AS match_mo
        FROM [dbo].[RABUnitAOR] aor
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = aor.[RABUnitId]
           AND cc_u.[CodeType] = N'RabUnit'
        WHERE aor.[Status] = 1
    ) t
    WHERE match_own = 1 OR match_sp = 1 OR match_mo = 1
) aor_all

-- Special qualifications (comma-separated CommonCode ids → resolved names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N'SpecialQualification'
    WHERE LTRIM(RTRIM(sq.value)) <> ''
) spec_qual

-- Transfer RAB unit name + parent chain (PK lookups, already fast)
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = dd.[TransferRabUnitId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p1
    ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p2
    ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p3
    ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p4
    ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p5
    ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId];

GO
