/* New Joinee and Inter-posting Remark Routing
   Run after Deploy_PostingOrderSplitMerge.sql and before deploying the API/frontend.
   SSMS: select the ROFIMS database and execute this entire file (GO batches).
   Safe to rerun. No existing joined history/confidential entries are rewritten.
   Rebuild/restart the API after deployment. Test on a database copy first.
*/
/* New Joinee Remark Routing
   Run after Deploy_PostingOrderSplitMerge.sql and before deploying the API/frontend.
   SSMS: select the ROFIMS database and execute this entire file (GO batches).
   Safe to rerun. No existing joined history/confidential entries are rewritten.
   Rebuild/restart the API after deployment. Test on a database copy first.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.EmployeeInfo', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.EmployeeInfo ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemark') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemark') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
IF COL_LENGTH('dbo.PreviousRABServiceInfo', 'SourcePostingReceiveId') IS NULL
    ALTER TABLE dbo.PreviousRABServiceInfo ADD SourcePostingReceiveId INT NULL;
GO
IF COL_LENGTH('dbo.AdditionalRemarksInfo', 'SourcePostingReceiveId') IS NULL
    ALTER TABLE dbo.AdditionalRemarksInfo ADD SourcePostingReceiveId INT NULL;
GO
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo')
           AND name = 'Remarks' AND max_length <> -1 AND max_length < 4000)
    ALTER TABLE dbo.PreviousRABServiceInfo ALTER COLUMN Remarks NVARCHAR(2000) NULL;
GO
-- Freeze existing display values once. Historical classification is unknown: retain NULL type.
UPDATE d SET SendingRemark = e.SendingRemark, SendingRemarkCapturedAt = SYSDATETIMEOFFSET()
FROM dbo.DraftPostingDetail d JOIN dbo.EmployeeInfo e ON e.EmployeeID = d.EmployeeId
WHERE d.SendingRemarkCapturedAt IS NULL;
GO
UPDATE r SET SendingRemark = d.SendingRemark, SendingRemarkCapturedAt = d.SendingRemarkCapturedAt
FROM dbo.PostingReceive r
JOIN dbo.NoteSheetInfo ns ON ns.NoteSheetId = r.NoteSheetId AND ns.NoteSheetType = N'NewPosting'
JOIN dbo.DraftPostingDetail d ON d.Id = r.DraftPostingDetailId
    AND d.DraftPostingMasterId = ns.DraftPostingMasterId AND d.EmployeeId = r.EmployeeId
WHERE r.SendingRemarkCapturedAt IS NULL AND r.ReceiveStatus = N'Pending';
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_EmployeeInfo_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.EmployeeInfo'))
    ALTER TABLE dbo.EmployeeInfo WITH CHECK ADD CONSTRAINT CK_EmployeeInfo_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DraftPostingDetail_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.DraftPostingDetail'))
    ALTER TABLE dbo.DraftPostingDetail WITH CHECK ADD CONSTRAINT CK_DraftPostingDetail_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PostingReceive_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.PostingReceive'))
    ALTER TABLE dbo.PostingReceive WITH CHECK ADD CONSTRAINT CK_PostingReceive_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_SourcePostingReceive')
    ALTER TABLE dbo.PreviousRABServiceInfo WITH CHECK ADD CONSTRAINT FK_PreviousRABServiceInfo_SourcePostingReceive
        FOREIGN KEY (SourcePostingReceiveId) REFERENCES dbo.PostingReceive(Id);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'IX_PreviousRABServiceInfo_SourcePostingReceiveId')
    CREATE UNIQUE INDEX IX_PreviousRABServiceInfo_SourcePostingReceiveId ON dbo.PreviousRABServiceInfo(SourcePostingReceiveId)
        WHERE SourcePostingReceiveId IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_AdditionalRemarksInfo_SourcePostingReceive')
    ALTER TABLE dbo.AdditionalRemarksInfo WITH CHECK ADD CONSTRAINT FK_AdditionalRemarksInfo_SourcePostingReceive
        FOREIGN KEY (SourcePostingReceiveId) REFERENCES dbo.PostingReceive(Id);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.AdditionalRemarksInfo') AND name = 'IX_AdditionalRemarksInfo_SourcePostingReceiveId')
    CREATE UNIQUE INDEX IX_AdditionalRemarksInfo_SourcePostingReceiveId ON dbo.AdditionalRemarksInfo(SourcePostingReceiveId)
        WHERE SourcePostingReceiveId IS NOT NULL;
GO

/* Inter-posting remark routing. Additive and rerunnable.
   Requires the new-joinee remark-routing schema (PostingReceive snapshot/source IDs).
   Existing classifications remain NULL; no historical destination rows are created.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.EmployeeInfo', 'InterPostingRemarkType') IS NULL
    ALTER TABLE dbo.EmployeeInfo ADD InterPostingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemark') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkType') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
UPDATE d SET InterPostingRemark = e.InterPostingRemark, InterPostingRemarkCapturedAt = SYSDATETIMEOFFSET()
FROM dbo.DraftInterPostingDetail d JOIN dbo.EmployeeInfo e ON e.EmployeeID = d.EmployeeId
WHERE d.InterPostingRemarkCapturedAt IS NULL;
GO
UPDATE r SET SendingRemark = d.InterPostingRemark, SendingRemarkType = d.InterPostingRemarkType,
             SendingRemarkCapturedAt = d.InterPostingRemarkCapturedAt
FROM dbo.PostingReceive r
JOIN dbo.NoteSheetInfo ns ON ns.NoteSheetId = r.NoteSheetId AND ns.NoteSheetType = N'InterPosting'
JOIN dbo.DraftInterPostingDetail d ON d.Id = r.DraftPostingDetailId
    AND d.DraftInterPostingMasterId = ns.DraftPostingMasterId AND d.EmployeeId = r.EmployeeId
WHERE r.SendingRemarkCapturedAt IS NULL AND r.ReceiveStatus = N'Pending';
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_EmployeeInfo_InterPostingRemarkType' AND parent_object_id = OBJECT_ID('dbo.EmployeeInfo'))
    ALTER TABLE dbo.EmployeeInfo WITH CHECK ADD CONSTRAINT CK_EmployeeInfo_InterPostingRemarkType
        CHECK (InterPostingRemarkType IS NULL OR InterPostingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DraftInterPostingDetail_InterPostingRemarkType' AND parent_object_id = OBJECT_ID('dbo.DraftInterPostingDetail'))
    ALTER TABLE dbo.DraftInterPostingDetail WITH CHECK ADD CONSTRAINT CK_DraftInterPostingDetail_InterPostingRemarkType
        CHECK (InterPostingRemarkType IS NULL OR InterPostingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO

-- Definition: rab.Data/Sql/vw_EmployeeList.sql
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
GO

-- Definition: rab.Data/Sql/vw_EmployeeServiceOverview.sql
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
GO

-- Definition: rab.Data/Sql/vw_ServingMemberFilter.sql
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
GO

-- Definition: rab.Data/Sql/vw_DraftPostingWithEmployees.sql
-- View: DraftPostingMaster + DraftPostingDetail + vw_EmployeeList + CommonCode (TransferRabUnit)
-- Includes both EN and BN columns for bilingual support.
-- নিজ জেলা, স্পাউস জেলা & পূর্ববতী কর্মস্থল columns show the RAB unit name(s) covering that area (via RABUnitAOR).
-- AOR lookups use STRING_AGG to return ALL matching RAB units (comma-separated).
--
-- নিজ জেলা = Permanent address, স্পাউস জেলা = SpousePermanent/WifePermanent address
-- OPTIMIZATIONS over previous version:
--   1. Combined address OUTER APPLYs → 1 (AddressInfo scanned once per employee)
--   2. Combined AOR OUTER APPLYs → 1 (RABUnitAOR scanned once per employee)
--   3. Reuse vw_EmployeeList columns (SendingRemark, MotherUnitName) instead of redundant EmployeeInfo reads

CREATE OR ALTER VIEW [dbo].[vw_DraftPostingWithEmployees] AS
SELECT
    dm.[Id]                     AS DraftPostingMasterId,
    dm.[DraftPostingNo],
    dm.[DraftPostingDate],
    dm.[DraftPostingStatus],

    dd.[Id]                     AS DraftPostingDetailId,
    dd.[EmployeeId],
    dd.[TransferRabUnitId],
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    dd.[Remarks],
    dd.[SendingRemark],
        dd.[SendingRemarkType],

    el.[IsSendingNotesheetStatus],
    el.[ServiceId],
    el.[PrefixName],
    el.[PrefixNameBN],
    el.[FullNameEN],
    el.[FullNameBN],
    el.[RABID]                  AS RabID,
    el.[RankName],
    el.[RankNameBN],
    el.[CorpsName],
    el.[CorpsNameBN],
    el.[TradeName],
    el.[TradeNameBN],
    e_mo.[TradeMark]                AS TradeRemarks,
    spec_qual.QualNamesEN           AS SpecialQualifications,
    spec_qual.QualNamesBN           AS SpecialQualificationsBN,
    el.[MotherUnitName],
    el.[MotherUnitNameBN],
    el.[JoiningDateInRAB],
    el.[RankSortOrder],
    el.[MotherOrgSortOrder],

    -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
    CASE
        WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_all.OwnUnitsEN IS NOT NULL
            THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_all.OwnUnitsEN + ')'
        WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
        ELSE NULL
    END AS PermanentDistrictName,
    CASE
        WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_all.OwnUnitsBN IS NOT NULL
            THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_all.OwnUnitsBN + ')'
        WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
        ELSE NULL
    END AS PermanentDistrictNameBN,

    -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
    CASE
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_all.SpUnitsEN IS NOT NULL
            THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_all.SpUnitsEN + ')'
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
        ELSE NULL
    END AS SpousePermanentDistrictName,
    CASE
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_all.SpUnitsBN IS NOT NULL
            THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_all.SpUnitsBN + ')'
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
        ELSE NULL
    END AS SpousePermanentDistrictNameBN,

    -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
    aor_all.MoUnitsEN               AS MotherOrgLocationName,
    aor_all.MoUnitsBN               AS MotherOrgLocationNameBN,

    dm.[CreatedBy],
    dm.[CreatedDate]
FROM [dbo].[DraftPostingMaster] dm
INNER JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = dm.[Id]
INNER JOIN [dbo].[vw_EmployeeList] el
    ON el.[EmployeeID] = dd.[EmployeeId]

-- EmployeeInfo: only needed for TradeMark, SpecialQualifications, LastMotherUnitDistrictId
LEFT JOIN [dbo].[EmployeeInfo] e_mo
    ON e_mo.[EmployeeID] = dd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo_direct
    ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]

-- ── Addresses: Permanent + SpousePermanent ──
OUTER APPLY (
    SELECT
        MAX(CASE WHEN LocationType = N'Permanent' THEN DistrictType END) AS PermDistrictId,
        MAX(CASE WHEN LocationType = N'Permanent' THEN ThanaType    END) AS PermThanaId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN DistrictType END) AS SpDistrictId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN ThanaType    END) AS SpThanaId
    FROM (
        SELECT [LocationType], [DistrictType], [ThanaType],
               ROW_NUMBER() OVER (PARTITION BY [LocationType] ORDER BY [AddressId] DESC) AS rn
        FROM [dbo].[AddressInfo]
        WHERE [EmployeeID] = dd.[EmployeeId]
          AND [Active] = 1
          AND [LocationType] IN (N'Permanent', N'SpousePermanent', N'WifePermanent')
    ) t WHERE rn = 1
) addr

LEFT JOIN [dbo].[CommonCode] cc_perm
    ON cc_perm.[CodeId] = addr.[PermDistrictId] AND cc_perm.[CodeType] = N'District'
LEFT JOIN [dbo].[CommonCode] cc_sp_dist
    ON cc_sp_dist.[CodeId] = addr.[SpDistrictId] AND cc_sp_dist.[CodeType] = N'District'

-- ── AOR: single scan of RABUnitAOR instead of 3 separate lookups ──
OUTER APPLY (
    SELECT
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_en END, ', ') AS OwnUnitsEN,
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_bn END, ', ') AS OwnUnitsBN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_en END, ', ') AS SpUnitsEN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_bn END, ', ') AS SpUnitsBN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_en END, ', ') AS MoUnitsEN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_bn END, ', ') AS MoUnitsBN
    FROM (
        SELECT
            cc_u.[CodeValueEN] AS unit_en,
            COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS unit_bn,
            CASE WHEN (
                (addr.[PermThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[PermThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[PermThanaId] IS NULL AND addr.[PermDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[PermDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_own,
            CASE WHEN (
                (addr.[SpThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[SpThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[SpThanaId] IS NULL AND addr.[SpDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[SpDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_sp,
            CASE WHEN (
                COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
                AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) AS NVARCHAR(20)) + ',%'
            ) THEN 1 ELSE 0 END AS match_mo
        FROM [dbo].[RABUnitAOR] aor
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = aor.[RABUnitId]
           AND cc_u.[CodeType] = N'RabUnit'
        WHERE aor.[Status] = 1
    ) t
    WHERE match_own = 1 OR match_sp = 1 OR match_mo = 1
) aor_all

-- Special qualifications (comma-separated CommonCode ids → resolved names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N'SpecialQualification'
    WHERE LTRIM(RTRIM(sq.value)) <> ''
) spec_qual

-- Transfer RAB unit name + parent chain (PK lookups, already fast)
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = dd.[TransferRabUnitId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p1
    ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p2
    ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p3
    ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p4
    ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p5
    ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId];

GO
GO

-- Definition: rab.Data/Sql/sp_GetDraftPostingEmployees.sql
/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_GetDraftPostingEmployees
    Desc:   Returns draft posting employees with AOR lookups.
            Uses temp tables to split comma-separated DistrictIds/UpazilaIds
            from RABUnitAOR — indexed JOINs instead of LIKE pattern scans.
    Param:  @DraftPostingMasterId — filter by specific draft posting master
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE [dbo].[sp_GetDraftPostingEmployees]
    @DraftPostingMasterId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- ══ 1. Split AOR comma-separated IDs into indexed temp tables (ONCE) ══

    SELECT aor.[RABUnitId], d.DistrictId
    INTO #AOR_Districts
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS DistrictId
        FROM STRING_SPLIT(aor.[DistrictIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) d
    WHERE aor.[Status] = 1 AND d.DistrictId IS NOT NULL;

    SELECT aor.[RABUnitId], u.UpazilaId
    INTO #AOR_Upazilas
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS UpazilaId
        FROM STRING_SPLIT(aor.[UpazilaIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) u
    WHERE aor.[Status] = 1 AND u.UpazilaId IS NOT NULL;

    CREATE INDEX IX_AOR_D ON #AOR_Districts (DistrictId) INCLUDE (RABUnitId);
    CREATE INDEX IX_AOR_U ON #AOR_Upazilas (UpazilaId)  INCLUDE (RABUnitId);

    -- ══ 2. Main query ══

    SELECT
        dm.[Id]                     AS DraftPostingMasterId,
        dm.[DraftPostingNo],
        dm.[DraftPostingDate],
        dm.[DraftPostingStatus],

        dd.[Id]                     AS DraftPostingDetailId,
        dd.[EmployeeId],
        dd.[TransferRabUnitId],
        CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
        CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
        dd.[Remarks],
        dd.[SendingRemark],
        dd.[SendingRemarkType],

        el.[IsSendingNotesheetStatus],
        el.[ServiceId],
        el.[PrefixName],
        el.[PrefixNameBN],
        el.[FullNameEN],
        el.[FullNameBN],
        el.[RABID]                  AS RabID,
        el.[RankName],
        el.[RankNameBN],
        el.[CorpsName],
        el.[CorpsNameBN],
        el.[TradeName],
        el.[TradeNameBN],
        e_mo.[TradeMark]            AS TradeRemarks,
        spec_qual.QualNamesEN       AS SpecialQualifications,
        spec_qual.QualNamesBN       AS SpecialQualificationsBN,
        prof_qual.NamesEN           AS ProfessionalQualification,
        prof_qual.NamesBN           AS ProfessionalQualificationBN,
        gallantry.NamesEN           AS GallantryAwardsDecoration,
        gallantry.NamesBN           AS GallantryAwardsDecorationBN,
        el.[MotherUnitName],
        el.[MotherUnitNameBN],
        el.[JoiningDateInRAB],
        el.[RankSortOrder],
        el.[MotherOrgSortOrder],

        -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
        CASE
            WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_own.UnitNamesEN IS NOT NULL
                THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_own.UnitNamesEN + ')'
            WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
            ELSE NULL
        END AS PermanentDistrictName,
        CASE
            WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_own.UnitNamesBN IS NOT NULL
                THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_own.UnitNamesBN + ')'
            WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
            ELSE NULL
        END AS PermanentDistrictNameBN,

        -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
        CASE
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_sp.UnitNamesEN IS NOT NULL
                THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_sp.UnitNamesEN + ')'
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
            ELSE NULL
        END AS SpousePermanentDistrictName,
        CASE
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_sp.UnitNamesBN IS NOT NULL
                THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_sp.UnitNamesBN + ')'
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
            ELSE NULL
        END AS SpousePermanentDistrictNameBN,

        -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
        aor_mo.UnitNamesEN          AS MotherOrgLocationName,
        aor_mo.UnitNamesBN          AS MotherOrgLocationNameBN,

        -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg fallback),
        -- shown after the mother-unit name — same district the AOR lookup above resolves.
        -- Police members are the exception: no district is appended for them. The unit
        -- name itself is never altered — this only returns NULL so the UI has nothing
        -- to append after the comma.
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,

        dm.[CreatedBy],
        dm.[CreatedDate]

    FROM [dbo].[DraftPostingMaster] dm
    INNER JOIN [dbo].[DraftPostingDetail] dd
        ON dd.[DraftPostingMasterId] = dm.[Id]
    INNER JOIN [dbo].[vw_EmployeeList] el
        ON el.[EmployeeID] = dd.[EmployeeId]

    LEFT JOIN [dbo].[EmployeeInfo] e_mo
        ON e_mo.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[PersonalInfo] p
        ON p.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[MotherOrg] mo_direct
        ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]
    -- Root organisation of the mother unit (Army / Navy / Air Force / Police / …).
    -- Units sit one level under their root org, so this single hop is enough.
    LEFT JOIN [dbo].[MotherOrg] mo_root
        ON mo_root.[OrgId] = mo_direct.[ParentOrg]

    -- ── Addresses: Permanent + SpousePermanent ──
    OUTER APPLY (
        SELECT
            MAX(CASE WHEN LocationType = N'Permanent' THEN DistrictType END) AS PermDistrictId,
            MAX(CASE WHEN LocationType = N'Permanent' THEN ThanaType    END) AS PermThanaId,
            MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN DistrictType END) AS SpDistrictId,
            MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN ThanaType    END) AS SpThanaId
        FROM (
            SELECT [LocationType], [DistrictType], [ThanaType],
                   ROW_NUMBER() OVER (PARTITION BY [LocationType] ORDER BY [AddressId] DESC) AS rn
            FROM [dbo].[AddressInfo]
            WHERE [EmployeeID] = dd.[EmployeeId]
              AND [Active] = 1
              AND [LocationType] IN (N'Permanent', N'SpousePermanent', N'WifePermanent')
        ) t WHERE rn = 1
    ) addr

    LEFT JOIN [dbo].[CommonCode] cc_perm
        ON cc_perm.[CodeId] = addr.[PermDistrictId] AND cc_perm.[CodeType] = N'District'
    LEFT JOIN [dbo].[CommonCode] cc_sp_dist
        ON cc_sp_dist.[CodeId] = addr.[SpDistrictId] AND cc_sp_dist.[CodeType] = N'District'
    LEFT JOIN [dbo].[CommonCode] cc_mo_dist
        ON cc_mo_dist.[CodeId] = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
       AND cc_mo_dist.[CodeType] = N'District'

    -- ── AOR নিজ জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.PermThanaId
              AND addr.PermThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.PermDistrictId
              AND addr.PermDistrictId IS NOT NULL
              -- District is the FALLBACK: use it whenever the thana has no upazila-level
              -- AOR mapping (covers thana NULL and thana-set-but-unmapped alike).
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.PermThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_own

    -- ── AOR স্পাউস জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.SpThanaId
              AND addr.SpThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.SpDistrictId
              AND addr.SpDistrictId IS NOT NULL
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.SpThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_sp

    -- ── AOR পূর্ববতী কর্মস্থল: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
              AND COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_mo

    -- Special qualifications
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
            STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
        FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
        INNER JOIN [dbo].[CommonCode] cc_sq
            ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
           AND cc_sq.[CodeType] = N'SpecialQualification'
        WHERE LTRIM(RTRIM(sq.value)) <> ''
    ) spec_qual

    -- Professional qualifications (PersonalInfo, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
        INNER JOIN [dbo].[CommonCode] cc_pq
            ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
           AND cc_pq.[CodeType] = N'ProfessionalQualification'
        WHERE LTRIM(RTRIM(pq.value)) <> ''
    ) prof_qual

    -- Gallantry awards / decorations (PersonalInfo.Awards, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
        INNER JOIN [dbo].[CommonCode] cc_dec
            ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
           AND cc_dec.[CodeType] = N'Decoration'
        WHERE LTRIM(RTRIM(aw.value)) <> ''
    ) gallantry

    -- Transfer RAB unit name + parent chain
    LEFT JOIN [dbo].[CommonCode] cc_tu
        ON cc_tu.[CodeId] = dd.[TransferRabUnitId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p1
        ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p2
        ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p3
        ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p4
        ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p5
        ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId]

    -- RAB-equivalent rank, for ordering only: MotherOrgRank → RankEquivalent →
    -- EquivalentName CommonCode, whose SortOrder is the cross-org RAB seniority
    -- ladder. The mapping is maintained in Basic Setup → Rank Equivalent; members
    -- from different mother organisations therefore interleave by RAB seniority
    -- instead of by their own organisation's rank order.
    OUTER APPLY (
        SELECT TOP (1) re.[EquivalentNameID]
        FROM [dbo].[RankEquivalent] re
        WHERE re.[MotherOrgRankId] = el.[RankId]
        ORDER BY re.[SortOrder], re.[EquivalentNameID]
    ) rabrank
    LEFT JOIN [dbo].[CommonCode] cc_rabrank
        ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
       AND cc_rabrank.[CodeType] = N'EquivalentName'

    WHERE dm.[Id] = @DraftPostingMasterId
    -- Posting order: RAB-equivalent rank → mother-org rank → mother organisation →
    -- trade → service id (ASCENDING). Within one RAB-equivalent rank, members order
    -- by their own organisation's rank seniority (vw_EmployeeList.RankSortOrder, the
    -- MotherOrgRank CommonCode SortOrder). A rank with no equivalent mapping, a rank
    -- with no sort order, a member with no mother org and a member with no trade each
    -- sort LAST within their group rather than leading it (NULLs sort first in T-SQL).
    -- Draft-detail Id is the final tie-break so the order stays stable when two rows
    -- match on everything.
    -- ServiceId is a digit string, so it is cast to a number first — otherwise a
    -- lexical sort puts '10' before '2'. The raw string is kept as a fallback so any
    -- non-numeric id still orders deterministically.
    --
    -- Mother org groups by the ROOT organisation (Army / Navy / Police / …), NOT the
    -- leaf posting unit: mo_root is the parent of the member's LastMotherUnit, so every
    -- member of e.g. Police collapses to one sort key and then orders by service id.
    -- vw_EmployeeList.MotherOrgSortOrder is the LEAF unit's order and would scatter them
    -- across units (DMP, CMP, District Police …).
    ORDER BY CASE WHEN cc_rabrank.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             cc_rabrank.[SortOrder],
             CASE WHEN el.[RankSortOrder] IS NULL THEN 1 ELSE 0 END,
             el.[RankSortOrder],
             CASE WHEN mo_root.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             mo_root.[SortOrder],
             CASE WHEN el.[TradeName] IS NULL OR el.[TradeName] = N'' THEN 1 ELSE 0 END,
             el.[TradeName],
             TRY_CAST(el.[ServiceId] AS BIGINT),
             el.[ServiceId],
             dd.[Id];

    -- ══ 3. Cleanup ══
    DROP TABLE #AOR_Districts;
    DROP TABLE #AOR_Upazilas;
END
GO
GO

-- Definition: rab.Data/Sql/vw_DraftInterPostingWithEmployees.sql
-- View: DraftInterPostingMaster + DraftInterPostingDetail + vw_EmployeeList + CommonCode (TransferRabUnit)
-- Includes both EN and BN columns for bilingual support.
-- নিজ জেলা, স্পাউস জেলা & পূর্ববতী কর্মস্থল columns show the RAB unit name(s) covering that area (via RABUnitAOR).
-- AOR lookups use STRING_AGG to return ALL matching RAB units (comma-separated).
--
-- OPTIMIZATIONS (matching vw_DraftPostingWithEmployees):
--   1. Combined 3 address OUTER APPLYs → 1 (AddressInfo scanned once per employee, not 3×)
--   2. Combined 3 AOR OUTER APPLYs → 1 (RABUnitAOR scanned once per employee, not 3×)
--   3. Reuse vw_EmployeeList columns (SendingRemark, InterPostingRemark) instead of redundant EmployeeInfo reads

CREATE OR ALTER VIEW [dbo].[vw_DraftInterPostingWithEmployees] AS
SELECT
    dm.[Id]                     AS DraftInterPostingMasterId,
    dm.[DraftInterPostingNo],
    dm.[DraftInterPostingDate],
    dm.[DraftInterPostingStatus],

    dd.[Id]                     AS DraftInterPostingDetailId,
    dd.[EmployeeId],
    dd.[TransferRabUnitId],
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    dd.[Remarks],
    el.[SendingRemark],
    dd.[InterPostingRemark],
    dd.[InterPostingRemarkType],

    el.[IsSendingNotesheetStatus],
    el.[ServiceId],
    el.[PrefixName],
    el.[PrefixNameBN],
    el.[FullNameEN],
    el.[FullNameBN],
    el.[RABID]                  AS RabID,
    el.[RankName],
    el.[RankNameBN],
    el.[CorpsName],
    el.[CorpsNameBN],
    el.[TradeName],
    el.[TradeNameBN],
    e_mo.[TradeMark]                AS TradeRemarks,
    spec_qual.QualNamesEN           AS SpecialQualifications,
    spec_qual.QualNamesBN           AS SpecialQualificationsBN,
    el.[MotherUnitName],
    el.[MotherUnitNameBN],
    el.[JoiningDate]                AS JoiningDateInRAB,
    el.[RankSortOrder],
    el.[MotherOrgSortOrder],

    -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
    CASE
        WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_all.OwnUnitsEN IS NOT NULL
            THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_all.OwnUnitsEN + ')'
        WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
        ELSE NULL
    END AS PermanentDistrictName,
    CASE
        WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_all.OwnUnitsBN IS NOT NULL
            THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_all.OwnUnitsBN + ')'
        WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
        ELSE NULL
    END AS PermanentDistrictNameBN,

    -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
    CASE
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_all.SpUnitsEN IS NOT NULL
            THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_all.SpUnitsEN + ')'
        WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
        ELSE NULL
    END AS SpousePermanentDistrictName,
    CASE
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_all.SpUnitsBN IS NOT NULL
            THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_all.SpUnitsBN + ')'
        WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
        ELSE NULL
    END AS SpousePermanentDistrictNameBN,

    -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
    aor_all.MoUnitsEN               AS MotherOrgLocationName,
    aor_all.MoUnitsBN               AS MotherOrgLocationNameBN,

    -- Previous RAB service units (all records, comma-separated)
    prev_rab.UnitNamesEN        AS PreviousRabUnits,
    prev_rab.UnitNamesBN        AS PreviousRabUnitsBN,

    smf.[RABUnitId]             AS PresentRabUnitId,
    cc_pru.[CodeValueEN]        AS PresentRabUnitName,
    COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN]) AS PresentRabUnitNameBN,

    cc_prw.[CodeValueEN]        AS PresentRabWingName,
    COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN]) AS PresentRabWingNameBN,
    cc_prb.[CodeValueEN]        AS PresentRabBranchName,
    COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN]) AS PresentRabBranchNameBN,
    cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
    COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
    cc_prse.[CodeValueEN]       AS PresentRabSectionName,
    COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
    cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
    COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

    dm.[CreatedBy],
    dm.[CreatedDate]
FROM [dbo].[DraftInterPostingMaster] dm
INNER JOIN [dbo].[DraftInterPostingDetail] dd
    ON dd.[DraftInterPostingMasterId] = dm.[Id]
INNER JOIN [dbo].[vw_EmployeeList] el
    ON el.[EmployeeID] = dd.[EmployeeId]
LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
    ON smf.[EmployeeID] = dd.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_pru
    ON cc_pru.[CodeId] = smf.[RABUnitId]
LEFT JOIN [dbo].[CommonCode] cc_prw
    ON cc_prw.[CodeId] = smf.[RABWingCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prb
    ON cc_prb.[CodeId] = smf.[RABBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prsb
    ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prse
    ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prss
    ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

-- EmployeeInfo: only needed for TradeMark, SpecialQualifications, LastMotherUnitDistrictId
LEFT JOIN [dbo].[EmployeeInfo] e_mo
    ON e_mo.[EmployeeID] = dd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo_direct
    ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]

-- ── Addresses: single scan of AddressInfo instead of 3 separate lookups ──
OUTER APPLY (
    SELECT
        MAX(CASE WHEN LocationType = N'Permanent' THEN DistrictType END) AS PermDistrictId,
        MAX(CASE WHEN LocationType = N'Permanent' THEN ThanaType    END) AS PermThanaId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN DistrictType END) AS SpDistrictId,
        MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN ThanaType    END) AS SpThanaId
    FROM (
        SELECT [LocationType], [DistrictType], [ThanaType],
               ROW_NUMBER() OVER (PARTITION BY [LocationType] ORDER BY [AddressId] DESC) AS rn
        FROM [dbo].[AddressInfo]
        WHERE [EmployeeID] = dd.[EmployeeId]
          AND [Active] = 1
          AND [LocationType] IN (N'Permanent', N'SpousePermanent', N'WifePermanent')
    ) t WHERE rn = 1
) addr

LEFT JOIN [dbo].[CommonCode] cc_perm
    ON cc_perm.[CodeId] = addr.[PermDistrictId] AND cc_perm.[CodeType] = N'District'
LEFT JOIN [dbo].[CommonCode] cc_sp_dist
    ON cc_sp_dist.[CodeId] = addr.[SpDistrictId] AND cc_sp_dist.[CodeType] = N'District'

-- ── AOR: single scan of RABUnitAOR instead of 3 separate lookups ──
OUTER APPLY (
    SELECT
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_en END, ', ') AS OwnUnitsEN,
        STRING_AGG(CASE WHEN match_own = 1 THEN unit_bn END, ', ') AS OwnUnitsBN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_en END, ', ') AS SpUnitsEN,
        STRING_AGG(CASE WHEN match_sp  = 1 THEN unit_bn END, ', ') AS SpUnitsBN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_en END, ', ') AS MoUnitsEN,
        STRING_AGG(CASE WHEN match_mo  = 1 THEN unit_bn END, ', ') AS MoUnitsBN
    FROM (
        SELECT
            cc_u.[CodeValueEN] AS unit_en,
            COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS unit_bn,
            CASE WHEN (
                (addr.[PermThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[PermThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[PermThanaId] IS NULL AND addr.[PermDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[PermDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_own,
            CASE WHEN (
                (addr.[SpThanaId] IS NOT NULL AND ',' + aor.[UpazilaIds] + ',' LIKE '%,' + CAST(addr.[SpThanaId] AS NVARCHAR(20)) + ',%')
                OR (addr.[SpThanaId] IS NULL AND addr.[SpDistrictId] IS NOT NULL AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(addr.[SpDistrictId] AS NVARCHAR(20)) + ',%')
            ) THEN 1 ELSE 0 END AS match_sp,
            CASE WHEN (
                COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
                AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) AS NVARCHAR(20)) + ',%'
            ) THEN 1 ELSE 0 END AS match_mo
        FROM [dbo].[RABUnitAOR] aor
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = aor.[RABUnitId]
           AND cc_u.[CodeType] = N'RabUnit'
        WHERE aor.[Status] = 1
    ) t
    WHERE match_own = 1 OR match_sp = 1 OR match_mo = 1
) aor_all

-- Previous RAB service units (all records for the employee)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
        STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
    FROM [dbo].[PreviousRABServiceInfo] p
    INNER JOIN [dbo].[CommonCode] cc_u
        ON cc_u.[CodeId] = p.[RABUnitCodeId]
       AND (cc_u.[CodeType] = N'RABUNIT' OR cc_u.[CodeType] = N'RabUnit')
    WHERE p.[EmployeeID] = dd.[EmployeeId]
) prev_rab

-- Special qualifications (comma-separated CommonCode ids → resolved names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N'SpecialQualification'
    WHERE LTRIM(RTRIM(sq.value)) <> ''
) spec_qual

-- Transfer RAB unit name + parent chain (PK lookups, already fast)
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = dd.[TransferRabUnitId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p1
    ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p2
    ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p3
    ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p4
    ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p5
    ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId];

GO
GO

-- Definition: rab.Data/Sql/sp_GetDraftInterPostingEmployees.sql
/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_GetDraftInterPostingEmployees
    Desc:   Returns draft inter-posting employees with AOR lookups.
            Uses temp tables to split comma-separated DistrictIds/UpazilaIds
            from RABUnitAOR — indexed JOINs instead of LIKE pattern scans.
    Param:  @DraftInterPostingMasterId — filter by specific draft inter-posting master
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE [dbo].[sp_GetDraftInterPostingEmployees]
    @DraftInterPostingMasterId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- ══ 1. Split AOR comma-separated IDs into indexed temp tables (ONCE) ══

    SELECT aor.[RABUnitId], d.DistrictId
    INTO #AOR_Districts
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS DistrictId
        FROM STRING_SPLIT(aor.[DistrictIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) d
    WHERE aor.[Status] = 1 AND d.DistrictId IS NOT NULL;

    SELECT aor.[RABUnitId], u.UpazilaId
    INTO #AOR_Upazilas
    FROM [dbo].[RABUnitAOR] aor
    CROSS APPLY (
        SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT) AS UpazilaId
        FROM STRING_SPLIT(aor.[UpazilaIds], ',')
        WHERE LTRIM(RTRIM(value)) <> ''
    ) u
    WHERE aor.[Status] = 1 AND u.UpazilaId IS NOT NULL;

    CREATE INDEX IX_AOR_D ON #AOR_Districts (DistrictId) INCLUDE (RABUnitId);
    CREATE INDEX IX_AOR_U ON #AOR_Upazilas (UpazilaId)  INCLUDE (RABUnitId);

    -- ══ 2. Main query ══

    SELECT
        dm.[Id]                     AS DraftInterPostingMasterId,
        dm.[DraftInterPostingNo],
        dm.[DraftInterPostingDate],
        dm.[DraftInterPostingStatus],

        dd.[Id]                     AS DraftInterPostingDetailId,
        dd.[EmployeeId],
        dd.[TransferRabUnitId],
        CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
        CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
        dd.[Remarks],
        el.[SendingRemark],
        dd.[InterPostingRemark],
    dd.[InterPostingRemarkType],

        el.[IsSendingNotesheetStatus],
        el.[ServiceId],
        el.[PrefixName],
        el.[PrefixNameBN],
        el.[FullNameEN],
        el.[FullNameBN],
        el.[RABID]                  AS RabID,
        el.[RankName],
        el.[RankNameBN],
        el.[CorpsName],
        el.[CorpsNameBN],
        el.[TradeName],
        el.[TradeNameBN],
        e_mo.[TradeMark]                AS TradeRemarks,
        spec_qual.QualNamesEN           AS SpecialQualifications,
        spec_qual.QualNamesBN           AS SpecialQualificationsBN,
        prof_qual.NamesEN               AS ProfessionalQualification,
        prof_qual.NamesBN               AS ProfessionalQualificationBN,
        gallantry.NamesEN               AS GallantryAwardsDecoration,
        gallantry.NamesBN               AS GallantryAwardsDecorationBN,
        el.[MotherUnitName],
        el.[MotherUnitNameBN],
        el.[JoiningDate]                AS JoiningDateInRAB,
        el.[RankSortOrder],
        el.[MotherOrgSortOrder],

        -- নিজ জেলা (দায়িত্বপূর্ণ এলাকা): Permanent district + RAB unit names
        CASE
            WHEN cc_perm.[CodeValueEN] IS NOT NULL AND aor_own.UnitNamesEN IS NOT NULL
                THEN cc_perm.[CodeValueEN] + CHAR(10) + '(' + aor_own.UnitNamesEN + ')'
            WHEN cc_perm.[CodeValueEN] IS NOT NULL THEN cc_perm.[CodeValueEN]
            ELSE NULL
        END AS PermanentDistrictName,
        CASE
            WHEN cc_perm.[CodeValueBN] IS NOT NULL AND aor_own.UnitNamesBN IS NOT NULL
                THEN cc_perm.[CodeValueBN] + CHAR(10) + '(' + aor_own.UnitNamesBN + ')'
            WHEN cc_perm.[CodeValueBN] IS NOT NULL THEN cc_perm.[CodeValueBN]
            ELSE NULL
        END AS PermanentDistrictNameBN,

        -- স্পাউস জেলা (দায়িত্বপূর্ণ এলাকা): SpousePermanent district + RAB unit names
        CASE
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL AND aor_sp.UnitNamesEN IS NOT NULL
                THEN cc_sp_dist.[CodeValueEN] + CHAR(10) + '(' + aor_sp.UnitNamesEN + ')'
            WHEN cc_sp_dist.[CodeValueEN] IS NOT NULL THEN cc_sp_dist.[CodeValueEN]
            ELSE NULL
        END AS SpousePermanentDistrictName,
        CASE
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL AND aor_sp.UnitNamesBN IS NOT NULL
                THEN cc_sp_dist.[CodeValueBN] + CHAR(10) + '(' + aor_sp.UnitNamesBN + ')'
            WHEN cc_sp_dist.[CodeValueBN] IS NOT NULL THEN cc_sp_dist.[CodeValueBN]
            ELSE NULL
        END AS SpousePermanentDistrictNameBN,

        -- পূর্ববতী কর্মস্থল: RAB unit names from AOR lookup
        aor_mo.UnitNamesEN              AS MotherOrgLocationName,
        aor_mo.UnitNamesBN              AS MotherOrgLocationNameBN,

        -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg
        -- fallback) — shown after the mother-unit name, comma-separated. Police members
        -- are the exception: no district is appended for them. The unit name itself is
        -- never altered — this only returns NULL so the UI has nothing to append.
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
        CASE WHEN COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) = 'Police' THEN NULL
             ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,

        -- Previous RAB service units (flat comma list — legacy)
        prev_rab.UnitNamesEN        AS PreviousRabUnits,
        prev_rab.UnitNamesBN        AS PreviousRabUnitsBN,

        -- পূর্ববতী কর্মস্থল (inter posting) অংশ ২: the member's full RAB posting history
        -- from PreviousRABServiceInfo — deepest node of each posting, '/'-joined,
        -- oldest→present (ServiceFrom ascending, currently-active posting forced last).
        prev_rab.ChainEN            AS PrevRabServiceChain,
        prev_rab.ChainBN            AS PrevRabServiceChainBN,

        smf.[RABUnitId]             AS PresentRabUnitId,
        cc_pru.[CodeValueEN]        AS PresentRabUnitName,
        COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN]) AS PresentRabUnitNameBN,

        cc_prw.[CodeValueEN]        AS PresentRabWingName,
        COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN]) AS PresentRabWingNameBN,
        cc_prb.[CodeValueEN]        AS PresentRabBranchName,
        COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN]) AS PresentRabBranchNameBN,
        cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
        COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
        cc_prse.[CodeValueEN]       AS PresentRabSectionName,
        COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
        cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
        COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

        dm.[CreatedBy],
        dm.[CreatedDate]

    FROM [dbo].[DraftInterPostingMaster] dm
    INNER JOIN [dbo].[DraftInterPostingDetail] dd
        ON dd.[DraftInterPostingMasterId] = dm.[Id]
    INNER JOIN [dbo].[vw_EmployeeList] el
        ON el.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[PersonalInfo] p
        ON p.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
        ON smf.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[CommonCode] cc_pru
        ON cc_pru.[CodeId] = smf.[RABUnitId]
    LEFT JOIN [dbo].[CommonCode] cc_prw
        ON cc_prw.[CodeId] = smf.[RABWingCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prb
        ON cc_prb.[CodeId] = smf.[RABBranchCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prsb
        ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prse
        ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_prss
        ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

    LEFT JOIN [dbo].[EmployeeInfo] e_mo
        ON e_mo.[EmployeeID] = dd.[EmployeeId]
    LEFT JOIN [dbo].[MotherOrg] mo_direct
        ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]
    -- Root organisation of the mother unit (Army / Navy / Air Force / Police / …).
    -- Units sit one level under their root org, so this single hop is enough.
    LEFT JOIN [dbo].[MotherOrg] mo_root
        ON mo_root.[OrgId] = mo_direct.[ParentOrg]

    -- ── Addresses: Permanent + SpousePermanent ──
    OUTER APPLY (
        SELECT
            MAX(CASE WHEN LocationType = N'Permanent' THEN DistrictType END) AS PermDistrictId,
            MAX(CASE WHEN LocationType = N'Permanent' THEN ThanaType    END) AS PermThanaId,
            MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN DistrictType END) AS SpDistrictId,
            MAX(CASE WHEN LocationType IN (N'SpousePermanent', N'WifePermanent') THEN ThanaType    END) AS SpThanaId
        FROM (
            SELECT [LocationType], [DistrictType], [ThanaType],
                   ROW_NUMBER() OVER (PARTITION BY [LocationType] ORDER BY [AddressId] DESC) AS rn
            FROM [dbo].[AddressInfo]
            WHERE [EmployeeID] = dd.[EmployeeId]
              AND [Active] = 1
              AND [LocationType] IN (N'Permanent', N'SpousePermanent', N'WifePermanent')
        ) t WHERE rn = 1
    ) addr

    LEFT JOIN [dbo].[CommonCode] cc_perm
        ON cc_perm.[CodeId] = addr.[PermDistrictId] AND cc_perm.[CodeType] = N'District'
    LEFT JOIN [dbo].[CommonCode] cc_sp_dist
        ON cc_sp_dist.[CodeId] = addr.[SpDistrictId] AND cc_sp_dist.[CodeType] = N'District'
    LEFT JOIN [dbo].[CommonCode] cc_mo_dist
        ON cc_mo_dist.[CodeId] = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
       AND cc_mo_dist.[CodeType] = N'District'

    -- ── AOR নিজ জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.PermThanaId
              AND addr.PermThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.PermDistrictId
              AND addr.PermDistrictId IS NOT NULL
              -- District is the FALLBACK: use it whenever the thana has no upazila-level
              -- AOR mapping (covers thana NULL and thana-set-but-unmapped alike).
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.PermThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_own

    -- ── AOR স্পাউস জেলা: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Upazilas r
            WHERE r.UpazilaId = addr.SpThanaId
              AND addr.SpThanaId IS NOT NULL
            UNION
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = addr.SpDistrictId
              AND addr.SpDistrictId IS NOT NULL
              AND NOT EXISTS (SELECT 1 FROM #AOR_Upazilas u WHERE u.UpazilaId = addr.SpThanaId)
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_sp

    -- ── AOR পূর্ববতী কর্মস্থল: indexed JOIN via temp table ──
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
            STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
        FROM (
            SELECT DISTINCT r.RABUnitId
            FROM #AOR_Districts r
            WHERE r.DistrictId = COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId])
              AND COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
        ) matched
        INNER JOIN [dbo].[CommonCode] cc_u
            ON cc_u.[CodeId] = matched.RABUnitId
           AND cc_u.[CodeType] = N'RabUnit'
    ) aor_mo

    -- Previous RAB service units + chronological posting chain (deepest node each).
    -- UnitNames* = legacy flat comma list of battalion-level names.
    -- Chain*     = পূর্ববতী কর্মস্থল অংশ ২: deepest node of every posting, '/'-joined,
    --              ordered oldest→present (ServiceFrom asc; currently-active row last).
    OUTER APPLY (
        SELECT
            STRING_AGG(x.unitEN, ', ') AS UnitNamesEN,
            STRING_AGG(x.unitBN, ', ') AS UnitNamesBN,
            STRING_AGG(x.deepestEN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainEN,
            STRING_AGG(x.deepestBN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainBN
        FROM (
            SELECT
                p.[PreviousRABServiceID],
                p.[ServiceFrom],
                CASE WHEN p.[IsCurrentlyActive] = 1 THEN 1 ELSE 0 END AS sortActive,
                cc_u.[CodeValueEN] AS unitEN,
                COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS unitBN,
                -- Deepest filled level (SubSection → Unit), name resolved deepest-first.
                COALESCE(cc_ss.[CodeValueEN], cc_se.[CodeValueEN], cc_sb.[CodeValueEN], cc_br.[CodeValueEN], cc_wg.[CodeValueEN], cc_u.[CodeValueEN]) AS deepestEN,
                COALESCE(cc_ss.[CodeValueBN], cc_ss.[CodeValueEN], cc_se.[CodeValueBN], cc_se.[CodeValueEN], cc_sb.[CodeValueBN], cc_sb.[CodeValueEN], cc_br.[CodeValueBN], cc_br.[CodeValueEN], cc_wg.[CodeValueBN], cc_wg.[CodeValueEN], cc_u.[CodeValueBN], cc_u.[CodeValueEN]) AS deepestBN
            FROM [dbo].[PreviousRABServiceInfo] p
            LEFT JOIN [dbo].[CommonCode] cc_u
                ON cc_u.[CodeId] = p.[RABUnitCodeId]
               AND (cc_u.[CodeType] = N'RABUNIT' OR cc_u.[CodeType] = N'RabUnit')
            LEFT JOIN [dbo].[CommonCode] cc_wg
                ON cc_wg.[CodeId] = p.[RABWingCodeId]       AND cc_wg.[CodeType] = N'RabWing'
            LEFT JOIN [dbo].[CommonCode] cc_br
                ON cc_br.[CodeId] = p.[RABBranchCodeId]     AND cc_br.[CodeType] = N'RabBranch'
            LEFT JOIN [dbo].[CommonCode] cc_sb
                ON cc_sb.[CodeId] = p.[RABSubBranchCodeId]  AND cc_sb.[CodeType] = N'RabSubBranch'
            LEFT JOIN [dbo].[CommonCode] cc_se
                ON cc_se.[CodeId] = p.[RABSectionCodeId]    AND cc_se.[CodeType] = N'RabSection'
            LEFT JOIN [dbo].[CommonCode] cc_ss
                ON cc_ss.[CodeId] = p.[RABSubSectionCodeId] AND cc_ss.[CodeType] = N'RabSubSection'
            WHERE p.[EmployeeID] = dd.[EmployeeId]
        ) x
    ) prev_rab

    -- Special qualifications
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
            STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
        FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
        INNER JOIN [dbo].[CommonCode] cc_sq
            ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
           AND cc_sq.[CodeType] = N'SpecialQualification'
        WHERE LTRIM(RTRIM(sq.value)) <> ''
    ) spec_qual

    -- Professional qualifications (PersonalInfo, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
        INNER JOIN [dbo].[CommonCode] cc_pq
            ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
           AND cc_pq.[CodeType] = N'ProfessionalQualification'
        WHERE LTRIM(RTRIM(pq.value)) <> ''
    ) prof_qual

    -- Gallantry awards / decorations (PersonalInfo.Awards, comma-separated CommonCode ids)
    OUTER APPLY (
        SELECT
            STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
            STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
        FROM STRING_SPLIT(CAST(ISNULL(p.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
        INNER JOIN [dbo].[CommonCode] cc_dec
            ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
           AND cc_dec.[CodeType] = N'Decoration'
        WHERE LTRIM(RTRIM(aw.value)) <> ''
    ) gallantry

    -- Transfer RAB unit name + parent chain
    LEFT JOIN [dbo].[CommonCode] cc_tu
        ON cc_tu.[CodeId] = dd.[TransferRabUnitId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p1
        ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p2
        ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p3
        ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p4
        ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] cc_tu_p5
        ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId]

    -- RAB-equivalent rank, for ordering only: MotherOrgRank → RankEquivalent →
    -- EquivalentName CommonCode, whose SortOrder is the cross-org RAB seniority
    -- ladder. The mapping is maintained in Basic Setup → Rank Equivalent; members
    -- from different mother organisations therefore interleave by RAB seniority
    -- instead of by their own organisation's rank order.
    OUTER APPLY (
        SELECT TOP (1) re.[EquivalentNameID]
        FROM [dbo].[RankEquivalent] re
        WHERE re.[MotherOrgRankId] = el.[RankId]
        ORDER BY re.[SortOrder], re.[EquivalentNameID]
    ) rabrank
    LEFT JOIN [dbo].[CommonCode] cc_rabrank
        ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
       AND cc_rabrank.[CodeType] = N'EquivalentName'

    WHERE dm.[Id] = @DraftInterPostingMasterId
    -- Inter posting order: RAB-equivalent rank → mother-org rank → mother organisation →
    -- trade → service id (ASCENDING). Within one RAB-equivalent rank, members order
    -- by their own organisation's rank seniority (vw_EmployeeList.RankSortOrder, the
    -- MotherOrgRank CommonCode SortOrder). A rank with no equivalent mapping, a rank
    -- with no sort order, a member with no mother org and a member with no trade each
    -- sort LAST within their group rather than leading it (NULLs sort first in T-SQL).
    -- Draft-detail Id is the final tie-break so the order stays stable when two rows
    -- match on everything.
    -- ServiceId is a digit string, so it is cast to a number first — otherwise a
    -- lexical sort puts '10' before '2'. The raw string is kept as a fallback so any
    -- non-numeric id still orders deterministically.
    --
    -- Mother org groups by the ROOT organisation (Army / Navy / Police / …), NOT the
    -- leaf posting unit: mo_root is the parent of the member's LastMotherUnit, so every
    -- member of e.g. Police collapses to one sort key and then orders by service id.
    -- vw_EmployeeList.MotherOrgSortOrder is the LEAF unit's order and would scatter them
    -- across units (DMP, CMP, District Police …).
    ORDER BY CASE WHEN cc_rabrank.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             cc_rabrank.[SortOrder],
             CASE WHEN el.[RankSortOrder] IS NULL THEN 1 ELSE 0 END,
             el.[RankSortOrder],
             CASE WHEN mo_root.[SortOrder] IS NULL THEN 1 ELSE 0 END,
             mo_root.[SortOrder],
             CASE WHEN el.[TradeName] IS NULL OR el.[TradeName] = N'' THEN 1 ELSE 0 END,
             el.[TradeName],
             TRY_CAST(el.[ServiceId] AS BIGINT),
             el.[ServiceId],
             dd.[Id];

    -- ══ 3. Cleanup ══
    DROP TABLE #AOR_Districts;
    DROP TABLE #AOR_Upazilas;
END
GO
GO

-- Definition: rab.Data/Sql/vw_PostingOrderWithEmployees.sql
-- View: PostingOrderMaster + PostingOrderDetail + NoteSheetInfo + DraftPostingDetail/DraftInterPostingDetail + vw_EmployeeList
-- Provides all data needed for Posting Order preview/export in a single query.
-- Includes EN/BN columns, districts (via AddressInfo), transfer unit (via DraftPostingDetail or DraftInterPostingDetail).
-- PreviousRabUnits uses STRING_AGG from PreviousRABServiceInfo.
-- Run in SSMS after vw_EmployeeList.sql and vw_DraftPostingWithEmployees.sql

CREATE OR ALTER VIEW [dbo].[vw_PostingOrderWithEmployees] AS
SELECT
    -- ── Master ──────────────────────────────────────────────
    pm.[Id]                     AS PostingOrderMasterId,
    pm.[PostingOrderNo],
    pm.[PostingOrderDate],
    pm.[PostingType],
    pm.[NoteSheetId],
    pm.[RefPostingOrderMasterId],
    pm.[ReferenceNumber],
    pm.[Subject],
    pm.[MainText],
    pm.[SubText],
    pm.[TextType],
    pm.[FilesReferences],
    pm.[Status],
    pm.[Remarks]                AS MasterRemarks,
    pm.[FooterText],
    pm.[CreatedBy],
    pm.[CreatedDate],

    -- ── NoteSheet info ──────────────────────────────────────
    ns.[NoteSheetNo],
    ns.[TextType]               AS NsTextType,
    ns.[DraftPostingMasterId],

    -- ── Detail ──────────────────────────────────────────────
    pd.[Id]                     AS PostingOrderDetailId,
    pd.[EmployeeId],
    pd.[Remarks]                AS DetailRemarks,

    -- ── NoteSheet remarks (from DraftPostingDetail or DraftInterPostingDetail) ─────────
    COALESCE(dd.[Remarks], did.[Remarks]) AS NoteSheetRemarks,
    did.[InterPostingRemark],
    did.[InterPostingRemarkType],
    CASE WHEN ns.[NoteSheetType] = N'NewPosting' THEN dd.[SendingRemark] ELSE e_mo.[SendingRemark] END AS SendingRemark,
    CASE WHEN ns.[NoteSheetType] = N'NewPosting' THEN dd.[SendingRemarkType] END AS SendingRemarkType,

    -- ── Transfer unit (from DraftPostingDetail or DraftInterPostingDetail) ─────────────
    COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId]) AS TransferRabUnitId,
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,

    -- ── Employee info (from vw_EmployeeList) ────────────────
    el.[ServiceId],
    el.[PrefixName],
    el.[PrefixNameBN],
    el.[FullNameEN],
    el.[FullNameBN],
    el.[RABID]                  AS RabID,
    el.[RankName],
    el.[RankNameBN],
    el.[CorpsName],
    el.[CorpsNameBN],
    el.[TradeName],
    el.[TradeNameBN],
    e_mo.[TradeMark]                AS TradeRemarks,
    spec_qual.QualNamesEN           AS SpecialQualifications,
    spec_qual.QualNamesBN           AS SpecialQualificationsBN,
    prof_qual.NamesEN               AS ProfessionalQualification,
    prof_qual.NamesBN               AS ProfessionalQualificationBN,
    gallantry.NamesEN               AS GallantryAwardsDecoration,
    gallantry.NamesBN               AS GallantryAwardsDecorationBN,
    el.[MotherUnitName],
    el.[MotherUnitNameBN],
    el.[JoiningDateInRAB],
    el.[RankSortOrder],
    el.[MotherOrgSortOrder],

    -- ── Own permanent district ──────────────────────────────
    cc_perm.[CodeValueEN]       AS PermanentDistrictName,
    cc_perm.[CodeValueBN]       AS PermanentDistrictNameBN,

    -- ── Spouse permanent district ───────────────────────────
    cc_sp_dist.[CodeValueEN]    AS SpousePermanentDistrictName,
    cc_sp_dist.[CodeValueBN]    AS SpousePermanentDistrictNameBN,

    -- ── Mother org location: RAB unit names from AOR lookup ─
    aor_mo.UnitNamesEN              AS MotherOrgLocationName,
    aor_mo.UnitNamesBN              AS MotherOrgLocationNameBN,

    -- Mother org name (previous workplace org)
    mo_direct.[OrgNameEN]           AS PreviousMotherOrgName,
    COALESCE(mo_direct.[OrgNameBN], mo_direct.[OrgNameEN]) AS PreviousMotherOrgNameBN,

    -- ── Previous RAB service units (all records, comma-separated) ──
    prev_rab.UnitNamesEN        AS PreviousRabUnits,
    prev_rab.UnitNamesBN        AS PreviousRabUnitsBN,

    smf.[RABUnitId]             AS PresentRabUnitId,
    cc_pru.[CodeValueEN]        AS PresentRabUnitName,
    COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN]) AS PresentRabUnitNameBN,

    cc_prw.[CodeValueEN]        AS PresentRabWingName,
    COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN]) AS PresentRabWingNameBN,
    cc_prb.[CodeValueEN]        AS PresentRabBranchName,
    COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN]) AS PresentRabBranchNameBN,
    cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
    COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
    cc_prse.[CodeValueEN]       AS PresentRabSectionName,
    COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
    cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
    COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

    -- ── Posting receive status ────────────────────────────
    pr.[ReceiveStatus]

FROM [dbo].[PostingOrderMaster] pm
INNER JOIN [dbo].[PostingOrderDetail] pd
    ON pd.[PostingOrderMasterId] = pm.[Id]
   AND pd.[IsDeleted] = 0

-- NoteSheet → DraftPostingMasterId
-- Split / merge: join the member's SOURCE notesheet (detail row), falling back to the
-- order's primary notesheet for rows written before PostingOrderDetail.NoteSheetId existed.
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = COALESCE(pd.[NoteSheetId], pm.[NoteSheetId])

-- DraftPostingDetail (for TransferRabUnitId when PostingType = NewPosting) — match by DraftPostingMasterId + EmployeeId
LEFT JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'NewPosting'
   AND dd.[EmployeeId] = pd.[EmployeeId]

-- DraftInterPostingDetail (for TransferRabUnitId when PostingType = InterPosting) — match by DraftInterPostingMasterId + EmployeeId
LEFT JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'InterPosting'
   AND did.[EmployeeId] = pd.[EmployeeId]

-- PostingReceive status (Pending / Received)
LEFT JOIN [dbo].[PostingReceive] pr
    ON pr.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND pr.[EmployeeId] = pd.[EmployeeId]

-- Employee info
INNER JOIN [dbo].[vw_EmployeeList] el
    ON el.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
    ON smf.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_pru
    ON cc_pru.[CodeId] = smf.[RABUnitId]
LEFT JOIN [dbo].[CommonCode] cc_prw
    ON cc_prw.[CodeId] = smf.[RABWingCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prb
    ON cc_prb.[CodeId] = smf.[RABBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prsb
    ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prse
    ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prss
    ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

-- District name from EmployeeInfo.LastMotherUnitDistrictId (primary source for previous workplace)
LEFT JOIN [dbo].[EmployeeInfo] e_mo
    ON e_mo.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[PersonalInfo] pinfo
    ON pinfo.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo_direct
    ON mo_direct.[OrgId] = e_mo.[LastMotherUnit]
-- RAB units covering previous workplace district (prefer LastMotherUnitDistrictId, fallback to MotherOrg.DistrictId)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
        STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
    FROM [dbo].[RABUnitAOR] aor
    INNER JOIN [dbo].[CommonCode] cc_u
        ON cc_u.[CodeId] = aor.[RABUnitId]
       AND cc_u.[CodeType] = N'RabUnit'
    WHERE aor.[Status] = 1
      AND COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
      AND ',' + aor.[DistrictIds] + ',' LIKE '%,' + CAST(COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) AS NVARCHAR(20)) + ',%'
) aor_mo

-- Special qualifications (comma-separated CommonCode ids → resolved names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N'SpecialQualification'
    WHERE LTRIM(RTRIM(sq.value)) <> ''
) spec_qual

-- Professional qualifications (PersonalInfo, comma-separated CommonCode ids → names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pinfo.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
    INNER JOIN [dbo].[CommonCode] cc_pq
        ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
       AND cc_pq.[CodeType] = N'ProfessionalQualification'
    WHERE LTRIM(RTRIM(pq.value)) <> ''
) prof_qual

-- Gallantry awards / decorations (PersonalInfo.Awards, comma-separated CommonCode ids → names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pinfo.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
    INNER JOIN [dbo].[CommonCode] cc_dec
        ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
       AND cc_dec.[CodeType] = N'Decoration'
    WHERE LTRIM(RTRIM(aw.value)) <> ''
) gallantry

-- Transfer RAB unit name + parent chain (up to 6 levels: Unit → Wing → Branch → Sub-Branch → Section → Sub-Section)
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId])
LEFT JOIN [dbo].[CommonCode] cc_tu_p1
    ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p2
    ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p3
    ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p4
    ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p5
    ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId]

-- ── Address lookups ─────────────────────────────────────────

-- Own permanent district
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = pd.[EmployeeId]
      AND [LocationType] = N'Permanent'
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_perm
LEFT JOIN [dbo].[CommonCode] cc_perm
    ON cc_perm.[CodeId] = addr_perm.[DistrictType]
   AND cc_perm.[CodeType] = N'District'

-- Spouse permanent address
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = pd.[EmployeeId]
      AND [LocationType] IN (N'SpousePermanent', N'WifePermanent')
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_sp
LEFT JOIN [dbo].[CommonCode] cc_sp_dist
    ON cc_sp_dist.[CodeId] = addr_sp.[DistrictType]
   AND cc_sp_dist.[CodeType] = N'District'

-- Previous RAB service units (all records for the employee)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_u.[CodeValueEN], ', ') AS UnitNamesEN,
        STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), ', ') AS UnitNamesBN
    FROM [dbo].[PreviousRABServiceInfo] p
    INNER JOIN [dbo].[CommonCode] cc_u
        ON cc_u.[CodeId] = p.[RABUnitCodeId]
       AND (cc_u.[CodeType] = N'RABUNIT' OR cc_u.[CodeType] = N'RabUnit')
    WHERE p.[EmployeeID] = pd.[EmployeeId]
) prev_rab

WHERE pm.[IsDeleted] = 0;

GO
GO

-- Definition: rab.Data/Sql/vw_NewPostingOrderWithEmployees.sql
-- Optimized view for posting-order-preview page.
-- FLATTENED: No nested views (vw_EmployeeList, vw_ServingMemberFilter eliminated).
-- Each base table (EmployeeInfo, PersonalInfo, MotherOrg, PreviousRABServiceInfo, AddressInfo) is joined exactly ONCE.
-- Includes approval columns directly from PostingOrderMaster.

CREATE OR ALTER VIEW [dbo].[vw_NewPostingOrderWithEmployees] AS
SELECT
    -- ── Master ──────────────────────────────────────────────
    pm.[Id]                     AS PostingOrderMasterId,
    pm.[PostingOrderNo],
    pm.[PostingOrderDate],
    pm.[PostingType],
    pm.[NoteSheetId],
    pm.[RefPostingOrderMasterId],
    pm.[ReferenceNumber],
    pm.[Subject],
    pm.[MainText],
    pm.[SubText],
    pm.[TextType],
    pm.[FilesReferences],
    pm.[Status],
    pm.[Remarks]                AS MasterRemarks,
    pm.[FooterText],
    pm.[CreatedBy],
    pm.[CreatedDate],

    -- ── Approval ────────────────────────────────────────────
    pm.[ApprovalEmployeeId],
    pm.[ApprovalStatus],
    pm.[ApprovalNote],
    pm.[CancelReason],
    pm.[ApprovalDate],

    -- ── NoteSheet info ──────────────────────────────────────
    ns.[NoteSheetNo],
    ns.[TextType]               AS NsTextType,
    ns.[DraftPostingMasterId],

    -- ── Detail ──────────────────────────────────────────────
    pd.[Id]                     AS PostingOrderDetailId,
    pd.[EmployeeId],
    pd.[Remarks]                AS DetailRemarks,

    -- ── NoteSheet remarks ───────────────────────────────────
    COALESCE(dd.[Remarks], did.[Remarks]) AS NoteSheetRemarks,
    CASE WHEN ns.[NoteSheetType] = N'NewPosting' THEN dd.[SendingRemark] ELSE e.[SendingRemark] END AS SendingRemark,
    CASE WHEN ns.[NoteSheetType] = N'NewPosting' THEN dd.[SendingRemarkType] END AS SendingRemarkType,
    did.[InterPostingRemark],
    did.[InterPostingRemarkType],

    -- ── Transfer unit ───────────────────────────────────────
    COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId]) AS TransferRabUnitId,
    CONCAT_WS(', ', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS(', ', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    -- HQ destination flag: the transfer unit's top-level ancestor has the smallest
    -- RabUnit SortOrder (= RAB HQ). Lets the অনুলিপি list detect HQ without a separate call.
    CASE WHEN COALESCE(cc_tu_p5.[SortOrder], cc_tu_p4.[SortOrder], cc_tu_p3.[SortOrder], cc_tu_p2.[SortOrder], cc_tu_p1.[SortOrder], cc_tu.[SortOrder]) = hq.[HqSortOrder]
         THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS TransferIsHq,

    -- ── Employee info (direct from base tables) ─────────────
    e.[ServiceId],
    cc_prefix.[CodeValueEN]     AS PrefixName,
    cc_prefix.[CodeValueBN]     AS PrefixNameBN,
    e.[FullNameEN],
    e.[FullNameBN],
    e.[RABID]                   AS RabID,
    cc_rank.[CodeValueEN]       AS RankName,
    cc_rank.[CodeValueBN]       AS RankNameBN,
    cc_corps.[CodeValueEN]      AS CorpsName,
    cc_corps.[CodeValueBN]      AS CorpsNameBN,
    -- Corps code (EmployeeInfo.Branch) + the employee's top-level Mother Organization.
    -- Used to resolve the Corps Office (basic-setup/corps-office) scoped to the
    -- employee's OWN mother org, so no other org's office is pulled in by name.
    e.[Branch]                  AS CorpsId,
    COALESCE(mo.[ParentOrg], mo.[OrgId], e.[OrgId]) AS MotherOrgId,
    -- Employee's Member Type (EmployeeType CommonCode). The Corps Office অনুলিপি
    -- gates on this FIRST, then corps.
    e.[MemberType]              AS MemberTypeId,
    cc_trade.[CodeValueEN]      AS TradeName,
    cc_trade.[CodeValueBN]      AS TradeNameBN,
    e.[TradeMark]               AS TradeRemarks,
    prof_qual.NamesEN           AS ProfessionalQualification,
    prof_qual.NamesBN           AS ProfessionalQualificationBN,
    gallantry.NamesEN           AS GallantryAwardsDecoration,
    gallantry.NamesBN           AS GallantryAwardsDecorationBN,
    -- পদবি বিবরণ: EmployeeInfo.SpecialQualifications CSV → CommonCode names, shown
    -- under the rank in the posting order (matches the notesheet's পদবি column).
    spec_qual.QualNamesEN       AS SpecialQualifications,
    spec_qual.QualNamesBN       AS SpecialQualificationsBN,
    mo.[OrgNameEN]              AS MotherUnitName,
    mo.[OrgNameBN]              AS MotherUnitNameBN,
    -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg
    -- fallback) — rendered after the mother-unit name, comma-separated. Police members
    -- are the exception: no district is appended for them. The unit name itself is
    -- never altered — this only returns NULL so the UI has nothing to append.
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = 'Police' THEN NULL
         ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = 'Police' THEN NULL
         ELSE COALESCE(cc_mo_dist.[CodeValueBN], cc_mo_dist.[CodeValueEN]) END AS MotherUnitDistrictNameBN,
    pi.[JoiningDate]            AS JoiningDateInRAB,
    cc_rank.[SortOrder]         AS RankSortOrder,
    -- Mother org order groups by the ROOT organisation (Army / Navy / Police / …), the
    -- parent of the leaf posting unit, so every member of e.g. Police collapses to one
    -- key and then orders by service id instead of scattering across units (DMP, CMP,
    -- District Police …). Read only by the posting-order sort.
    mo_root.[SortOrder]         AS MotherOrgSortOrder,
    -- RAB-equivalent rank seniority (EquivalentName CommonCode.SortOrder), from the
    -- Basic Setup → Rank Equivalent mapping. Posting orders (inter and new) sort by
    -- this first so members of different mother organisations interleave by RAB
    -- seniority, then by RankSortOrder (the member's own mother-org rank ladder).
    cc_rabrank.[SortOrder]      AS RabRankSortOrder,

    -- ── Present RAB unit hierarchy (current serving posting) — পূর্ববতী কর্মস্থল on interposting ──
    smf.[RABUnitId]             AS PresentRabUnitId,
    cc_pru.[CodeValueEN]        AS PresentRabUnitName,
    COALESCE(cc_pru.[CodeValueBN], cc_pru.[CodeValueEN])   AS PresentRabUnitNameBN,
    cc_prw.[CodeValueEN]        AS PresentRabWingName,
    COALESCE(cc_prw.[CodeValueBN], cc_prw.[CodeValueEN])   AS PresentRabWingNameBN,
    cc_prb.[CodeValueEN]        AS PresentRabBranchName,
    COALESCE(cc_prb.[CodeValueBN], cc_prb.[CodeValueEN])   AS PresentRabBranchNameBN,
    cc_prsb.[CodeValueEN]       AS PresentRabSubBranchName,
    COALESCE(cc_prsb.[CodeValueBN], cc_prsb.[CodeValueEN]) AS PresentRabSubBranchNameBN,
    cc_prse.[CodeValueEN]       AS PresentRabSectionName,
    COALESCE(cc_prse.[CodeValueBN], cc_prse.[CodeValueEN]) AS PresentRabSectionNameBN,
    cc_prss.[CodeValueEN]       AS PresentRabSubSectionName,
    COALESCE(cc_prss.[CodeValueBN], cc_prss.[CodeValueEN]) AS PresentRabSubSectionNameBN,

    -- পূর্ববতী কর্মস্থল অংশ ২ (inter posting): '/'-joined chain of the member's full RAB
    -- posting history (deepest node each), oldest→present (ServiceFrom ascending, the
    -- currently-active posting forced last), from PreviousRABServiceInfo.
    prev_rab.ChainEN            AS PrevRabServiceChain,
    prev_rab.ChainBN            AS PrevRabServiceChainBN,

    -- ── Districts (Permanent address only) ────────────────────
    addr_perm.DistrictEN        AS PermanentDistrictName,
    addr_perm.DistrictBN        AS PermanentDistrictNameBN,

    -- ── Posting receive status ──────────────────────────────
    pr.[ReceiveStatus]

FROM [dbo].[PostingOrderMaster] pm
INNER JOIN [dbo].[PostingOrderDetail] pd
    ON pd.[PostingOrderMasterId] = pm.[Id]
   AND pd.[IsDeleted] = 0

-- NoteSheet
-- Split / merge: join the member's SOURCE notesheet (detail row), falling back to the
-- order's primary notesheet for rows written before PostingOrderDetail.NoteSheetId existed.
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = COALESCE(pd.[NoteSheetId], pm.[NoteSheetId])

-- DraftPostingDetail (TransferRabUnitId for NewPosting)
LEFT JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'NewPosting'
   AND dd.[EmployeeId] = pd.[EmployeeId]

-- DraftInterPostingDetail (TransferRabUnitId for InterPosting)
LEFT JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
   AND ns.[NoteSheetType] = N'InterPosting'
   AND did.[EmployeeId] = pd.[EmployeeId]

-- PostingReceive
LEFT JOIN [dbo].[PostingReceive] pr
    ON pr.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND pr.[EmployeeId] = pd.[EmployeeId]

-- ── Employee base tables (single scan each) ─────────────────
INNER JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[PersonalInfo] pi
    ON pi.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = e.[LastMotherUnit]
-- Root organisation of the mother unit (Army / Navy / Air Force / Police / …).
-- Units sit one level under their root org, so this single hop is enough.
LEFT JOIN [dbo].[MotherOrg] mo_root
    ON mo_root.[OrgId] = mo.[ParentOrg]
LEFT JOIN [dbo].[CommonCode] cc_mo_dist
    ON cc_mo_dist.[CodeId] = COALESCE(e.[LastMotherUnitDistrictId], mo.[DistrictId])
   AND cc_mo_dist.[CodeType] = N'District'

-- ── Present RAB unit hierarchy (current serving posting) — used for interposting পূর্ববতী কর্মস্থল ──
LEFT JOIN [dbo].[vw_ServingMemberFilter] smf
    ON smf.[EmployeeID] = pd.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_pru  ON cc_pru.[CodeId]  = smf.[RABUnitId]
LEFT JOIN [dbo].[CommonCode] cc_prw  ON cc_prw.[CodeId]  = smf.[RABWingCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prb  ON cc_prb.[CodeId]  = smf.[RABBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prsb ON cc_prsb.[CodeId] = smf.[RABSubBranchCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prse ON cc_prse.[CodeId] = smf.[RABSectionCodeId]
LEFT JOIN [dbo].[CommonCode] cc_prss ON cc_prss.[CodeId] = smf.[RABSubSectionCodeId]

-- ── CommonCode lookups for employee fields ──────────────────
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

-- ── RAB-equivalent rank: MotherOrgRank → RankEquivalent → EquivalentName CommonCode ──
OUTER APPLY (
    SELECT TOP (1) re.[EquivalentNameID]
    FROM [dbo].[RankEquivalent] re
    WHERE re.[MotherOrgRankId] = e.[Rank]
    ORDER BY re.[SortOrder], re.[EquivalentNameID]
) rabrank
LEFT JOIN [dbo].[CommonCode] cc_rabrank
    ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
   AND cc_rabrank.[CodeType] = N'EquivalentName'

-- ── নিজ জেলা (Permanent) ─────────────────────────────────────
OUTER APPLY (
    SELECT TOP (1) cc.[CodeValueEN] AS DistrictEN, cc.[CodeValueBN] AS DistrictBN
    FROM [dbo].[AddressInfo] a
    INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = a.[DistrictType] AND cc.[CodeType] = N'District'
    WHERE a.[EmployeeID] = pd.[EmployeeId] AND a.[Active] = 1 AND a.[LocationType] = N'Permanent'
    ORDER BY a.[AddressId] DESC
) addr_perm

-- ── Professional Qualification (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_pq.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
    INNER JOIN [dbo].[CommonCode] cc_pq
        ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
       AND cc_pq.[CodeType] = N'ProfessionalQualification'
    WHERE LTRIM(RTRIM(pq.value)) <> ''
) prof_qual

-- ── Gallantry Awards / Decoration (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_dec.[CodeValueEN], ', ') AS NamesEN,
        STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), ', ') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[Awards], '') AS NVARCHAR(MAX)), ',') AS gw
    INNER JOIN [dbo].[CommonCode] cc_dec
        ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(gw.value)) AS INT)
       AND cc_dec.[CodeType] = N'Decoration'
    WHERE LTRIM(RTRIM(gw.value)) <> ''
) gallantry

-- ── Special Qualifications / পদবি বিবরণ (multi-value CommonCode ids on EmployeeInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N'SpecialQualification'
    WHERE LTRIM(RTRIM(sq.value)) <> ''
) spec_qual

-- ── Transfer RAB unit name + parent chain ───────────────────
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId])
LEFT JOIN [dbo].[CommonCode] cc_tu_p1
    ON cc_tu_p1.[CodeId] = cc_tu.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p2
    ON cc_tu_p2.[CodeId] = cc_tu_p1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p3
    ON cc_tu_p3.[CodeId] = cc_tu_p2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p4
    ON cc_tu_p4.[CodeId] = cc_tu_p3.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] cc_tu_p5
    ON cc_tu_p5.[CodeId] = cc_tu_p4.[ParentCodeId]

-- ── পূর্ববতী কর্মস্থল অংশ ২: full RAB posting history chain (deepest node each) ──
-- Mirrors sp_GetDraftInterPostingEmployees so the office order matches its notesheet:
-- deepest node of every PreviousRABServiceInfo posting, '/'-joined, oldest→present
-- (ServiceFrom ascending; the currently-active posting forced last).
OUTER APPLY (
    SELECT
        STRING_AGG(x.deepestEN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainEN,
        STRING_AGG(x.deepestBN, '/ ') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainBN
    FROM (
        SELECT
            prs.[PreviousRABServiceID],
            prs.[ServiceFrom],
            CASE WHEN prs.[IsCurrentlyActive] = 1 THEN 1 ELSE 0 END AS sortActive,
            -- Deepest filled level (SubSection → Unit), name resolved deepest-first.
            COALESCE(cc_pss.[CodeValueEN], cc_pse.[CodeValueEN], cc_psb.[CodeValueEN], cc_pbr.[CodeValueEN], cc_pwg.[CodeValueEN], cc_pun.[CodeValueEN]) AS deepestEN,
            COALESCE(cc_pss.[CodeValueBN], cc_pss.[CodeValueEN], cc_pse.[CodeValueBN], cc_pse.[CodeValueEN], cc_psb.[CodeValueBN], cc_psb.[CodeValueEN], cc_pbr.[CodeValueBN], cc_pbr.[CodeValueEN], cc_pwg.[CodeValueBN], cc_pwg.[CodeValueEN], cc_pun.[CodeValueBN], cc_pun.[CodeValueEN]) AS deepestBN
        FROM [dbo].[PreviousRABServiceInfo] prs
        LEFT JOIN [dbo].[CommonCode] cc_pun
            ON cc_pun.[CodeId] = prs.[RABUnitCodeId]       AND (cc_pun.[CodeType] = N'RABUNIT' OR cc_pun.[CodeType] = N'RabUnit')
        LEFT JOIN [dbo].[CommonCode] cc_pwg
            ON cc_pwg.[CodeId] = prs.[RABWingCodeId]       AND cc_pwg.[CodeType] = N'RabWing'
        LEFT JOIN [dbo].[CommonCode] cc_pbr
            ON cc_pbr.[CodeId] = prs.[RABBranchCodeId]     AND cc_pbr.[CodeType] = N'RabBranch'
        LEFT JOIN [dbo].[CommonCode] cc_psb
            ON cc_psb.[CodeId] = prs.[RABSubBranchCodeId]  AND cc_psb.[CodeType] = N'RabSubBranch'
        LEFT JOIN [dbo].[CommonCode] cc_pse
            ON cc_pse.[CodeId] = prs.[RABSectionCodeId]    AND cc_pse.[CodeType] = N'RabSection'
        LEFT JOIN [dbo].[CommonCode] cc_pss
            ON cc_pss.[CodeId] = prs.[RABSubSectionCodeId] AND cc_pss.[CodeType] = N'RabSubSection'
        WHERE prs.[EmployeeID] = pd.[EmployeeId]
    ) x
) prev_rab

-- Smallest RabUnit SortOrder = RAB HQ (single-row scalar; used by the TransferIsHq flag).
CROSS JOIN (
    SELECT MIN([SortOrder]) AS HqSortOrder
    FROM [dbo].[CommonCode]
    WHERE [CodeType] IN (N'RabUnit', N'RABUNIT') AND [Status] = 1
) hq

WHERE pm.[IsDeleted] = 0;

GO
GO

EXEC sys.sp_refreshview N'dbo.vw_PreviousRABServiceInfo';
GO
PRINT 'New and inter-posting remark routing deployed. Restart the rebuilt API and deploy the frontend.';
GO
