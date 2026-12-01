CREATE OR ALTER VIEW [dbo].[vw_PermanentPostingJoineeDetailList]
AS
SELECT
    j.[Id],
    j.[PermanentPostingMORecordId],
    j.[IsAddedInNewJoineeDataEntry],
    j.[EmployeeId],
    j.[ServiceId],
    j.[PreviousRabId],
    j.[NameBangla],
    j.[JoiningOrderNo],
    j.[JoiningOrderDate],
    j.[PossibleJoiningDate],
    j.[JoiningOrderFilesReferences],
    j.[CreatedBy],
    j.[CreatedDate],
    j.[LastUpdatedBy],
    j.[Lastupdate],

    -- Standalone or Linked?
    CASE
        WHEN j.[PermanentPostingMORecordId] IS NULL THEN N'Standalone'
        ELSE N'Linked'
    END                                                AS LinkStatus,

    -- Parent Record No
    r.[RecordNo]                                       AS ParentRecordNo,

    -- Posted Out Employee (from parent record)
    r.[PostedOutEmployeeId],
    poe.[ServiceId]                                    AS PostedOutServiceId,
    poe.[FullNameBN]                                   AS PostedOutNameBN,
    poe.[FullNameEN]                                   AS PostedOutNameEN,
    -- Posted-out person's Rank + current RAB Unit (the slot being replaced).
    poev.[ArmyRank]                                    AS PostedOutRank,
    poev.[ArmyRankBN]                                  AS PostedOutRankBN,
    poev.[RABUnit]                                     AS PostedOutRabUnit,
    poev.[RABUnitBN]                                   AS PostedOutRabUnitBN,

    -- Mother Org
    j.[MotherOrgId],
    mo.[OrgNameEN]                                     AS MotherOrgName,
    mo.[OrgNameBN]                                     AS MotherOrgNameBN,

    -- Mother Org Unit
    j.[MotherOrgUnitId],
    mou.[OrgNameEN]                                    AS MotherOrgUnitName,
    mou.[OrgNameBN]                                    AS MotherOrgUnitNameBN,

    -- Member Type
    j.[MemberType],
    cc_mt.[CodeValueEN]                                AS MemberTypeName,
    cc_mt.[CodeValueBN]                                AS MemberTypeNameBN,

    -- Prefix
    j.[PrefixId],
    cc_prefix.[CodeValueEN]                            AS PrefixName,
    cc_prefix.[CodeValueBN]                            AS PrefixNameBN,

    -- Rank
    j.[Rank],
    cc_rank.[CodeValueEN]                              AS RankName,
    cc_rank.[CodeValueBN]                              AS RankNameBN,

    -- Corps
    j.[Corps],
    cc_corps.[CodeValueEN]                             AS CorpsName,
    cc_corps.[CodeValueBN]                             AS CorpsNameBN,

    -- Trade
    j.[Trade],
    cc_trade.[CodeValueEN]                             AS TradeName,
    cc_trade.[CodeValueBN]                             AS TradeNameBN

FROM [dbo].[PermanentPostingJoineeDetail] j

-- Parent MO Record (nullable FK)
LEFT JOIN [dbo].[PermanentPostingMORecord] r
    ON r.[Id] = j.[PermanentPostingMORecordId]

-- Posted Out Employee (via parent record)
LEFT JOIN [dbo].[EmployeeInfo] poe
    ON poe.[EmployeeID] = r.[PostedOutEmployeeId]

-- Posted Out Employee's resolved Rank + RAB Unit names.
LEFT JOIN [dbo].[vw_EmployeeServiceOverview] poev
    ON poev.[EmployeeID] = r.[PostedOutEmployeeId]

-- Mother Org
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = j.[MotherOrgId]

-- Mother Org Unit (same MotherOrg table, units are child rows)
LEFT JOIN [dbo].[MotherOrg] mou
    ON mou.[OrgId] = j.[MotherOrgUnitId]

-- Member Type
LEFT JOIN [dbo].[CommonCode] cc_mt
    ON cc_mt.[CodeId] = j.[MemberType]
   AND cc_mt.[CodeType] = N'EmployeeType'

-- Prefix
LEFT JOIN [dbo].[CommonCode] cc_prefix
    ON cc_prefix.[CodeId] = j.[PrefixId]
   AND cc_prefix.[CodeType] = N'Prefix'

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
