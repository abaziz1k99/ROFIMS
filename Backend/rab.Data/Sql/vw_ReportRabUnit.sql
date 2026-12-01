-- View: Report - RAB Unit. One row per employee. Filter by CommonCodeId (RAB Unit).
-- Uses vw_EmployeeServiceOverview. FilterCodeId = RABUnitId.

CREATE OR ALTER VIEW [dbo].[vw_ReportRabUnit] AS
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
    v.[RABUnitId]              AS FilterCodeId
FROM [dbo].[vw_EmployeeServiceOverview] v;

GO
