-- View: Serving Member Filter
-- Extends vw_EmployeeServiceOverview with fields needed for filtering:
-- NID, NameBangla (Employee Own Permanent District, Wife Permanent Address District).
-- RAB Unit (RABUnitId, RABUnit) comes from base view: PreviousRABServiceInfo (IsCurrentlyActive=1) + CommonCode RABUNIT.
-- RAB Duration (RABServiceFrom, RABServiceTo) from same PreviousRABServiceInfo row (TOP 1 IsCurrentlyActive=1).
-- Used for filtered paginated list of presently serving members.
CREATE OR ALTER VIEW [dbo].[vw_ServingMemberFilter] AS
SELECT
    v.[EmployeeID],
    v.[ServiceId],
    v.[RABID],
    v.[PrefixId],
    v.[Prefix],
    v.[NameEnglish],
    v.[AppointmentId],
    v.[Appointment],
    v.[MemberTypeId],
    v.[MemberType],
    v.[MotherOrganizationId],
    v.[MotherOrganization],
    v.[ArmyRankId],
    v.[ArmyRank],
    v.[CorpsId],
    v.[Corps],
    v.[TradeId],
    v.[Trade],
    v.[TradeRemarks],
    v.[GenderId],
    v.[Gender],
    v.[DateOfCommission],
    v.[DateOfJoiningInServiceTraining],
    v.[MotherUnitId],
    v.[MotherUnit],
    v.[Location],
    v.[RABUnitId],
    v.[RABUnit],
    v.[RABWingCodeId],
    v.[RABBranchCodeId],
    v.[RABSubBranchCodeId],
    v.[RABSectionCodeId],
    v.[RABSubSectionCodeId],
    v.[OrganogramPlacementCodeId],
    v.[Status],
    v.[PostingStatus],
    v.[IsSendingNotesheetStatus],
    v.[InterPostingRemark],
    v.[InterPostingRemarkType],
    v.[JoiningDate],
    v.[PermanentDistrictType],
    v.[PermanentDistrictTypeName],
    e.[FullNameBN]                              AS NameBangla,
    p.[NID]                                    AS NID,
    p.[NidOld]                                  AS NIDOld,
    addr_wife.[DistrictType]                    AS WifePermanentDistrictType,
    cc_wife.[CodeValueEN]                       AS WifePermanentDistrictTypeName,
    cc_wife.[CodeValueBN]                       AS WifePermanentDistrictTypeNameBN,
    rab_curr.[ServiceFrom]                      AS RABServiceFrom,
    rab_curr.[ServiceTo]                        AS RABServiceTo,
    -- Sort-order values for ordering: Mother Org -> Rank -> Corps -> Trade
    mo.[SortOrder]                              AS MotherOrgSortOrder,
    rnk.[SortOrder]                             AS RankSortOrder,
    crp.[SortOrder]                             AS CorpsSortOrder,
    trd.[SortOrder]                             AS TradeSortOrder
FROM [dbo].[vw_EmployeeServiceOverview] v
INNER JOIN [dbo].[EmployeeInfo] e ON e.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[PersonalInfo] p ON p.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[MotherOrg] mo ON mo.[OrgId] = v.[MotherOrganizationId]
LEFT JOIN [dbo].[CommonCode] rnk ON rnk.[CodeId] = v.[ArmyRankId]
LEFT JOIN [dbo].[CommonCode] crp ON crp.[CodeId] = v.[CorpsId]
LEFT JOIN [dbo].[CommonCode] trd ON trd.[CodeId] = v.[TradeId]
OUTER APPLY (
    SELECT TOP 1 [ServiceFrom], [ServiceTo]
    FROM [dbo].[PreviousRABServiceInfo] pr
    WHERE pr.[EmployeeID] = v.[EmployeeID]
      AND pr.[IsCurrentlyActive] = 1
    ORDER BY pr.[PreviousRABServiceID] DESC
) rab_curr
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = v.[EmployeeID]
      AND [LocationType] IN (N'SpousePermanent', N'WifePermanent')
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_wife
LEFT JOIN [dbo].[CommonCode] cc_wife
    ON cc_wife.[CodeId] = addr_wife.[DistrictType]
   AND cc_wife.[CodeType] = N'District';

GO
