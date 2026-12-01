/*  ─────────────────────────────────────────────────────────────────────────
    Deployment script: পূর্ববতী কর্মস্থল now shows the mother unit's district.

    Adds MotherUnitDistrictName / MotherUnitDistrictNameBN — resolved from
    EmployeeInfo.LastMotherUnitDistrictId, falling back to MotherOrg.DistrictId
    (the same district the existing AOR unit lookup uses) via CommonCode
    (CodeType = 'District') — to the three objects the posting previews read:

        1. sp_GetDraftPostingEmployees           → posting notesheet (new posting)
        2. sp_GetDraftInterPostingEmployees      → posting notesheet (inter posting)
        3. vw_NewPostingOrderWithEmployees       → posting order preview

    The mother-unit name is returned exactly as it is stored — nothing about it
    changes. The UI simply appends this district after it, comma-separated:
        <unit name> + ", " + <district>

    Police exception: members whose ROOT mother organisation (dbo.MotherOrg row
    with ParentOrg IS NULL, i.e. the Org Setup entry) is named 'Police' get NULL
    for the district, so their cell shows the unit name alone — no trailing comma.
    Rename that Org Setup row and the exception stops matching.

    Run this whole file once (SSMS / sqlcmd) against the ROFIMS database, then
    deploy the matching API build — EF selects the new columns by name, so the
    database must be updated first.

    Idempotent: every object below is CREATE OR ALTER — safe to re-run.
    ───────────────────────────────────────────────────────────────────────── */
GO


/* ══════════════════════════════════════════════════════════════════════════
   1/3 — sp_GetDraftPostingEmployees
   ══════════════════════════════════════════════════════════════════════════ */
/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_GetDraftPostingEmployees
    Desc:   Returns draft posting employees with AOR lookups.
            Uses temp tables to split comma-separated DistrictIds/UpazilaIds
            from RABUnitAOR — indexed JOINs instead of LIKE pattern scans.
    Param:  @DraftPostingMasterId — filter by specific draft posting master
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE [dbo].[sp_GetDraftPostingEmployees]
    @DraftPostingMasterId INT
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
        el.[SendingRemark],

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
        e_mo.[TradeMark]            AS TradeRemarks,
        spec_qual.QualNamesEN       AS SpecialQualifications,
        spec_qual.QualNamesBN       AS SpecialQualificationsBN,
        prof_qual.NamesEN           AS ProfessionalQualification,
        prof_qual.NamesBN           AS ProfessionalQualificationBN,
        gallantry.NamesEN           AS GallantryAwardsDecoration,
        gallantry.NamesBN           AS GallantryAwardsDecorationBN,
        el.[MotherUnitName],
        el.[MotherUnitNameBN],
        el.[JoiningDateInRAB],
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
        aor_mo.UnitNamesEN          AS MotherOrgLocationName,
        aor_mo.UnitNamesBN          AS MotherOrgLocationNameBN,

        -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg fallback),
        -- shown after the mother-unit name — same district the AOR lookup above resolves.
        -- Police members are the exception: no district is appended for them. The unit
        -- name itself is never altered — this only returns NULL so the UI has nothing
        -- to append after the comma.
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,

        dm.[CreatedBy],
        dm.[CreatedDate]

    FROM [dbo].[DraftPostingMaster] dm
    INNER JOIN [dbo].[DraftPostingDetail] dd
        ON dd.[DraftPostingMasterId] = dm.[Id]
    INNER JOIN [dbo].[vw_EmployeeList] el
        ON el.[EmployeeID] = dd.[EmployeeId]

    LEFT JOIN [dbo].[EmployeeInfo] e_mo
        ON e_mo.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[PersonalInfo] p
        ON p.[EmployeeID] = dd.[EmployeeId]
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

    WHERE dm.[Id] = @DraftPostingMasterId
    ORDER BY el.[RankSortOrder], dd.[Id];

    -- ══ 3. Cleanup ══
    DROP TABLE #AOR_Districts;
    DROP TABLE #AOR_Upazilas;
END
GO

/* ══════════════════════════════════════════════════════════════════════════
   2/3 — sp_GetDraftInterPostingEmployees
   ══════════════════════════════════════════════════════════════════════════ */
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
        el.[InterPostingRemark],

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

        -- Previous RAB service units
        prev_rab.UnitNamesEN        AS PreviousRabUnits,
        prev_rab.UnitNamesBN        AS PreviousRabUnitsBN,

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

    -- Previous RAB service units
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM [dbo].[PreviousRABServiceInfo] p
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = p.[RABUnitCodeId]
           AND (cc_u.[CodeType] = N'RABUNIT' OR cc_u.[CodeType] = N'RabUnit')
        WHERE p.[EmployeeID] = dd.[EmployeeId]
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

    WHERE dm.[Id] = @DraftInterPostingMasterId
    ORDER BY el.[RankSortOrder], dd.[Id];

    -- ══ 3. Cleanup ══
    DROP TABLE #AOR_Districts;
    DROP TABLE #AOR_Upazilas;
END
GO

/* ══════════════════════════════════════════════════════════════════════════
   3/3 — vw_NewPostingOrderWithEmployees
   ══════════════════════════════════════════════════════════════════════════ */
-- Optimized view for posting-order-preview page.
-- FLATTENED: No nested views (vw_EmployeeList, vw_ServingMemberFilter eliminated).
-- Each base table (EmployeeInfo, PersonalInfo, MotherOrg, PreviousRABServiceInfo, AddressInfo) is joined exactly ONCE.
-- Includes approval columns directly from PostingOrderMaster.

CREATE OR ALTER VIEW [dbo].[vw_NewPostingOrderWithEmployees] AS
SELECT
    -- ── Master ──────────────────────────────────────────────
    pm.[Id]                     AS PostingOrderMasterId,
    pm.[PostingOrderNo],
    pm.[PostingOrderDate],
    pm.[PostingType],
    pm.[NoteSheetId],
    pm.[RefPostingOrderMasterId],
    pm.[ReferenceNumber],
    pm.[Subject],
    pm.[MainText],
    pm.[SubText],
    pm.[TextType],
    pm.[FilesReferences],
    pm.[Status],
    pm.[Remarks]                AS MasterRemarks,
    pm.[FooterText],
    pm.[CreatedBy],
    pm.[CreatedDate],

    -- ── Approval ────────────────────────────────────────────
    pm.[ApprovalEmployeeId],
    pm.[ApprovalStatus],
    pm.[ApprovalNote],
    pm.[CancelReason],
    pm.[ApprovalDate],

    -- ── NoteSheet info ──────────────────────────────────────
    ns.[NoteSheetNo],
    ns.[TextType]               AS NsTextType,
    ns.[DraftPostingMasterId],

    -- ── Detail ──────────────────────────────────────────────
    pd.[Id]                     AS PostingOrderDetailId,
    pd.[EmployeeId],
    pd.[Remarks]                AS DetailRemarks,

    -- ── NoteSheet remarks ───────────────────────────────────
    COALESCE(dd.[Remarks], did.[Remarks]) AS NoteSheetRemarks,
    e.[SendingRemark],
    e.[InterPostingRemark],

    -- ── Transfer unit ───────────────────────────────────────
    COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId]) AS TransferRabUnitId,
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    -- HQ destination flag: the transfer unit's top-level ancestor has the smallest
    -- RabUnit SortOrder (= RAB HQ). Lets the অনুলিপি list detect HQ without a separate call.
    CASE WHEN COALESCE(cc_tu_p5.[SortOrder], cc_tu_p4.[SortOrder], cc_tu_p3.[SortOrder], cc_tu_p2.[SortOrder], cc_tu_p1.[SortOrder], cc_tu.[SortOrder]) = hq.[HqSortOrder]
         THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS TransferIsHq,

    -- ── Employee info (direct from base tables) ─────────────
    e.[ServiceId],
    cc_prefix.[CodeValueEN]     AS PrefixName,
    cc_prefix.[CodeValueBN]     AS PrefixNameBN,
    e.[FullNameEN],
    e.[FullNameBN],
    e.[RABID]                   AS RabID,
    cc_rank.[CodeValueEN]       AS RankName,
    cc_rank.[CodeValueBN]       AS RankNameBN,
    cc_corps.[CodeValueEN]      AS CorpsName,
    cc_corps.[CodeValueBN]      AS CorpsNameBN,
    cc_trade.[CodeValueEN]      AS TradeName,
    cc_trade.[CodeValueBN]      AS TradeNameBN,
    e.[TradeMark]               AS TradeRemarks,
    prof_qual.NamesEN           AS ProfessionalQualification,
    prof_qual.NamesBN           AS ProfessionalQualificationBN,
    gallantry.NamesEN           AS GallantryAwardsDecoration,
    gallantry.NamesBN           AS GallantryAwardsDecorationBN,
    mo.[OrgNameEN]              AS MotherUnitName,
    mo.[OrgNameBN]              AS MotherUnitNameBN,
    -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg
    -- fallback) — rendered after the mother-unit name, comma-separated. Police members
    -- are the exception: no district is appended for them. The unit name itself is
    -- never altered — this only returns NULL so the UI has nothing to append.
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = 'Police' THEN NULL
         ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = 'Police' THEN NULL
         ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,
    pi.[JoiningDate]            AS JoiningDateInRAB,
    cc_rank.[SortOrder]         AS RankSortOrder,
    mo.[SortOrder]              AS MotherOrgSortOrder,

    -- ── Present RAB unit hierarchy (current serving posting) — পূর্ববতী কর্মস্থল on interposting ──
    smf.[RABUnitId]             AS PresentRabUnitId,
    cc_pru.[CodeValueEN]        AS PresentRabUnitName,
    COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN])   AS PresentRabUnitNameBN,
    cc_prw.[CodeValueEN]        AS PresentRabWingName,
    COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN])   AS PresentRabWingNameBN,
    cc_prb.[CodeValueEN]        AS PresentRabBranchName,
    COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN])   AS PresentRabBranchNameBN,
    cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
    COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
    cc_prse.[CodeValueEN]       AS PresentRabSectionName,
    COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
    cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
    COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

    -- ── Districts (Permanent address only) ────────────────────
    addr_perm.DistrictEN        AS PermanentDistrictName,
    addr_perm.DistrictBN        AS PermanentDistrictNameBN,

    -- ── Posting receive status ──────────────────────────────
    pr.[ReceiveStatus]

FROM [dbo].[PostingOrderMaster] pm
INNER JOIN [dbo].[PostingOrderDetail] pd
    ON pd.[PostingOrderMasterId] = pm.[Id]
   AND pd.[IsDeleted] = 0

-- NoteSheet
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = pm.[NoteSheetId]

-- DraftPostingDetail (TransferRabUnitId for NewPosting)
LEFT JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND dd.[EmployeeId] = pd.[EmployeeId]

-- DraftInterPostingDetail (TransferRabUnitId for InterPosting)
LEFT JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
   AND did.[EmployeeId] = pd.[EmployeeId]

-- PostingReceive
LEFT JOIN [dbo].[PostingReceive] pr
    ON pr.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND pr.[EmployeeId] = pd.[EmployeeId]

-- ── Employee base tables (single scan each) ─────────────────
INNER JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[PersonalInfo] pi
    ON pi.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = e.[LastMotherUnit]
-- Root organisation of the mother unit (Army / Navy / Air Force / Police / …).
-- Units sit one level under their root org, so this single hop is enough.
LEFT JOIN [dbo].[MotherOrg] mo_root
    ON mo_root.[OrgId] = mo.[ParentOrg]
LEFT JOIN [dbo].[CommonCode] cc_mo_dist
    ON cc_mo_dist.[CodeId] = COALESCE(e.[LastMotherUnitDistrictId], mo.[DistrictId])
   AND cc_mo_dist.[CodeType] = N'District'

-- ── Present RAB unit hierarchy (current serving posting) — used for interposting পূর্ববতী কর্মস্থল ──
LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
    ON smf.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_pru  ON cc_pru.[CodeId]  = smf.[RABUnitId]
LEFT JOIN [dbo].[CommonCode] cc_prw  ON cc_prw.[CodeId]  = smf.[RABWingCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prb  ON cc_prb.[CodeId]  = smf.[RABBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prsb ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prse ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prss ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

-- ── CommonCode lookups for employee fields ──────────────────
LEFT JOIN [dbo].[CommonCode] cc_prefix
    ON cc_prefix.[CodeId] = e.[Prefix]
   AND cc_prefix.[CodeType] = N'Prefix'
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N'Trade'

-- ── নিজ জেলা (Permanent) ─────────────────────────────────────
OUTER APPLY (
    SELECT TOP (1) cc.[CodeValueEN] AS DistrictEN, cc.[CodeValueBN] AS DistrictBN
    FROM [dbo].[AddressInfo] a
    INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = a.[DistrictType] AND cc.[CodeType] = N'District'
    WHERE a.[EmployeeID] = pd.[EmployeeId] AND a.[Active] = 1 AND a.[LocationType] = N'Permanent'
    ORDER BY a.[AddressId] DESC
) addr_perm

-- ── Professional Qualification (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
    INNER JOIN [dbo].[CommonCode] cc_pq
        ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
       AND cc_pq.[CodeType] = N'ProfessionalQualification'
    WHERE LTRIM(RTRIM(pq.value)) <> ''
) prof_qual

-- ── Gallantry Awards / Decoration (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[Awards], '') AS NVARCHAR(MAX)), ',') AS gw
    INNER JOIN [dbo].[CommonCode] cc_dec
        ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(gw.value)) AS INT)
       AND cc_dec.[CodeType] = N'Decoration'
    WHERE LTRIM(RTRIM(gw.value)) <> ''
) gallantry

-- ── Transfer RAB unit name + parent chain ───────────────────
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId])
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

-- Smallest RabUnit SortOrder = RAB HQ (single-row scalar; used by the TransferIsHq flag).
CROSS JOIN (
    SELECT MIN([SortOrder]) AS HqSortOrder
    FROM [dbo].[CommonCode]
    WHERE [CodeType] IN (N'RabUnit', N'RABUNIT') AND [Status] = 1
) hq

WHERE pm.[IsDeleted] = 0;

GO

PRINT 'MotherUnitDistrict deployment complete: sp_GetDraftPostingEmployees, sp_GetDraftInterPostingEmployees, vw_NewPostingOrderWithEmployees updated.';
GO
