-- View: Report B - Service length, Batch/Course.
-- One row per employee with one course/batch (latest by CourseId). Uses vw_EmployeeServiceOverview and CourseInfo + CommonCode.

CREATE OR ALTER VIEW [dbo].[vw_ReportBatchCourse] AS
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
    cc_course.[CodeValueEN]    AS CourseBatch,
    cc_course.[CodeValueBN]    AS CourseBatchBN,
    CAST(NULL AS NVARCHAR(450)) AS Rmks,
    v.[MotherOrganizationId]    AS OrgId,
    v.[ArmyRankId]             AS RankId,
    v.[TradeId]                AS TradeId,
    lastcourse.[CourseNameId]   AS CourseNameId
FROM [dbo].[vw_EmployeeServiceOverview] v
OUTER APPLY (
    SELECT TOP (1) c.[CourseName] AS CourseNameId
    FROM [dbo].[CourseInfo] c
    WHERE c.[EmployeeId] = v.[EmployeeID]
    ORDER BY c.[CourseId] DESC
) lastcourse
LEFT JOIN [dbo].[CommonCode] cc_course
    ON cc_course.[CodeId] = lastcourse.[CourseNameId]
   AND cc_course.[CodeType] = N'CourseName';

GO
