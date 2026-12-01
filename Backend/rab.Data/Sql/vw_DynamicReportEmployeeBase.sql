USE [ROFIMS]
GO

/****** Object:  View [dbo].[vw_DynamicReportEmployeeBase]    Script Date: 6/25/2026 3:20:22 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- View: Dynamic Report Employee — Per-Employee (Base)
-- Per-employee counterpart to vw_DynamicReportEmployee. The address-flavored
-- view emits ONE ROW PER (employee × address) — useful for the address-location
-- report but produces visible duplicates in any employee-overview report
-- (Member Appointment, Course, Education, etc.) where the address is irrelevant.
--
-- Cardinality: ONE ROW PER EMPLOYEE. No AddressInfo / family-owner joins.
-- All employee + service + personal columns are exposed, plus the same set
-- of bilingual side-joins vw_DynamicReportEmployee adds for service-side
-- coded fields (Prefix, Appointment, MemberType, MotherOrg, ArmyRank,
-- Corps, Trade, Gender, MotherUnit, RABUnit). This view is the shared
-- source for every employee-overview report — keep it free of joins that
-- would multiply row count.
ALTER   VIEW [dbo].[vw_DynamicReportEmployeeBase] AS
SELECT
    -- ── Employee / service columns (from vw_DynamicSearchEmployee) ─────
    sf.[EmployeeID],
    sf.[ServiceId],
    sf.[RABID],
    sf.[NameEnglish],
    sf.[NameBangla],
    sf.[NID],
    sf.[NIDOld],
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
    sf.[OfficerTypeId],
    -- RAB Wing — child of RAB Unit in the CommonCode tree (CodeType=RabWing).
    -- Used by employee-reports/MemberTypeServing as an additional filter.
    sf.[RABWingCodeId]              AS RABWingId,
    -- Deeper RAB org-tree placement levels (children of Wing). Exposed as
    -- queryable id columns so the cascading org-tree filter can match at any
    -- level. Used by employee-reports/MemberAppointment (rabOrgNode filter).
    sf.[RABBranchCodeId]            AS RABBranchId,
    sf.[RABSubBranchCodeId]         AS RABSubBranchId,
    sf.[RABSectionCodeId]           AS RABSectionId,
    sf.[RABSubSectionCodeId]        AS RABSubSectionId,
    -- Personal / Professional / Special qualifications are all a CSV of CommonCode
    -- CodeIds (e.g. "12,45,78") — passed through raw; filtering uses ',' padded
    -- membership match. The unsuffixed label columns resolve them to joined names.
    sf.[PersonalQualification]      AS PersonalQualificationId,
    sf.[ProfessionalQualification]  AS ProfessionalQualificationId,
    sf.[SpecialQualifications]      AS SpecialQualifications,

    -- ── Bilingual labels for service-side coded fields ─────────────────
    cc_pre_bn.[CodeValueBN]      AS PrefixBN,
    cc_app_bn.[CodeValueBN]      AS AppointmentBN,
    cc_mt_bn.[CodeValueBN]       AS MemberTypeBN,
    mo.[OrgNameBN]               AS MotherOrganizationBN,
    cc_rk_bn.[CodeValueBN]       AS ArmyRankBN,
    cc_cor_bn.[CodeValueBN]      AS CorpsBN,
    cc_tr_bn.[CodeValueBN]       AS TradeBN,
    cc_gn_bn.[CodeValueBN]       AS GenderBN,
    -- Mother Unit is a MotherOrg sub-unit (MotherUnitId = EmployeeInfo.LastMotherUnit
    -- = MotherOrg.OrgId), NOT a CommonCode. Mirror the English derivation in
    -- vw_EmployeeServiceOverview (OrgNameBN, guarded by ParentOrg IS NOT NULL).
    CASE WHEN mo_unit_bn.[ParentOrg] IS NOT NULL THEN mo_unit_bn.[OrgNameBN] ELSE NULL END AS MotherUnitBN,
    cc_ru_bn.[CodeValueBN]       AS RABUnitBN,
    cc_ot.[CodeValueEN]          AS OfficerType,
    cc_ot.[CodeValueBN]          AS OfficerTypeBN,
    -- Personal/Professional Qualification are CSV of CommonCode ids (multi-select);
    -- resolve each to a comma-joined label list.
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueEN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[PersonalQualification], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'PersonalQualification'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS PersonalQualification,
    (SELECT STUFF((SELECT N', ' + CAST(cc.[CodeValueBN] AS NVARCHAR(MAX))
        FROM STRING_SPLIT(CAST(ISNULL(sf.[PersonalQualification], '') AS NVARCHAR(MAX)), ',') AS x
        INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = TRY_CAST(LTRIM(RTRIM(x.value)) AS INT) AND cc.[CodeType] = N'PersonalQualification'
        WHERE LTRIM(RTRIM(x.value)) <> '' FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'')
    )                            AS PersonalQualificationBN,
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
    -- Gallantry Awards / Decorations — PersonalInfo.Awards is a CSV of
    -- CommonCode CodeIds (CodeType=Decoration); resolve to comma-joined labels.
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
    -- Raw CSV of Decoration CodeIds — passed through so the `decorationMatch`
    -- filter can do a ',' padded membership match (mirrors SpecialQualifications).
    sf.[Awards]                  AS AwardsCodeIds,
    cc_rw.[CodeValueEN]          AS RABWing,
    cc_rw.[CodeValueBN]          AS RABWingBN,
    -- Full RAB org-tree placement for the member's current/most-recent service
    -- record: Battalion, Wing, Branch, Sub-Branch, Section, Sub-Section.
    -- CONCAT_WS skips NULL levels, so partially-filled placements render cleanly.
    CONCAT_WS(N', ', sf.[RABUnit], cc_rw.[CodeValueEN], cc_rb.[CodeValueEN], cc_rsb.[CodeValueEN], cc_rs.[CodeValueEN], cc_rss.[CodeValueEN])               AS RABUnitHierarchy,
    CONCAT_WS(N', ', cc_ru_bn.[CodeValueBN], cc_rw.[CodeValueBN], cc_rb.[CodeValueBN], cc_rsb.[CodeValueBN], cc_rs.[CodeValueBN], cc_rss.[CodeValueBN])     AS RABUnitHierarchyBN,
    -- RAB (equivalent) Rank — resolved upstream in vw_DynamicSearchEmployee.
    sf.[RabRankId]               AS RabRankId,
    sf.[RabRank]                 AS RabRank,
    sf.[RabRankBN]               AS RabRankBN
FROM [dbo].[vw_DynamicSearchEmployee] sf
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
LEFT JOIN [dbo].[MotherOrg] mo_unit_bn
    ON mo_unit_bn.[OrgId]   = sf.[MotherUnitId]
LEFT JOIN [dbo].[CommonCode] cc_ru_bn
    ON cc_ru_bn.[CodeId]    = sf.[RABUnitId]
   AND cc_ru_bn.[CodeType]  = N'RABUNIT'
LEFT JOIN [dbo].[CommonCode] cc_ot
    ON cc_ot.[CodeId]       = sf.[OfficerTypeId]
   AND cc_ot.[CodeType]     = N'OfficerType'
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


