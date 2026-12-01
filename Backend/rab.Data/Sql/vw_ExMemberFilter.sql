-- View: Ex-Member Filter
-- Extends vw_ExMemberServiceOverview with NID, NameBangla, Wife Permanent District, RAB duration.
-- RAB Unit and RAB Duration come from Top 1 PreviousRABServiceInfo ORDER BY ServiceFrom DESC.
-- Used for filtered paginated list of ex-members (PostingStatus = ExMember).
CREATE OR ALTER VIEW [dbo].[vw_ExMemberFilter] AS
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
    v.[Status],
    v.[PostingStatus],
    v.[JoiningDate],
    v.[PermanentDistrictType],
    v.[PermanentDistrictTypeName],
    e.[FullNameBN]                              AS NameBangla,
    p.[NID]                                    AS NID,
    addr_wife.[DistrictType]                    AS WifePermanentDistrictType,
    cc_wife.[CodeValueEN]                       AS WifePermanentDistrictTypeName,
    cc_wife.[CodeValueBN]                       AS WifePermanentDistrictTypeNameBN,
    rab_last.[ServiceFrom]                      AS RABServiceFrom,
    rab_last.[ServiceTo]                        AS RABServiceTo
FROM [dbo].[vw_ExMemberServiceOverview] v
INNER JOIN [dbo].[EmployeeInfo] e ON e.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[PersonalInfo] p ON p.[EmployeeID] = v.[EmployeeID]
OUTER APPLY (
    SELECT TOP 1 [ServiceFrom], [ServiceTo]
    FROM [dbo].[PreviousRABServiceInfo] pr
    WHERE pr.[EmployeeID] = v.[EmployeeID]
    ORDER BY pr.[ServiceFrom] DESC
) rab_last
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
