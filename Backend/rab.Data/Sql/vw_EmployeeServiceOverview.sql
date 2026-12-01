-- View: Employee Service Overview
-- Consolidates Service ID, RAB ID, Name, Prefix, Appointment, Member Type, Mother Organization, Army Rank,
-- Corps, Trade, Trade remarks, Gender, Date of Commission, Date of Joining in Service/Training,
-- Mother Unit, Location (Mother Unit), RAB Unit (from Top 1 PreviousRABServiceInfo where IsCurrentlyActive = 1), Status, Joining Date,
-- Permanent Address district from EmployeeInfo, PersonalInfo, CommonCode, MotherOrg, AddressInfo.
--
-- MotherOrg hierarchy: Mother Org = ParentOrg IS NULL (top-level); Mother Unit = has ParentOrg (child subunit).

CREATE OR ALTER VIEW [dbo].[vw_EmployeeServiceOverview] AS
SELECT
    e.[EmployeeID],
    e.[ServiceId]                              AS ServiceId,
    e.[RABID]                                  AS RABID,
    e.[Prefix]                                 AS PrefixId,
    cc_prefix.[CodeValueEN]                    AS Prefix,
    cc_prefix.[CodeValueBN]                    AS PrefixBN,
    e.[FullNameEN]                             AS NameEnglish,
    e.[FullNameBN]                             AS NameBN,
    e.[Appointment]                            AS AppointmentId,
    cc_appointment.[CodeValueEN]               AS Appointment,
    cc_appointment.[CodeValueBN]               AS AppointmentBN,
    e.[MemberType]                             AS MemberTypeId,
    cc_membertype.[CodeValueEN]                AS MemberType,
    cc_membertype.[CodeValueBN]                AS MemberTypeBN,
    COALESCE(mo_mother_org.[OrgId], mo_unit.[OrgId]) AS MotherOrganizationId,
    COALESCE(mo_mother_org.[OrgNameEN], mo_unit.[OrgNameEN])  AS MotherOrganization,
    COALESCE(mo_mother_org.[OrgNameBN], mo_unit.[OrgNameBN])  AS MotherOrganizationBN,
    e.[Rank]                                   AS ArmyRankId,
    cc_rank.[CodeValueEN]                      AS ArmyRank,
    cc_rank.[CodeValueBN]                      AS ArmyRankBN,
    e.[Branch]                                 AS CorpsId,
    cc_corps.[CodeValueEN]                     AS Corps,
    cc_corps.[CodeValueBN]                     AS CorpsBN,
    e.[Trade]                                  AS TradeId,
    cc_trade.[CodeValueEN]                     AS Trade,
    cc_trade.[CodeValueBN]                     AS TradeBN,
    e.[TradeMark]                              AS TradeRemarks,
    e.[Gender]                                 AS GenderId,
    cc_gender.[CodeValueEN]                    AS Gender,
    cc_gender.[CodeValueBN]                    AS GenderBN,
    p.[CommissionDate]                         AS DateOfCommission,
    p.[JoiningDate]                            AS DateOfJoiningInServiceTraining,
    e.[LastMotherUnit]                         AS MotherUnitId,
    CASE WHEN mo_unit.[ParentOrg] IS NOT NULL THEN mo_unit.[OrgNameEN] ELSE NULL END AS MotherUnit,
    CASE WHEN mo_unit.[ParentOrg] IS NOT NULL THEN mo_unit.[OrgNameBN] ELSE NULL END AS MotherUnitBN,
    mo_unit.[LocationEN]                       AS Location,
    mo_unit.[LocationBN]                       AS LocationBN,
    psh.[RABUnitCodeId]                        AS RABUnitId,
    psh.[RABUnit]                              AS RABUnit,
    psh.[RABUnitBN]                            AS RABUnitBN,
    psh.[RABWingCodeId]                        AS RABWingCodeId,
    psh.[RABBranchCodeId]                      AS RABBranchCodeId,
    psh.[RABSubBranchCodeId]                   AS RABSubBranchCodeId,
    psh.[RABSectionCodeId]                     AS RABSectionCodeId,
    psh.[RABSubSectionCodeId]                  AS RABSubSectionCodeId,
    psh.[OrganogramPlacementCodeId]            AS OrganogramPlacementCodeId,
    e.[Status]                                 AS Status,
    e.[PostingStatus]                          AS PostingStatus,
    e.[IsSendingNotesheetStatus]               AS IsSendingNotesheetStatus,
    e.[InterPostingRemark]                     AS InterPostingRemark,
    e.[InterPostingRemarkType]                 AS InterPostingRemarkType,
    e.[JoiningDate]                            AS JoiningDate,
    addr_permanent.[DistrictType]              AS PermanentDistrictType,
    cc_district_permanent.[CodeValueEN]        AS PermanentDistrictTypeName,
    cc_district_permanent.[CodeValueBN]        AS PermanentDistrictTypeNameBN
FROM [dbo].[EmployeeInfo] e
LEFT JOIN [dbo].[PersonalInfo] p
    ON p.[EmployeeID] = e.[EmployeeID]
OUTER APPLY (
    SELECT TOP (1)
        p.[RABUnitCodeId],
        p.[RABWingCodeId],
        p.[RABBranchCodeId],
        p.[RABSubBranchCodeId],
        p.[RABSectionCodeId],
        p.[RABSubSectionCodeId],
        cu.[CodeValueEN] AS RABUnit,
        cu.[CodeValueBN] AS RABUnitBN,
        COALESCE(
            p.[RABSubSectionCodeId],
            p.[RABSectionCodeId],
            p.[RABSubBranchCodeId],
            p.[RABBranchCodeId],
            p.[RABWingCodeId],
            p.[RABUnitCodeId]
        ) AS OrganogramPlacementCodeId
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
       AND (cu.[CodeType] = N'RABUNIT' OR cu.[CodeType] = N'RabUnit')
    WHERE p.[EmployeeID] = e.[EmployeeID]
    -- Prefer the currently-active placement (present unit for serving members);
    -- otherwise fall back to the most-recent placement (last unit for ex-members),
    -- so the RAB Unit / present-unit resolves for everyone.
    ORDER BY p.[IsCurrentlyActive] DESC, p.[ServiceFrom] DESC, p.[PreviousRABServiceID] DESC
) psh
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = e.[EmployeeID]
      AND [LocationType] = N'Permanent'
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_permanent
LEFT JOIN [dbo].[CommonCode] cc_district_permanent
    ON cc_district_permanent.[CodeId] = addr_permanent.[DistrictType]
   AND cc_district_permanent.[CodeType] = N'District'
LEFT JOIN [dbo].[CommonCode] cc_prefix
    ON cc_prefix.[CodeId] = e.[Prefix]
   AND cc_prefix.[CodeType] = N'Prefix'
LEFT JOIN [dbo].[CommonCode] cc_appointment
    ON cc_appointment.[CodeId] = e.[Appointment]
   AND cc_appointment.[CodeType] = N'AppointmentCategory'
LEFT JOIN [dbo].[CommonCode] cc_membertype
    ON cc_membertype.[CodeId] = e.[MemberType]
   AND cc_membertype.[CodeType] = N'EmployeeType'
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N'Trade'
LEFT JOIN [dbo].[CommonCode] cc_gender
    ON cc_gender.[CodeId] = e.[Gender]
   AND cc_gender.[CodeType] = N'Gender'
LEFT JOIN [dbo].[MotherOrg] mo_unit
    ON mo_unit.[OrgId] = e.[LastMotherUnit]
LEFT JOIN [dbo].[MotherOrg] mo_mother_org
    ON mo_mother_org.[OrgId] = mo_unit.[ParentOrg]
   AND mo_unit.[ParentOrg] IS NOT NULL;

GO
