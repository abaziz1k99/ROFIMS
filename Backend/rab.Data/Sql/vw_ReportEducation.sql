-- View: Report C - Honors / higher education subjects.
-- One row per employee with one education record (latest by EducationId). Uses vw_EmployeeServiceOverview and EducationInfo + CommonCode.

CREATE OR ALTER VIEW [dbo].[vw_ReportEducation] AS
SELECT
    v.[EmployeeID],
    v.[MotherOrganization]     AS OrgName,
    v.[MotherOrganizationBN]   AS OrgNameBN,
    v.[ServiceId]               AS ServiceId,
    v.[ArmyRank]                AS Rank,
    v.[ArmyRankBN]              AS RankBN,
    v.[Corps]                   AS Corps,
    v.[CorpsBN]                 AS CorpsBN,
    v.[Trade]                   AS Trade,
    v.[TradeBN]                 AS TradeBN,
    v.[NameEnglish]             AS Name,
    v.[NameBN]                  AS NameBN,
    v.[RABUnit]                 AS PresentUnit,
    v.[RABUnitBN]               AS PresentUnitBN,
    cc_exam.[CodeValueEN]      AS HigherEducationQualification,
    cc_exam.[CodeValueBN]      AS HigherEducationQualificationBN,
    cc_subject.[CodeValueEN]   AS Subject,
    cc_subject.[CodeValueBN]   AS SubjectBN,
    v.[MotherOrganizationId]   AS OrgId,
    v.[ArmyRankId]             AS RankId,
    v.[TradeId]                AS TradeId,
    lastedu.[ExamNameId]       AS ExamNameId,
    lastedu.[SubjectNameId]    AS SubjectNameId
FROM [dbo].[vw_EmployeeServiceOverview] v
OUTER APPLY (
    SELECT TOP (1) e.[ExamName] AS ExamNameId, e.[SubjectName] AS SubjectNameId
    FROM [dbo].[EducationInfo] e
    WHERE e.[EmployeeId] = v.[EmployeeID]
    ORDER BY e.[EducationId] DESC
) lastedu
LEFT JOIN [dbo].[CommonCode] cc_exam
    ON cc_exam.[CodeId] = lastedu.[ExamNameId]
   AND cc_exam.[CodeType] = N'EducationQualification'
LEFT JOIN [dbo].[CommonCode] cc_subject
    ON cc_subject.[CodeId] = lastedu.[SubjectNameId]
   AND cc_subject.[CodeType] = N'EducationSubject';

GO
