-- View: Posted-Out Members Served Report
-- Backs the "List of posted out members served within a specific period in RAB"
-- report. One row per presently-serving member who HAS a posted-out record
-- (latest PermanentPostingMORecord) whose IsFinalPostedOut = 0 (filter applied
-- in the repository layer).
--
-- Columns:
--   ServiceId / Rank / Corps / Trade / Name       — from vw_EmployeeServiceOverview.
--   ServedFromDate                                  — ServiceFrom of the member's current
--                                                     active PreviousRABServiceInfo stint
--                                                     (the "Date of Joining in RAB" for the
--                                                     present serving record; drives the date
--                                                     filter and the client-side Duration).
--   PresentUnit / PresentUnitBN                     — current Wing/Battalion (RAB Unit of the
--                                                     active service stint).
--   PostedUnit / PostedUnitBN                       — target mother unit the member is posted
--                                                     out to (MotherOrg of PostingUnitId).
--   ContactNumber                                   — PersonalInfo.MobileNo.
--   PostingOrderDate                                — latest posting record's order date.
--   IsFinalPostedOut                                — latest posting record's flag (filter).
--
-- "Latest" PermanentPostingMORecord = highest Id per employee.
-- NOTE: ServedFromDate may carry an unknown day/month (placeholder) for some
-- legacy stints — formatting/duration is handled client-side.
CREATE OR ALTER VIEW [dbo].[vw_PostedOutServedReport] AS
SELECT
    v.[EmployeeID],
    v.[ServiceId]               AS ServiceId,
    v.[PrefixId]                AS PrefixId,
    v.[Prefix]                  AS Prefix,
    v.[PrefixBN]                AS PrefixBN,
    v.[ArmyRank]                AS Rank,
    v.[ArmyRankBN]              AS RankBN,
    v.[Corps]                   AS Corps,
    v.[CorpsBN]                 AS CorpsBN,
    v.[Trade]                   AS Trade,
    v.[TradeBN]                 AS TradeBN,
    v.[NameEnglish]             AS Name,
    v.[NameBN]                  AS NameBN,
    psh.[ServiceFrom]           AS ServedFromDate,
    v.[RABUnitId]               AS PresentUnitId,
    v.[RABUnit]                 AS PresentUnit,
    v.[RABUnitBN]               AS PresentUnitBN,
    po_unit.[OrgNameEN]         AS PostedUnit,
    po_unit.[OrgNameBN]         AS PostedUnitBN,
    pi.[MobileNo]               AS ContactNumber,
    po.[PostingOrderDate]       AS PostingOrderDate,
    po.[IsFinalPostedOut]       AS IsFinalPostedOut,
    CAST(NULL AS NVARCHAR(450)) AS Rmks,
    v.[PostingStatus]           AS PostingStatus,
    v.[MotherOrganizationId]    AS OrgId,
    v.[ArmyRankId]              AS RankId,
    mo_self.[SortOrder]         AS MotherOrgSortOrder,
    cc_rank.[SortOrder]         AS RankSortOrder,
    cc_corps.[SortOrder]        AS CorpsSortOrder,
    cc_trade.[SortOrder]        AS TradeSortOrder
FROM [dbo].[vw_EmployeeServiceOverview] v

-- Current active stint's ServiceFrom (drives the joining/duration column + date filter).
OUTER APPLY (
    SELECT TOP (1) p.[ServiceFrom]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[EmployeeID] = v.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh

-- Latest PermanentPostingMORecord for this member (the posted-out record).
OUTER APPLY (
    SELECT TOP (1) r.[Id], r.[PostingOrderDate], r.[PostingUnitId], r.[IsFinalPostedOut]
    FROM [dbo].[PermanentPostingMORecord] r
    WHERE r.[PostedOutEmployeeId] = v.[EmployeeID]
    ORDER BY r.[Id] DESC
) po

LEFT JOIN [dbo].[MotherOrg] po_unit
    ON po_unit.[OrgId] = po.[PostingUnitId]

-- Member's own Mother Org / Rank / Corps / Trade — for canonical report ordering.
LEFT JOIN [dbo].[MotherOrg] mo_self
    ON mo_self.[OrgId] = v.[MotherOrganizationId]
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = v.[ArmyRankId]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = v.[CorpsId]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = v.[TradeId]
   AND cc_trade.[CodeType] = N'Trade'

LEFT JOIN [dbo].[PersonalInfo] pi
    ON pi.[EmployeeID] = v.[EmployeeID];

GO
