-- View: Generic employee list with display names from CommonCode and MotherOrg.
-- No WHERE clause; filtering (e.g. PostingStatus = Supernumerary) is done in the API.
-- RelieverId from EmployeeInfo; RelieverServiceId and RelieverPrefixName from reliever (EmployeeInfo self-join).
-- MotherOrgSortOrder from MotherOrg; RankSortOrder/CorpsSortOrder/TradeSortOrder from CommonCode. Order: MotherOrg, Rank, Corps, Trade.

CREATE OR ALTER VIEW [dbo].[vw_EmployeeList] AS
SELECT
    e.[EmployeeID],
    e.[ServiceId],
    e.FullNameEN,
    e.FullNameBN,
    e.OfficerType,
    e.[MemberType]               AS MemberTypeId,
    e.OrgId,
    e.[JoiningDate],
    e.[PostingStatus],
    e.[IsSendingNotesheetStatus],
    e.[SendingRemark],
    e.[SendingRemarkType],
    e.[InterPostingRemark],
    e.[InterPostingRemarkType],
    e.[RABID],
    e.[Rank]                    AS RankId,
    e.[Trade]                   AS TradeId,
    e.[RelieverId],
    pi.[JoiningDate]            AS JoiningDateInRAB,
    cc_prefix.[CodeValueEN]     AS PrefixName,
    cc_prefix.[CodeValueBN]     AS PrefixNameBN,
    cc_rank.[CodeValueEN]       AS RankName,
    cc_rank.[CodeValueBN]       AS RankNameBN,
    cc_corps.[CodeValueEN]      AS CorpsName,
    cc_corps.[CodeValueBN]      AS CorpsNameBN,
    cc_corps.[SortOrder]        AS CorpsSortOrder,
    cc_trade.[CodeValueEN]      AS TradeName,
    cc_trade.[CodeValueBN]      AS TradeNameBN,
    cc_trade.[SortOrder]        AS TradeSortOrder,
    mo.[OrgNameEN]              AS MotherUnitName,
    mo.[OrgNameBN]              AS MotherUnitNameBN,
    mo.[SortOrder]              AS MotherOrgSortOrder,
    mo.[LocationEN]             AS MotherOrgLocationName,
    mo.[LocationBN]             AS MotherOrgLocationNameBN,
    cc_rank.[SortOrder]         AS RankSortOrder,
    rel.[ServiceId]             AS RelieverServiceId,
    cc_rel_prefix.[CodeValueEN] AS RelieverPrefixName,
    cc_rel_prefix.[CodeValueBN] AS RelieverPrefixNameBN,
    psh.[RABUnit]               AS RABUnit,
    psh.[RABUnitBN]             AS RABUnitBN,
    e.[CreatedDate]
FROM [dbo].[EmployeeInfo] e
LEFT JOIN [dbo].[EmployeeInfo] rel
    ON rel.[EmployeeID] = e.[RelieverId]
LEFT JOIN [dbo].[CommonCode] cc_prefix
    ON cc_prefix.[CodeId] = e.[Prefix]
   AND cc_prefix.[CodeType] = N'Prefix'
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N'Trade'
LEFT JOIN [dbo].[CommonCode] cc_rel_prefix
    ON cc_rel_prefix.[CodeId] = rel.[Prefix]
   AND cc_rel_prefix.[CodeType] = N'Prefix'
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = e.[LastMotherUnit]
LEFT JOIN [dbo].[PersonalInfo] pi
    ON pi.[EmployeeID] = e.[EmployeeID]
OUTER APPLY (
    SELECT TOP (1)
        cu.[CodeValueEN] AS RABUnit,
        cu.[CodeValueBN] AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
       AND (cu.[CodeType] = N'RABUNIT' OR cu.[CodeType] = N'RabUnit')
    WHERE p.[EmployeeID] = e.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh;

GO
