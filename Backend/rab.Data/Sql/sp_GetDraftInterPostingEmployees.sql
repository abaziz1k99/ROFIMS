/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_GetDraftInterPostingEmployees
    Desc:   Returns draft inter-posting employees with AOR lookups.
            Uses temp tables to split comma-separated DistrictIds/UpazilaIds
            from RABUnitAOR — indexed JOINs instead of LIKE pattern scans.
    Param:  @DraftInterPostingMasterId — filter by specific draft inter-posting master
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE [dbo].[sp_GetDraftInterPostingEmployees]
    @DraftInterPostingMasterId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- ══ 1. Split AOR comma-separated IDs into indexed temp tables (ONCE) ══

    SELECT aor.[RABUnitId], d.DistrictId
    INTO #AOR_Districts
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS DistrictId
        FROM STRING_SPLIT(aor.[DistrictIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) d
    WHERE aor.[Status] = 1 AND d.DistrictId IS NOT NULL;

    SELECT aor.[RABUnitId], u.UpazilaId
    INTO #AOR_Upazilas
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS UpazilaId
        FROM STRING_SPLIT(aor.[UpazilaIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) u
    WHERE aor.[Status] = 1 AND u.UpazilaId IS NOT NULL;

    CREATE INDEX IX_AOR_D ON #AOR_Districts (DistrictId) INCLUDE (RABUnitId);
    CREATE INDEX IX_AOR_U ON #AOR_Upazilas (UpazilaId)  INCLUDE (RABUnitId);

    -- ══ 2. Main query ══

    SELECT
        dm.[Id]                     AS DraftInterPostingMasterId,
        dm.[DraftInterPostingNo],
        dm.[DraftInterPostingDate],
        dm.[DraftInterPostingStatus],

        dd.[Id]                     AS DraftInterPostingDetailId,
        dd.[EmployeeId],
        dd.[TransferRabUnitId],
        CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
        CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
        dd.[Remarks],
        el.[SendingRemark],
        dd.[InterPostingRemark],
    dd.[InterPostingRemarkType],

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
        prof_qual.NamesEN               AS ProfessionalQualification,
        prof_qual.NamesBN               AS ProfessionalQualificationBN,
        gallantry.NamesEN               AS GallantryAwardsDecoration,
        gallantry.NamesBN               AS GallantryAwardsDecorationBN,
        el.[MotherUnitName],
        el.[MotherUnitNameBN],
        el.[JoiningDate]                AS JoiningDateInRAB,
        el.[RankSortOrder],
        el.[MotherOrgSortOrder],

        -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
        CASE
            WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_own.UnitNamesEN IS NOT NULL
                THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_own.UnitNamesEN + ')'
            WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
            ELSE NULL
        END AS PermanentDistrictName,
        CASE
            WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_own.UnitNamesBN IS NOT NULL
                THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_own.UnitNamesBN + ')'
            WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
            ELSE NULL
        END AS PermanentDistrictNameBN,

        -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
        CASE
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_sp.UnitNamesEN IS NOT NULL
                THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_sp.UnitNamesEN + ')'
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
            ELSE NULL
        END AS SpousePermanentDistrictName,
        CASE
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_sp.UnitNamesBN IS NOT NULL
                THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_sp.UnitNamesBN + ')'
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
            ELSE NULL
        END AS SpousePermanentDistrictNameBN,

        -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
        aor_mo.UnitNamesEN              AS MotherOrgLocationName,
        aor_mo.UnitNamesBN              AS MotherOrgLocationNameBN,

        -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg
        -- fallback) — shown after the mother-unit name, comma-separated. Police members
        -- are the exception: no district is appended for them. The unit name itself is
        -- never altered — this only returns NULL so the UI has nothing to append.
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,

        -- Previous RAB service units (flat comma list — legacy)
        prev_rab.UnitNamesEN        AS PreviousRabUnits,
        prev_rab.UnitNamesBN        AS PreviousRabUnitsBN,

        -- পূর্ববতী কর্মস্থল (inter posting) অংশ ২: the member's full RAB posting history
        -- from PreviousRABServiceInfo — deepest node of each posting, '/'-joined,
        -- oldest→present (ServiceFrom ascending, currently-active posting forced last).
        prev_rab.ChainEN            AS PrevRabServiceChain,
        prev_rab.ChainBN            AS PrevRabServiceChainBN,

        smf.[RABUnitId]             AS PresentRabUnitId,
        cc_pru.[CodeValueEN]        AS PresentRabUnitName,
        COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN]) AS PresentRabUnitNameBN,

        cc_prw.[CodeValueEN]        AS PresentRabWingName,
        COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN]) AS PresentRabWingNameBN,
        cc_prb.[CodeValueEN]        AS PresentRabBranchName,
        COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN]) AS PresentRabBranchNameBN,
        cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
        COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
        cc_prse.[CodeValueEN]       AS PresentRabSectionName,
        COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
        cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
        COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

        dm.[CreatedBy],
        dm.[CreatedDate]

    FROM [dbo].[DraftInterPostingMaster] dm
    INNER JOIN [dbo].[DraftInterPostingDetail] dd
        ON dd.[DraftInterPostingMasterId] = dm.[Id]
    INNER JOIN [dbo].[vw_EmployeeList] el
        ON el.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[PersonalInfo] p
        ON p.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
        ON smf.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[CommonCode] cc_pru
        ON cc_pru.[CodeId] = smf.[RABUnitId]
    LEFT JOIN [dbo].[CommonCode] cc_prw
        ON cc_prw.[CodeId] = smf.[RABWingCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prb
        ON cc_prb.[CodeId] = smf.[RABBranchCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prsb
        ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prse
        ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prss
        ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

    LEFT JOIN [dbo].[EmployeeInfo] e_mo
        ON e_mo.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[MotherOrg] mo_direct
        ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]
    -- Root organisation of the mother unit (Army / Navy / Air Force / Police / …).
    -- Units sit one level under their root org, so this single hop is enough.
    LEFT JOIN [dbo].[MotherOrg] mo_root
        ON mo_root.[OrgId] = mo_direct.[ParentOrg]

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
    LEFT JOIN [dbo].[CommonCode] cc_mo_dist
        ON cc_mo_dist.[CodeId] = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
       AND cc_mo_dist.[CodeType] = N'District'

    -- ── AOR নিজ জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.PermThanaId
              AND addr.PermThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.PermDistrictId
              AND addr.PermDistrictId IS NOT NULL
              -- District is the FALLBACK: use it whenever the thana has no upazila-level
              -- AOR mapping (covers thana NULL and thana-set-but-unmapped alike).
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.PermThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_own

    -- ── AOR স্পাউস জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.SpThanaId
              AND addr.SpThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.SpDistrictId
              AND addr.SpDistrictId IS NOT NULL
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.SpThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_sp

    -- ── AOR পূর্ববতী কর্মস্থল: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
              AND COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_mo

    -- Previous RAB service units + chronological posting chain (deepest node each).
    -- UnitNames* = legacy flat comma list of battalion-level names.
    -- Chain*     = পূর্ববতী কর্মস্থল অংশ ২: deepest node of every posting, '/'-joined,
    --              ordered oldest→present (ServiceFrom asc; currently-active row last).
    OUTER APPLY (
        SELECT
            STRING_AGG(x.unitEN, ', ') AS UnitNamesEN,
            STRING_AGG(x.unitBN, ', ') AS UnitNamesBN,
            STRING_AGG(x.deepestEN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainEN,
            STRING_AGG(x.deepestBN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainBN
        FROM (
            SELECT
                p.[PreviousRABServiceID],
                p.[ServiceFrom],
                CASE WHEN p.[IsCurrentlyActive] = 1 THEN 1 ELSE 0 END AS sortActive,
                cc_u.[CodeValueEN] AS unitEN,
                COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS unitBN,
                -- Deepest filled level (SubSection → Unit), name resolved deepest-first.
                COALESCE(cc_ss.[CodeValueEN], cc_se.[CodeValueEN], cc_sb.[CodeValueEN], cc_br.[CodeValueEN], cc_wg.[CodeValueEN], cc_u.[CodeValueEN]) AS deepestEN,
                COALESCE(cc_ss.[CodeValueBN], cc_ss.[CodeValueEN], cc_se.[CodeValueBN], cc_se.[CodeValueEN], cc_sb.[CodeValueBN], cc_sb.[CodeValueEN], cc_br.[CodeValueBN], cc_br.[CodeValueEN], cc_wg.[CodeValueBN], cc_wg.[CodeValueEN], cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS deepestBN
            FROM [dbo].[PreviousRABServiceInfo] p
            LEFT JOIN [dbo].[CommonCode] cc_u
                ON cc_u.[CodeId] = p.[RABUnitCodeId]
               AND (cc_u.[CodeType] = N'RABUNIT' OR cc_u.[CodeType] = N'RabUnit')
            LEFT JOIN [dbo].[CommonCode] cc_wg
                ON cc_wg.[CodeId] = p.[RABWingCodeId]       AND cc_wg.[CodeType] = N'RabWing'
            LEFT JOIN [dbo].[CommonCode] cc_br
                ON cc_br.[CodeId] = p.[RABBranchCodeId]     AND cc_br.[CodeType] = N'RabBranch'
            LEFT JOIN [dbo].[CommonCode] cc_sb
                ON cc_sb.[CodeId] = p.[RABSubBranchCodeId]  AND cc_sb.[CodeType] = N'RabSubBranch'
            LEFT JOIN [dbo].[CommonCode] cc_se
                ON cc_se.[CodeId] = p.[RABSectionCodeId]    AND cc_se.[CodeType] = N'RabSection'
            LEFT JOIN [dbo].[CommonCode] cc_ss
                ON cc_ss.[CodeId] = p.[RABSubSectionCodeId] AND cc_ss.[CodeType] = N'RabSubSection'
            WHERE p.[EmployeeID] = dd.[EmployeeId]
        ) x
    ) prev_rab

    -- Special qualifications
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

    -- Professional qualifications (PersonalInfo, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
        INNER JOIN [dbo].[CommonCode] cc_pq
            ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
           AND cc_pq.[CodeType] = N'ProfessionalQualification'
        WHERE LTRIM(RTRIM(pq.value)) <> ''
    ) prof_qual

    -- Gallantry awards / decorations (PersonalInfo.Awards, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
        INNER JOIN [dbo].[CommonCode] cc_dec
            ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
           AND cc_dec.[CodeType] = N'Decoration'
        WHERE LTRIM(RTRIM(aw.value)) <> ''
    ) gallantry

    -- Transfer RAB unit name + parent chain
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
        ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId]

    -- RAB-equivalent rank, for ordering only: MotherOrgRank → RankEquivalent →
    -- EquivalentName CommonCode, whose SortOrder is the cross-org RAB seniority
    -- ladder. The mapping is maintained in Basic Setup → Rank Equivalent; members
    -- from different mother organisations therefore interleave by RAB seniority
    -- instead of by their own organisation's rank order.
    OUTER APPLY (
        SELECT TOP (1) re.[EquivalentNameID]
        FROM [dbo].[RankEquivalent] re
        WHERE re.[MotherOrgRankId] = el.[RankId]
        ORDER BY re.[SortOrder], re.[EquivalentNameID]
    ) rabrank
    LEFT JOIN [dbo].[CommonCode] cc_rabrank
        ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
       AND cc_rabrank.[CodeType] = N'EquivalentName'

    WHERE dm.[Id] = @DraftInterPostingMasterId
    -- Inter posting order: RAB-equivalent rank → mother-org rank → mother organisation →
    -- trade → service id (ASCENDING). Within one RAB-equivalent rank, members order
    -- by their own organisation's rank seniority (vw_EmployeeList.RankSortOrder, the
    -- MotherOrgRank CommonCode SortOrder). A rank with no equivalent mapping, a rank
    -- with no sort order, a member with no mother org and a member with no trade each
    -- sort LAST within their group rather than leading it (NULLs sort first in T-SQL).
    -- Draft-detail Id is the final tie-break so the order stays stable when two rows
    -- match on everything.
    -- ServiceId is a digit string, so it is cast to a number first — otherwise a
    -- lexical sort puts '10' before '2'. The raw string is kept as a fallback so any
    -- non-numeric id still orders deterministically.
    --
    -- Mother org groups by the ROOT organisation (Army / Navy / Police / …), NOT the
    -- leaf posting unit: mo_root is the parent of the member's LastMotherUnit, so every
    -- member of e.g. Police collapses to one sort key and then orders by service id.
    -- vw_EmployeeList.MotherOrgSortOrder is the LEAF unit's order and would scatter them
    -- across units (DMP, CMP, District Police …).
    ORDER BY CASE WHEN cc_rabrank.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             cc_rabrank.[SortOrder],
             CASE WHEN el.[RankSortOrder] IS NULL THEN 1 ELSE 0 END,
             el.[RankSortOrder],
             CASE WHEN mo_root.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             mo_root.[SortOrder],
             CASE WHEN el.[TradeName] IS NULL OR el.[TradeName] = N'' THEN 1 ELSE 0 END,
             el.[TradeName],
             TRY_CAST(el.[ServiceId] AS BIGINT),
             el.[ServiceId],
             dd.[Id];

    -- ══ 3. Cleanup ══
    DROP TABLE #AOR_Districts;
    DROP TABLE #AOR_Upazilas;
END
GO
