-- View: Dynamic Report Family Member
-- Family-member-cardinality counterpart to vw_DynamicReportEmployee.
-- The employee view yields one row per (employee × address); this view
-- yields ONE ROW PER FAMILY MEMBER, joined to the full employee record.
-- An employee with three family members appears three times, each row
-- carrying the SAME employee/service/personal fields plus the family-
-- specific columns (FMID, Family Member Name, Relation, Occupation,
-- Occupation Details).
--
-- Backing the family-occupation report's column picker: lets it offer
-- the same ~30 ReportFieldRegistry fields as address-location, while
-- keeping the family-member granularity that defines the report.
--
-- Performance: reuses vw_DynamicSearchEmployee (which already collapses
-- the employee enrichment joins) as the per-employee enrichment, plus
-- two CommonCode lookups for Relation/Occupation bilingual names and
-- the same set of bilingual side-joins vw_DynamicReportEmployee uses
-- for service-side coded fields.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportFamilyMember] AS
SELECT
    -- ── Family-specific row identity ────────────────────────────────────
    fm.[FMID],
    fm.[EmployeeId]              AS EmployeeID,
    fm.[NameEN]                  AS FamilyMemberName,
    fm.[NameBN]                  AS FamilyMemberNameBN,
    fm.[Relation]                AS RelationId,
    cc_rel.[CodeValueEN]         AS Relation,
    cc_rel.[CodeValueBN]         AS RelationBN,
    fm.[Occupation]              AS OccupationId,
    cc_occ.[CodeValueEN]         AS Occupation,
    cc_occ.[CodeValueBN]         AS OccupationBN,
    fm.[OccupationDetails],

    -- Family-member personal-info pass-through (NID / Mobile / Email
    -- columns on FamilyInfo are the family-member's own — not the
    -- employee's, which already arrive via sf.* below). Exposed under
    -- distinct names so a report can pick whichever side it wants.
    fm.[NID]                     AS FamilyMemberNID,
    fm.[MobileNo]                AS FamilyMemberMobile,
    fm.[Email]                   AS FamilyMemberEmail,
    fm.[DOB]                     AS FamilyMemberDOB,

    -- ── Employee enrichment (mirrors vw_DynamicReportEmployee) ─────────
    sf.[ServiceId],
    sf.[RABID],
    sf.[NameEnglish],
    sf.[NameBangla],
    sf.[NID],
    sf.[PrefixId],
    sf.[Prefix],
    sf.[AppointmentId],
    sf.[Appointment],
    sf.[MemberTypeId],
    sf.[MemberType],
    sf.[MotherOrganizationId],
    sf.[MotherOrganization],
    sf.[ArmyRankId],
    sf.[ArmyRank],
    sf.[CorpsId],
    sf.[Corps],
    sf.[TradeId],
    sf.[Trade],
    sf.[TradeRemarks],
    sf.[GenderId],
    sf.[Gender],
    sf.[DateOfCommission],
    sf.[DateOfJoiningInServiceTraining],
    sf.[MotherUnitId],
    sf.[MotherUnit],
    sf.[Location],
    sf.[RABUnitId],
    -- Deeper RAB org-tree placement levels (for the cascading org-tree filter / rabOrgNode).
    sf.[RABWingCodeId]              AS RABWingId,
    sf.[RABBranchCodeId]            AS RABBranchId,
    sf.[RABSubBranchCodeId]         AS RABSubBranchId,
    sf.[RABSectionCodeId]           AS RABSectionId,
    sf.[RABSubSectionCodeId]        AS RABSubSectionId,
    sf.[RABUnit],
    sf.[RABServiceFrom],
    sf.[RABServiceTo],
    sf.[Status],
    sf.[PostingStatus],
    sf.[JoiningDate],
    sf.[PermanentDistrictType],
    sf.[PermanentDistrictTypeName],
    sf.[DOB],
    sf.[ReligionId],
    sf.[ReligionName],
    sf.[BloodGroup],
    sf.[MaritalStatusId],
    sf.[MaritalStatusName],
    sf.[MobileNo],
    sf.[Email],

    -- ── Bilingual labels for service-side coded fields ─────────────────
    cc_pre_bn.[CodeValueBN]      AS PrefixBN,
    cc_app_bn.[CodeValueBN]      AS AppointmentBN,
    cc_mt_bn.[CodeValueBN]       AS MemberTypeBN,
    mo.[OrgNameBN]               AS MotherOrganizationBN,
    cc_rk_bn.[CodeValueBN]       AS ArmyRankBN,
    cc_cor_bn.[CodeValueBN]      AS CorpsBN,
    cc_tr_bn.[CodeValueBN]       AS TradeBN,
    cc_gn_bn.[CodeValueBN]       AS GenderBN,
    cc_mu_bn.[CodeValueBN]       AS MotherUnitBN,
    cc_ru_bn.[CodeValueBN]       AS RABUnitBN,
    sf.[RabRank]                 AS RabRank,
    sf.[RabRankBN]               AS RabRankBN,

    -- ── Award / Professional Qualification (CSV of CommonCode ids → labels) ──
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueEN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'ProfessionalQualification'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS ProfessionalQualification,
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueBN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'ProfessionalQualification'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS ProfessionalQualificationBN,
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueEN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[Awards], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'Decoration'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS Awards,
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueBN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[Awards], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'Decoration'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS AwardsBN,
    -- Full RAB org-tree placement: Battalion, Wing, Branch, Sub-Branch, Section, Sub-Section.
    CONCAT_WS(N', ', sf.[RABUnit], cc_rw.[CodeValueEN], cc_rb.[CodeValueEN], cc_rsb.[CodeValueEN], cc_rs.[CodeValueEN], cc_rss.[CodeValueEN])           AS RABUnitHierarchy,
    CONCAT_WS(N', ', cc_ru_bn.[CodeValueBN], cc_rw.[CodeValueBN], cc_rb.[CodeValueBN], cc_rsb.[CodeValueBN], cc_rs.[CodeValueBN], cc_rss.[CodeValueBN]) AS RABUnitHierarchyBN,

    -- ── Stable composite key — one row per family member ───────────────
    CONCAT(fm.[EmployeeId], N'-', fm.[FMID]) AS RowKey
FROM [dbo].[FamilyInfo] fm
INNER JOIN [dbo].[vw_DynamicSearchEmployee] sf
    ON sf.[EmployeeID] = fm.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rel
    ON cc_rel.[CodeId]   = fm.[Relation]
   AND cc_rel.[CodeType] = N'Relationship'
LEFT JOIN [dbo].[CommonCode] cc_occ
    ON cc_occ.[CodeId]   = fm.[Occupation]
   AND cc_occ.[CodeType] = N'Occupation'
-- Bilingual labels for service-side coded fields (same set as employee view).
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId]        = sf.[MotherOrganizationId]
LEFT JOIN [dbo].[CommonCode] cc_pre_bn
    ON cc_pre_bn.[CodeId]   = sf.[PrefixId]
   AND cc_pre_bn.[CodeType] = N'Prefix'
LEFT JOIN [dbo].[CommonCode] cc_app_bn
    ON cc_app_bn.[CodeId]   = sf.[AppointmentId]
   AND cc_app_bn.[CodeType] = N'AppointmentCategory'
LEFT JOIN [dbo].[CommonCode] cc_mt_bn
    ON cc_mt_bn.[CodeId]    = sf.[MemberTypeId]
   AND cc_mt_bn.[CodeType]  = N'EmployeeType'
LEFT JOIN [dbo].[CommonCode] cc_rk_bn
    ON cc_rk_bn.[CodeId]    = sf.[ArmyRankId]
   AND cc_rk_bn.[CodeType]  = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_cor_bn
    ON cc_cor_bn.[CodeId]   = sf.[CorpsId]
   AND cc_cor_bn.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_tr_bn
    ON cc_tr_bn.[CodeId]    = sf.[TradeId]
   AND cc_tr_bn.[CodeType]  = N'Trade'
LEFT JOIN [dbo].[CommonCode] cc_gn_bn
    ON cc_gn_bn.[CodeId]    = sf.[GenderId]
   AND cc_gn_bn.[CodeType]  = N'Gender'
LEFT JOIN [dbo].[CommonCode] cc_mu_bn
    ON cc_mu_bn.[CodeId]    = sf.[MotherUnitId]
LEFT JOIN [dbo].[CommonCode] cc_ru_bn
    ON cc_ru_bn.[CodeId]    = sf.[RABUnitId]
   AND cc_ru_bn.[CodeType]  = N'RABUNIT'
-- RAB org-tree levels for the RABUnitHierarchy chain.
LEFT JOIN [dbo].[CommonCode] cc_rw
    ON cc_rw.[CodeId]       = sf.[RABWingCodeId]
   AND cc_rw.[CodeType]     = N'RabWing'
LEFT JOIN [dbo].[CommonCode] cc_rb
    ON cc_rb.[CodeId]       = sf.[RABBranchCodeId]
   AND cc_rb.[CodeType]     = N'RabBranch'
LEFT JOIN [dbo].[CommonCode] cc_rsb
    ON cc_rsb.[CodeId]      = sf.[RABSubBranchCodeId]
   AND cc_rsb.[CodeType]    = N'RabSubBranch'
LEFT JOIN [dbo].[CommonCode] cc_rs
    ON cc_rs.[CodeId]       = sf.[RABSectionCodeId]
   AND cc_rs.[CodeType]     = N'RabSection'
LEFT JOIN [dbo].[CommonCode] cc_rss
    ON cc_rss.[CodeId]      = sf.[RABSubSectionCodeId]
   AND cc_rss.[CodeType]    = N'RabSubSection';
GO
