-- View: Report - Mother Org. One row per employee. Filter by CommonCodeId (Mother Org).
-- Uses vw_EmployeeServiceOverview. FilterCodeId = MotherOrganizationId for dropdown filter.

CREATE OR ALTER VIEW [dbo].[vw_ReportMotherOrg] AS
SELECT
    v.[EmployeeID],
    v.[MotherOrganization]     AS OrgName,
    v.[MotherOrganizationBN]   AS OrgNameBN,
    v.[ServiceId]              AS ServiceId,
    v.[ArmyRank]               AS Rank,
    v.[ArmyRankBN]             AS RankBN,
    v.[Corps]                  AS Corps,
    v.[CorpsBN]                AS CorpsBN,
    v.[Trade]                  AS Trade,
    v.[TradeBN]                AS TradeBN,
    v.[NameEnglish]            AS Name,
    v.[NameBN]                 AS NameBN,
    v.[RABUnit]                AS PresentUnit,
    v.[RABUnitBN]              AS PresentUnitBN,
    CAST(NULL AS NVARCHAR(450)) AS Rmks,
    v.[MotherOrganizationId]   AS OrgId,
    v.[ArmyRankId]             AS RankId,
    v.[TradeId]                AS TradeId,
    v.[MotherOrganizationId]   AS FilterCodeId,
    v.[MotherUnitId]           AS MotherUnitId
FROM [dbo].[vw_EmployeeServiceOverview] v;

GO
