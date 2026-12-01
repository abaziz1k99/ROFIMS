-- View: Dynamic Report Employee Education
-- Per-(employee × education) counterpart to vw_DynamicReportEmployeeCourse.
-- Backs the standalone Education report under Individual Personnel Report
-- ("search by RAB ID / Service ID / NID → show ALL the member's education").
--
-- Cardinality: ONE ROW PER EDUCATION ROW. INNER JOIN against
-- vw_DynamicSearchEmployee for the employee enrichment + LEFT JOIN to
-- CommonCode for each FK on EducationInfo (institute name + institute
-- type + exam/degree + department + subject + result/grade) + the same
-- bilingual side-joins the base view uses for the service-side coded
-- fields. RowKey = "{EmployeeID}-{EducationId}" so the frontend's
-- lazy-load tracking stays stable.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportEmployeeEducation] AS
SELECT
    -- ── Education-specific row identity ────────────────────────────────
    e.[EducationId],
    e.[EmployeeId]               AS EmployeeID,

    e.[ExamName]                 AS ExamNameId,
    cc_exam.[CodeValueEN]        AS ExamName,
    cc_exam.[CodeValueBN]        AS ExamNameBN,

    e.[InstituteType]            AS InstituteTypeId,
    cc_insttype.[CodeValueEN]    AS InstituteType,
    cc_insttype.[CodeValueBN]    AS InstituteTypeBN,

    e.[InstituteName]            AS InstituteNameId,
    cc_institute.[CodeValueEN]   AS InstituteName,
    cc_institute.[CodeValueBN]   AS InstituteNameBN,

    e.[DepartmentName]           AS DepartmentNameId,
    cc_dept.[CodeValueEN]        AS DepartmentName,
    cc_dept.[CodeValueBN]        AS DepartmentNameBN,

    e.[SubjectName]              AS SubjectNameId,
    cc_subject.[CodeValueEN]     AS SubjectName,
    cc_subject.[CodeValueBN]     AS SubjectNameBN,

    e.[Grade]                    AS GradeId,
    cc_grade.[CodeValueEN]       AS Grade,
    cc_grade.[CodeValueBN]       AS GradeBN,

    e.[DateFrom]                 AS EducationDateFrom,
    e.[DateTo]                   AS EducationDateTo,
    e.[PassingYear]              AS PassingYear,
    e.[GradePoint]               AS GradePoint,
    e.[Remarks]                  AS EducationRemarks,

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
    CONCAT(e.[EmployeeId], N'-', e.[EducationId]) AS RowKey
FROM [dbo].[EducationInfo] e
INNER JOIN [dbo].[vw_DynamicSearchEmployee] sf
    ON sf.[EmployeeID] = e.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_exam
    ON cc_exam.[CodeId]      = e.[ExamName]
   AND cc_exam.[CodeType]    = N'EducationQualification'
LEFT JOIN [dbo].[CommonCode] cc_insttype
    ON cc_insttype.[CodeId]  = e.[InstituteType]
   AND cc_insttype.[CodeType]= N'EducationInstitutionType'
LEFT JOIN [dbo].[CommonCode] cc_institute
    ON cc_institute.[CodeId] = e.[InstituteName]
   AND cc_institute.[CodeType] = N'EducationInstitution'
LEFT JOIN [dbo].[CommonCode] cc_dept
    ON cc_dept.[CodeId]      = e.[DepartmentName]
   AND cc_dept.[CodeType]    = N'EducationalDepartment'
LEFT JOIN [dbo].[CommonCode] cc_subject
    ON cc_subject.[CodeId]   = e.[SubjectName]
   AND cc_subject.[CodeType] = N'EducationSubject'
LEFT JOIN [dbo].[CommonCode] cc_grade
    ON cc_grade.[CodeId]     = e.[Grade]
   AND cc_grade.[CodeType]   = N'EducationResult'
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
