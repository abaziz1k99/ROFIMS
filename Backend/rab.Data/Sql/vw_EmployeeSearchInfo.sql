USE [ROFIMS]
GO

/****** Object:  View [dbo].[vw_EmployeeSearchInfo]    Script Date: 6/21/2026 11:59:05 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER OFF
GO

-- View: Employee search result with display names for Rank, Corps, Trade, Mother Org, Member Type.
-- Used when searching by RAB ID or Service ID to show:
--   Row 1: NAME, RAB ID, SERVICE ID, RANK
--   Row 2: CORPS, TRADE, MOTHER ORG, MEMBER TYPE
-- Joins EmployeeInfo with CommonCode (MotherOrgRank, Corps, Trade, EmployeeType) and MotherOrg.
-- API can query this view (e.g. SearchByIdAsyn) to return display names for the UI.

ALTER   VIEW [dbo].[vw_EmployeeSearchInfo] AS
SELECT
    e.[EmployeeID],
    e.[JoiningDate]                            AS JoiningDate,
    e.[FullNameEN]                             AS FullNameEN,
    e.[FullNameBN]                             AS FullNameBN,
    e.[RABID]                                  AS RABID,
    e.[ServiceId]                              AS ServiceId,
    e.[Rank]                                   AS RankId,
    cc_rank.[CodeValueEN]                      AS Rank,
    cc_rank.[CodeValueBN]                      AS RankBN,
    e.[Branch]                                 AS BranchId,
    cc_corps.[CodeValueEN]                     AS Corps,
    cc_corps.[CodeValueBN]                     AS CorpsBN,
    e.[Trade]                                  AS TradeId,
    cc_trade.[CodeValueEN]                     AS Trade,
    cc_trade.[CodeValueBN]                     AS TradeBN,
    e.[LastMotherUnit]                         AS LastMotherUnitId,
    COALESCE(mo_mother_org.[OrgNameEN], mo_unit.[OrgNameEN]) AS MotherOrganization,
    e.[MemberType]                             AS MemberTypeId,
    cc_membertype.[CodeValueEN]                AS MemberType,
    cc_membertype.[CodeValueBN]                AS MemberTypeBN,
    e.[Appointment]                            AS AppointmentId,
    cc_appt.[CodeValueEN]                      AS Appointment,
    cc_appt.[CodeValueBN]                      AS AppointmentBN
FROM [dbo].[EmployeeInfo] e
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N'Trade'
LEFT JOIN [dbo].[CommonCode] cc_membertype
    ON cc_membertype.[CodeId] = e.[MemberType]
   AND cc_membertype.[CodeType] = N'EmployeeType'
LEFT JOIN [dbo].[CommonCode] cc_appt
    ON cc_appt.[CodeId] = e.[Appointment]
   AND cc_appt.[CodeType] = N'AppointmentCategory'
LEFT JOIN [dbo].[MotherOrg] mo_unit
    ON mo_unit.[OrgId] = e.[LastMotherUnit]
LEFT JOIN [dbo].[MotherOrg] mo_mother_org
    ON mo_mother_org.[OrgId] = mo_unit.[ParentOrg]
   AND mo_unit.[ParentOrg] IS NOT NULL;

GO


