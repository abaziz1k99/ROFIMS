-- View: Report - Trade. One row per employee. Filter by CommonCodeId (Trade).
-- Uses vw_EmployeeServiceOverview; FilterCodeId = TradeId so the report filters by EmployeeInfo.Trade.

CREATE OR ALTER VIEW [dbo].[vw_ReportTrade] AS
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
    v.[CorpsId]                AS CorpsId,
    v.[TradeId]                AS FilterCodeId
FROM [dbo].[vw_EmployeeServiceOverview] v;

GO
