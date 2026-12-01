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
