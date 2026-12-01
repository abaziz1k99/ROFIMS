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
