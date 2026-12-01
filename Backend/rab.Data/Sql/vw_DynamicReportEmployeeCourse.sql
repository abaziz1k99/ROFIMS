-- View: Dynamic Report Employee Course
-- One row per (employee × course). Backs the standalone Course report
-- ("given an employee identifier — RAB ID, Service ID, NID — show ALL
-- their courses") that lives under the new individual-reports page.
--
-- An employee with three CourseInfo rows appears three times, each row
-- carrying the SAME employee enrichment plus the course-specific columns
-- (CourseId, CourseName, CourseType, TrainingInstitute, Country, DateFrom,
-- DateTo, Result, Auth, Remarks).
--
-- Cardinality: ONE ROW PER COURSE. INNER JOIN against vw_DynamicSearchEmployee
-- (employee enrichment) + LEFT JOIN to CommonCode for course-side label
-- resolution + the same bilingual side-joins the base view uses for the
-- service-side coded fields. RowKey = "{EmployeeID}-{CourseId}" so the
-- frontend's lazy-load tracking stays stable.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportEmployeeCourse] AS
SELECT
    -- ── Course-specific row identity ───────────────────────────────────
    ci.[CourseId],
    ci.[EmployeeId]              AS EmployeeID,
    ci.[CourseType]              AS CourseTypeId,
    cc_ctype.[CodeValueEN]       AS CourseType,
    cc_ctype.[CodeValueBN]       AS CourseTypeBN,
    ci.[CourseName]              AS CourseNameId,
    cc_cname.[CodeValueEN]       AS CourseName,
    cc_cname.[CodeValueBN]       AS CourseNameBN,
    ci.[CourseNo],
    -- TrainingInstitute is its own table (not CommonCode). The FK
    -- column on CourseInfo is `TrainingInstitueName` (typo preserved
    -- from the source table) and references TrainingInstitute.TrainingInstituteId.
    ci.[TrainingInstitueName]    AS TrainingInstituteId,
    ti.[TrainingInstituteNameEN] AS TrainingInstitute,
    ti.[TrainingInstituteNameBN] AS TrainingInstituteBN,
    ci.[Country]                 AS CountryId,
    cc_country.[CodeValueEN]     AS Country,
    cc_country.[CodeValueBN]     AS CountryBN,
    ci.[Address]                 AS CourseAddress,
    ci.[DateFrom]                AS CourseDateFrom,
    ci.[DateTo]                  AS CourseDateTo,
    ci.[Result]                  AS CourseResult,
    ci.[Auth]                    AS CourseAuth,
    ci.[Remarks]                 AS CourseRemarks,

    -- ── Employee enrichment (mirrors vw_DynamicReportEmployeeBase) ─────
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

    -- ── Stable composite key ──────────────────────────────────────────
    CONCAT(ci.[EmployeeId], N'-', ci.[CourseId]) AS RowKey
FROM [dbo].[CourseInfo] ci
INNER JOIN [dbo].[vw_DynamicSearchEmployee] sf
    ON sf.[EmployeeID] = ci.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_cname
    ON cc_cname.[CodeId]   = ci.[CourseName]
   AND cc_cname.[CodeType] = N'CourseName'
LEFT JOIN [dbo].[CommonCode] cc_ctype
    ON cc_ctype.[CodeId]   = ci.[CourseType]
   AND cc_ctype.[CodeType] = N'CourseType'
LEFT JOIN [dbo].[TrainingInstitute] ti
    ON ti.[TrainingInstituteId] = ci.[TrainingInstitueName]
LEFT JOIN [dbo].[CommonCode] cc_country
    ON cc_country.[CodeId] = ci.[Country]
   AND cc_country.[CodeType] = N'Country'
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
   AND cc_ru_bn.[CodeType]  = N'RABUNIT';
GO
