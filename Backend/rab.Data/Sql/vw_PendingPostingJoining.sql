-- View: vw_PendingPostingJoining
-- Feeds the "Pending List for Joining — New/Inter Posting" pages.
--   Lists every employee whose posting order has been generated but who has NOT
--   yet been received/joined at the new unit (PostingReceive.ReceiveStatus = 'Pending').
--   Once marked Received via posting-order-receive, the row disappears automatically.
--   Cancelled joinings (PostingOrderDetail.JoinStatus = 'Cancel') are NO LONGER
--   excluded here — the JoinStatus / cancel-audit columns are surfaced so the page
--   can split rows into the pending list and a separate cancelled-joinings list.

CREATE OR ALTER VIEW [dbo].[vw_PendingPostingJoining] AS
SELECT
    pr.[Id]                     AS PostingReceiveId,
    pr.[EmployeeId],

    -- Posting order
    pom.[Id]                    AS PostingOrderMasterId,
    pom.[PostingOrderNo],
    pom.[PostingOrderDate],
    pom.[PostingType],              -- 'New' | 'Inter'
    pom.[ApprovalStatus],           -- pending | approve | cancel

    -- Notesheet
    ns.[NoteSheetId],
    ns.[NoteSheetNo],

    -- Destination (transfer) unit
    pr.[TransferRabUnitId],

    -- Transfer To: full hierarchy path top→bottom (CONCAT_WS skips NULLs)
    CONCAT_WS(', ', n4.[CodeValueEN], n3.[CodeValueEN], n2.[CodeValueEN], n1.[CodeValueEN], n0.[CodeValueEN])
                                AS TransferToHierarchy,

    -- Transfer RAB Unit: top-level unit name (walk up to CodeType = RabUnit/RABUNIT)
    COALESCE(
        CASE WHEN n4.[CodeType] IN (N'RabUnit', N'RABUNIT') THEN n4.[CodeValueEN] END,
        CASE WHEN n3.[CodeType] IN (N'RabUnit', N'RABUNIT') THEN n3.[CodeValueEN] END,
        CASE WHEN n2.[CodeType] IN (N'RabUnit', N'RABUNIT') THEN n2.[CodeValueEN] END,
        CASE WHEN n1.[CodeType] IN (N'RabUnit', N'RABUNIT') THEN n1.[CodeValueEN] END,
        CASE WHEN n0.[CodeType] IN (N'RabUnit', N'RABUNIT') THEN n0.[CodeValueEN] END
    )                           AS TransferRabUnitName,

    -- From RAB Unit: employee's currently active RAB unit. New-posting members
    -- have no active RAB service yet, so they are treated as being at RAB HQ
    -- (the top-sorted RAB unit) — hence the COALESCE fallback to hq.
    COALESCE(cc_from.[CodeValueEN], hq.[CodeValueEN]) AS FromRabUnitName,

    -- NOTE: FromHierarchy/FromHierarchyBN were REMOVED from this view. They came
    -- from vw_DynamicReportEmployeeBase — a heavy computed report view joined for
    -- EVERY row, which dominated the pending pages' load time. Only the pending
    -- inter-posting REPORT needs them; GetPendingInterPostingReportHandler now
    -- enriches them in memory for just the returned employees.

    -- Employee basics (direct from EmployeeInfo)
    e.[ServiceId],
    e.[FullNameEN],
    e.[FullNameBN],
    e.[RABID]                   AS RabID,
    e.[Rank]                    AS RankId,
    cc_rank.[CodeValueEN]       AS RankName,
    cc_rank.[CodeValueBN]       AS RankNameBN,
    e.[Branch]                  AS CorpsId,
    cc_corps.[CodeValueEN]      AS Corps,
    cc_corps.[CodeValueBN]      AS CorpsBN,
    e.[Trade]                   AS TradeId,
    cc_trade.[CodeValueEN]      AS Trade,
    cc_trade.[CodeValueBN]      AS TradeBN,
    COALESCE(mo_parent.[OrgId], mo_unit.[OrgId]) AS MotherOrganizationId,
    e.[MemberType]              AS MemberTypeId,
    cc_mt.[CodeValueEN]         AS MemberType,
    cc_mt.[CodeValueBN]         AS MemberTypeBN,
    cc_rabrank.[CodeValueEN]    AS RabRank,
    cc_rabrank.[CodeValueBN]    AS RabRankBN,
    -- Fallback to RAB HQ when the member has no currently-active RAB unit.
    COALESCE(prs.[RABUnitCodeId], hq.[CodeId]) AS FromRabUnitId,

    -- Mother Organization hierarchy
    COALESCE(mo_parent.[OrgNameEN], mo_unit.[OrgNameEN])
                                AS MotherOrganization,
    CASE WHEN mo_unit.[ParentOrg] IS NOT NULL
         THEN mo_unit.[OrgNameEN]
         ELSE NULL
    END                         AS MotherUnitName,

    -- Per-member joining state + cancel audit (drives pending vs cancelled split)
    pod.[JoinStatus],
    pod.[CancelReason],
    pod.[CancelledBy],
    pod.[CancelledDate],

    -- Movement order generated for this member from THIS posting order (via the
    -- pending-posting-joining → Movement redirect). Null until one is generated.
    -- Drives the transfer-unit replica page's actions/selection.
    mv.[MovementId],
    mv.[MoveOrderType],

    -- Active "Absent" present-status for the member (transfer-unit page's Absent
    -- action). Receiving the member deactivates it and inserts OnDuty.
    CAST(CASE WHEN abs_ps.[PresentStatusID] IS NOT NULL THEN 1 ELSE 0 END AS BIT)
                                AS HasActiveAbsent

FROM [dbo].[PostingReceive] pr
INNER JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[DraftPostingMasterId] = pr.[DraftPostingMasterId]
   AND ns.[FinalApprovalStatus] = N'approve'
-- PostingOrderDetail: surfaces JoinStatus + cancel audit. One non-deleted row per
-- (order, employee) — re-adding a member is blocked while a non-deleted row exists.
-- Split / merge: an order can hold members from several notesheets, so the member's
-- SOURCE notesheet is the detail row's NoteSheetId (falls back to the order's primary
-- notesheet for rows written before PostingOrderDetail.NoteSheetId existed).
INNER JOIN [dbo].[PostingOrderDetail] pod
    ON pod.[EmployeeId] = pr.[EmployeeId]
   AND pod.[IsDeleted] = 0
INNER JOIN [dbo].[PostingOrderMaster] pom
    ON pom.[Id] = pod.[PostingOrderMasterId]
   AND pom.[IsDeleted] = 0
   AND COALESCE(pod.[NoteSheetId], pom.[NoteSheetId]) = ns.[NoteSheetId]
INNER JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = pr.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N'Trade'
LEFT JOIN [dbo].[CommonCode] cc_mt
    ON cc_mt.[CodeId] = e.[MemberType]
   AND cc_mt.[CodeType] = N'EmployeeType'
-- RAB-equivalent rank: MotherOrgRank → RankEquivalent → EquivalentName CommonCode.
OUTER APPLY (
    SELECT TOP (1) re.[EquivalentNameID]
    FROM [dbo].[RankEquivalent] re
    WHERE re.[MotherOrgRankId] = e.[Rank]
    ORDER BY re.[SortOrder], re.[EquivalentNameID]
) rabrank
LEFT JOIN [dbo].[CommonCode] cc_rabrank
    ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
   AND cc_rabrank.[CodeType] = N'EquivalentName'
LEFT JOIN [dbo].[MotherOrg] mo_unit
    ON mo_unit.[OrgId] = e.[LastMotherUnit]
LEFT JOIN [dbo].[MotherOrg] mo_parent
    ON mo_parent.[OrgId] = mo_unit.[ParentOrg]
   AND mo_unit.[ParentOrg] IS NOT NULL

-- Walk up CommonCode parent chain for transfer-TO unit hierarchy (max 5 levels)
LEFT JOIN [dbo].[CommonCode] n0 ON n0.[CodeId] = pr.[TransferRabUnitId]
LEFT JOIN [dbo].[CommonCode] n1 ON n1.[CodeId] = n0.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n2 ON n2.[CodeId] = n1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n3 ON n3.[CodeId] = n2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n4 ON n4.[CodeId] = n3.[ParentCodeId]

-- From RAB Unit: employee's current active RAB unit
OUTER APPLY (
    SELECT TOP (1) p.[RABUnitCodeId]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[EmployeeID] = pr.[EmployeeId]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) prs
LEFT JOIN [dbo].[CommonCode] cc_from
    ON cc_from.[CodeId] = prs.[RABUnitCodeId]
   AND cc_from.[CodeType] IN (N'RABUNIT', N'RabUnit')

-- RAB HQ = the top-sorted active RAB unit. Used as the "from" unit for
-- new-posting members who have no active RAB service yet.
OUTER APPLY (
    SELECT TOP (1) c.[CodeId], c.[CodeValueEN]
    FROM [dbo].[CommonCode] c
    WHERE c.[CodeType] IN (N'RABUNIT', N'RabUnit')
      AND c.[Status] = 1
    ORDER BY c.[SortOrder], c.[CodeId]
) hq

-- Latest active movement generated for this member from this posting order
-- (MovementInfo.OfficeOrderId = posting order; membership via MovementEmployee).
OUTER APPLY (
    SELECT TOP (1) m.[MovementId], m.[MoveOrderType]
    FROM [dbo].[MovementInfo] m
    INNER JOIN [dbo].[MovementEmployee] me
        ON me.[MovementId] = m.[MovementId]
       AND me.[EmployeeId] = pr.[EmployeeId]
    WHERE m.[OfficeOrderId] = pom.[Id]
      AND m.[Status] = 1
    ORDER BY m.[MovementId] DESC
) mv

-- Active Absent present-status for the member (if any).
OUTER APPLY (
    SELECT TOP (1) p.[PresentStatusID]
    FROM [dbo].[PresentStatusInfo] p
    WHERE p.[EmployeeID] = pr.[EmployeeId]
      AND p.[IsActive] = 1
      AND p.[PresentStatusType] = N'Absent'
) abs_ps

-- Cancelled joinings are kept in the view now (split out downstream by JoinStatus).
WHERE pr.[ReceiveStatus] = 'Pending';
GO
