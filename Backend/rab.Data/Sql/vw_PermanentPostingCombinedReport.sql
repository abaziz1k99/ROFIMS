CREATE OR ALTER VIEW [dbo].[vw_PermanentPostingCombinedReport]
AS
SELECT
    r.[Id],
    r.[PostingOrderNo],
    r.[PostingOrderDate],
    r.[PossibleReleaseDate],
    r.[IsReliever],

    -- Posted-out member's PRESENT battalion (current active RAB service row).
    -- Resolved here rather than joining vw_EmployeeServiceOverview so these two
    -- small views do not drag a wide per-employee view into their plan.
    cur_rab.[RABUnitCodeId]                     AS PostedOutRabUnitId,
    cc_rabunit.[CodeValueEN]                    AS PostedOutRabUnit,
    cc_rabunit.[CodeValueBN]                    AS PostedOutRabUnitBN,

    -- Member-type access control filters on this (see the serving-members pattern).
    e.[MemberType]                              AS PostedOutMemberType,

    -- Posted Out Employee (EN)
    e.[FullNameEN]                              AS PostedOutName,
    e.[ServiceId]                               AS PostedOutServiceId,
    cc_po_prefix.[CodeValueEN]                  AS PostedOutPrefix,

    -- Posted Out Employee (BN)
    e.[FullNameBN]                              AS PostedOutNameBN,
    cc_po_prefix.[CodeValueBN]                  AS PostedOutPrefixBN,

    -- Joinee Detail
    j.[Id]                                      AS JoineeDetailId,
    j.[IsAddedInNewJoineeDataEntry],
    j.[ServiceId]                               AS RelieverServiceId,
    j.[NameBangla]                              AS RelieverNameBangla,

    -- Reliever Prefix
    cc_j_prefix.[CodeValueEN]                   AS RelieverPrefix,
    cc_j_prefix.[CodeValueBN]                   AS RelieverPrefixBN,

    -- Mother Org
    mo.[OrgNameEN]                              AS MotherOrgName,
    mo.[OrgNameBN]                              AS MotherOrgNameBN,

    -- Mother Org Unit
    mou.[OrgNameEN]                             AS MotherOrgUnitName,
    mou.[OrgNameBN]                             AS MotherOrgUnitNameBN,

    -- Member Type
    cc_mt.[CodeValueEN]                         AS MemberTypeName,
    cc_mt.[CodeValueBN]                         AS MemberTypeNameBN,

    -- Rank
    cc_rank.[CodeValueEN]                       AS RankName,
    cc_rank.[CodeValueBN]                       AS RankNameBN,

    -- Corps
    cc_corps.[CodeValueEN]                      AS CorpsName,
    cc_corps.[CodeValueBN]                      AS CorpsNameBN,

    -- Trade
    cc_trade.[CodeValueEN]                      AS TradeName,
    cc_trade.[CodeValueBN]                      AS TradeNameBN

FROM [dbo].[PermanentPostingMORecord] r

-- Posted Out Employee
LEFT JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = r.[PostedOutEmployeeId]

-- Posted Out Prefix
LEFT JOIN [dbo].[CommonCode] cc_po_prefix
    ON cc_po_prefix.[CodeId] = e.[Prefix]
   AND cc_po_prefix.[CodeType] = N'Prefix'

-- Current active RAB service row per employee → present battalion. Mirrors the
-- CurrentActiveService CTE in vw_ReportLongStayNominalRoll: newest active row wins.
LEFT JOIN (
    SELECT p.[EmployeeID], p.[RABUnitCodeId]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[IsCurrentlyActive] = 1
      AND p.[PreviousRABServiceID] = (
          SELECT MAX(p2.[PreviousRABServiceID])
          FROM [dbo].[PreviousRABServiceInfo] p2
          WHERE p2.[EmployeeID] = p.[EmployeeID]
            AND p2.[IsCurrentlyActive] = 1
      )
) cur_rab
    ON cur_rab.[EmployeeID] = r.[PostedOutEmployeeId]

LEFT JOIN [dbo].[CommonCode] cc_rabunit
    ON cc_rabunit.[CodeId] = cur_rab.[RABUnitCodeId]
   AND (cc_rabunit.[CodeType] = N'RABUNIT' OR cc_rabunit.[CodeType] = N'RabUnit')


-- Joinee Detail (child record linked to MO Record)
LEFT JOIN [dbo].[PermanentPostingJoineeDetail] j
    ON j.[PermanentPostingMORecordId] = r.[Id]

-- Reliever Prefix
LEFT JOIN [dbo].[CommonCode] cc_j_prefix
    ON cc_j_prefix.[CodeId] = j.[PrefixId]
   AND cc_j_prefix.[CodeType] = N'Prefix'

-- Mother Org
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = j.[MotherOrgId]

-- Mother Org Unit
LEFT JOIN [dbo].[MotherOrg] mou
    ON mou.[OrgId] = j.[MotherOrgUnitId]

-- Member Type
LEFT JOIN [dbo].[CommonCode] cc_mt
    ON cc_mt.[CodeId] = j.[MemberType]
   AND cc_mt.[CodeType] = N'EmployeeType'

-- Rank
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = j.[Rank]
   AND cc_rank.[CodeType] = N'MotherOrgRank'

-- Corps
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = j.[Corps]
   AND cc_corps.[CodeType] = N'Corps'

-- Trade
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = j.[Trade]
   AND cc_trade.[CodeType] = N'Trade';
