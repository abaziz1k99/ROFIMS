-- View: Report A - Type of member / appointment / wing / battalion / mother organization.
-- One row per employee. Columns: Ser (row number added in API), Org Name, Service ID, Rank, Corps, Trade, Name, Present Unit, Joining Date, Rmks.
-- Uses vw_EmployeeServiceOverview.

CREATE OR ALTER VIEW [dbo].[vw_ReportMemberAppointment] AS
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
    v.[JoiningDate]             AS JoiningDate,
    CAST(NULL AS NVARCHAR(450)) AS Rmks,
    v.[MotherOrganizationId]    AS OrgId,
    v.[ArmyRankId]             AS RankId,
    v.[TradeId]                AS TradeId
FROM [dbo].[vw_EmployeeServiceOverview] v;

GO
