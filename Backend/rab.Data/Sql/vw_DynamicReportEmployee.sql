-- View: Dynamic Report Employee
-- Extends vw_DynamicSearchEmployee with address fields (Division / District /
-- Upazila / Post Office / detail) plus the bilingual (BN) labels for the
-- coded fields the source view only resolves to EN.
--
-- Cardinality: ONE ROW PER (employee × active address) — addresses are
-- LEFT-joined so employees with no AddressInfo rows still appear once with
-- nulls in the address columns. An employee with both a Permanent and a
-- Present address will appear twice. This matches the address-location
-- report's cardinality so the dynamic report can render the same default
-- layout (one row per address).
--
-- Performance: built on top of the existing vw_DynamicSearchEmployee
-- (which is in turn built on vw_ServingMemberFilter → vw_EmployeeServiceOverview),
-- so all the heavy employee/org/posting joins are already memoised. The
-- additional joins here are LEFT JOINs to AddressInfo + CommonCode +
-- FamilyInfo + MotherOrg, each on a single-column key with an existing
-- index. Expected per-page cost: ~1 round trip + 1 batched lookup for any
-- SpecialQualifications CSV column.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportEmployee] AS
SELECT
    -- ── Employee / service columns (from vw_DynamicSearchEmployee) ──────
    sf.[EmployeeID],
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

    -- ── Bilingual labels for fields the source view only has EN for ────
    -- The frontend uses the codeValue(en, bn) fallback rule, so adding BN
    -- alongside EN lets reports render correctly in both languages without
    -- a per-cell CommonCode subquery.
    cc_pre_bn.[CodeValueBN]     AS PrefixBN,
    cc_app_bn.[CodeValueBN]     AS AppointmentBN,
    cc_mt_bn.[CodeValueBN]      AS MemberTypeBN,
    mo.[OrgNameBN]              AS MotherOrganizationBN,
    cc_rk_bn.[CodeValueBN]      AS ArmyRankBN,
    cc_cor_bn.[CodeValueBN]     AS CorpsBN,
    cc_tr_bn.[CodeValueBN]      AS TradeBN,
    cc_gn_bn.[CodeValueBN]      AS GenderBN,
    cc_mu_bn.[CodeValueBN]      AS MotherUnitBN,
    cc_ru_bn.[CodeValueBN]      AS RABUnitBN,
    sf.[RabRank]                AS RabRank,
    sf.[RabRankBN]              AS RabRankBN,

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

    -- ── Address row (LEFT-joined) ───────────────────────────────────────
    addr.[AddressId],
    addr.[Active]               AS AddressActive,
    -- LocationType — the report's Permanent/Present/SpousePermanent/SpousePresent.
    -- Frontend collapses Spouse* to base label via displayLocationType().
    addr.[LocationType],
    addr.[FMID],
    addr.[HouseRoad],
    addr.[AddressAreaEN]        AS AddressAreaEN,
    addr.[AddressAreaBN]        AS AddressAreaBN,
    addr.[PostCode],
    addr.[DivisionType]         AS DivisionId,
    cc_div.[CodeValueEN]        AS Division,
    cc_div.[CodeValueBN]        AS DivisionBN,
    addr.[DistrictType]         AS DistrictId,
    cc_dist.[CodeValueEN]       AS District,
    cc_dist.[CodeValueBN]       AS DistrictBN,
    addr.[ThanaType]            AS UpazilaId,
    cc_upz.[CodeValueEN]        AS Upazila,
    cc_upz.[CodeValueBN]        AS UpazilaBN,
    addr.[PostOfficeType]       AS PostOfficeId,
    cc_po.[CodeValueEN]         AS PostOffice,
    cc_po.[CodeValueBN]         AS PostOfficeBN,

    -- ── Address owner (Self when FMID null/0, else relationship label) ──
    -- Mirrors the AddressOwnerEN/BN expressions in ReportQuery.GetAddressLocation.
    CASE
        WHEN addr.[FMID] IS NULL OR addr.[FMID] = 0 THEN N'Self'
        ELSE ISNULL(cc_rel.[CodeValueEN], N'Family')
    END                          AS AddressOwner,
    CASE
        WHEN addr.[FMID] IS NULL OR addr.[FMID] = 0 THEN N'নিজ'
        ELSE ISNULL(cc_rel.[CodeValueBN], N'পরিবার')
    END                          AS AddressOwnerBN,
    fm.[Relation]                AS AddressOwnerRelationId,

    -- ── Stable composite key — uniquely identifies a row across pages ──
    CONCAT(sf.[EmployeeID], N'-', ISNULL(CAST(addr.[AddressId] AS NVARCHAR(20)), N'0'))
                                AS RowKey
FROM [dbo].[vw_DynamicSearchEmployee] sf
LEFT JOIN [dbo].[AddressInfo] addr
    ON addr.[EmployeeID] = sf.[EmployeeID]
LEFT JOIN [dbo].[FamilyInfo] fm
    ON fm.[EmployeeId]   = addr.[EmployeeID]
   AND fm.[FMID]         = addr.[FMID]
-- Address-level CommonCode lookups (bilingual)
LEFT JOIN [dbo].[CommonCode] cc_div
    ON cc_div.[CodeId]   = addr.[DivisionType]
   AND cc_div.[CodeType] = N'Division'
LEFT JOIN [dbo].[CommonCode] cc_dist
    ON cc_dist.[CodeId]  = addr.[DistrictType]
   AND cc_dist.[CodeType]= N'District'
LEFT JOIN [dbo].[CommonCode] cc_upz
    ON cc_upz.[CodeId]   = addr.[ThanaType]
   AND cc_upz.[CodeType] = N'Upazila'
LEFT JOIN [dbo].[CommonCode] cc_po
    ON cc_po.[CodeId]    = addr.[PostOfficeType]
   AND cc_po.[CodeType]  = N'PostOffice'
LEFT JOIN [dbo].[CommonCode] cc_rel
    ON cc_rel.[CodeId]   = fm.[Relation]
   AND cc_rel.[CodeType] = N'Relationship'
-- Bilingual labels for service-side coded fields the base view only has EN for.
-- Each joins on the field's *Id column already exposed by vw_DynamicSearchEmployee.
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
