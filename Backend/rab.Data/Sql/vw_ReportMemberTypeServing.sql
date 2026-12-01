-- View: Report - Member Type Serving (combined). One row per employee.
-- Cascaded filters: MemberTypeId (EmployeeType CommonCode) -> RABUnitId -> RABWingCodeId.
-- Additional filters: OrgId, RankId, JoiningInRab range, ServiceHistory range (current posting ServiceFrom).
-- ServiceFrom = start date of the currently-active PreviousRABServiceInfo row ("Date of Join in Present Unit").

CREATE OR ALTER VIEW [dbo].[vw_ReportMemberTypeServing] AS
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
    v.[JoiningDate]            AS JoiningInRab,
    psh.[ServiceFrom]          AS DateOfJoinInPresentUnit,
    CAST(NULL AS NVARCHAR(450)) AS Rmks,
    v.[MotherOrganizationId]   AS OrgId,
    v.[ArmyRankId]             AS RankId,
    v.[TradeId]                AS TradeId,
    v.[MemberTypeId]           AS MemberTypeId,
    v.[RABUnitId]              AS RabUnitId,
    v.[RABWingCodeId]          AS RabWingId,
    v.[PostingStatus]          AS PostingStatus
FROM [dbo].[vw_EmployeeServiceOverview] v
OUTER APPLY (
    SELECT TOP (1) p.[ServiceFrom]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[EmployeeID] = v.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh;

GO
