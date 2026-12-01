-- PermanentPostingMORecord: track the office-order Formal/Clearance stamp.
-- New column OrderFormat NVARCHAR(20) NULL ('Formal' | 'Clearance' | NULL),
-- set on office-order approval. Mirrored on the audit log table and the list view.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF COL_LENGTH('dbo.PermanentPostingMORecord', 'OrderFormat') IS NULL
    ALTER TABLE [dbo].[PermanentPostingMORecord] ADD [OrderFormat] NVARCHAR(20) NULL;
GO

IF COL_LENGTH('dbo.PermanentPostingMORecordLog', 'OrderFormat') IS NULL
    ALTER TABLE [dbo].[PermanentPostingMORecordLog] ADD [OrderFormat] NVARCHAR(20) NULL;
GO

-- Recreate the list view to surface the new column (mirror vw_PermanentPostingMORecordList.sql).
CREATE OR ALTER VIEW [dbo].[vw_PermanentPostingMORecordList]
AS
SELECT
    r.[Id],
    r.[RecordNo],
    r.[PostedOutEmployeeId],
    r.[PostingUnitId],
    r.[PostingOrderNo],
    r.[PostingOrderDate],
    r.[PossibleReleaseDate],
    r.[IsReliever],
    r.[RelieverNotGivenReason],
    r.[IsTransferWithoutReliever],
    r.[RelieverEmployeeId],
    r.[NoteSheetClearance],
    r.[NSClearanceDate],
    r.[ClearanceGiven],
    r.[ClearanceGivenDate],
    r.[OrderFormat],
    r.[PostingOrderFilesReferences],
    r.[Status],
    r.[CreatedBy],
    r.[CreatedDate],
    r.[LastUpdatedBy],
    r.[Lastupdate],

    -- Posted-out member's PRESENT battalion (current active RAB service row).
    cur_rab.[RABUnitCodeId]                     AS PostedOutRabUnitId,
    cc_rabunit.[CodeValueEN]                    AS PostedOutRabUnit,
    cc_rabunit.[CodeValueBN]                    AS PostedOutRabUnitBN,

    -- Member-type access control filters on this (see the serving-members pattern).
    e.[MemberType]                              AS PostedOutMemberType,

    -- Posted Out Employee (EN)
    e.[FullNameEN]                              AS PostedOutName,
    e.[RABID]                                   AS PostedOutRabId,
    e.[ServiceId]                               AS PostedOutServiceId,
    cc_prefix.[CodeValueEN]                     AS PostedOutPrefix,
    cc_rank.[CodeValueEN]                       AS PostedOutRank,
    cc_corps.[CodeValueEN]                      AS PostedOutCorps,
    cc_trade.[CodeValueEN]                      AS PostedOutTrade,

    -- Posted Out Employee (BN)
    e.[FullNameBN]                              AS PostedOutNameBN,
    cc_prefix.[CodeValueBN]                     AS PostedOutPrefixBN,
    cc_rank.[CodeValueBN]                       AS PostedOutRankBN,
    cc_corps.[CodeValueBN]                      AS PostedOutCorpsBN,
    cc_trade.[CodeValueBN]                      AS PostedOutTradeBN,

    -- Posting Unit
    pu.[OrgNameEN]                              AS PostingUnitName,
    pu.[OrgNameBN]                              AS PostingUnitNameBN,

    -- Reliever Employee
    re.[ServiceId]                              AS RelieverServiceId,
    cc_rel_prefix.[CodeValueEN]                 AS RelieverPrefix,
    cc_rel_prefix.[CodeValueBN]                 AS RelieverPrefixBN

FROM [dbo].[PermanentPostingMORecord] r

LEFT JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = r.[PostedOutEmployeeId]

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

LEFT JOIN [dbo].[MotherOrg] pu
    ON pu.[OrgId] = r.[PostingUnitId]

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


LEFT JOIN [dbo].[EmployeeInfo] re
    ON re.[EmployeeID] = r.[RelieverEmployeeId]

LEFT JOIN [dbo].[CommonCode] cc_rel_prefix
    ON cc_rel_prefix.[CodeId] = re.[Prefix]
   AND cc_rel_prefix.[CodeType] = N'Prefix'

WHERE e.[PostingStatus] IS NULL OR e.[PostingStatus] <> N'ExMember';
GO
