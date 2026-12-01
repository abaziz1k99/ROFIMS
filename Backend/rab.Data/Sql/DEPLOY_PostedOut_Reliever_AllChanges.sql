/* ============================================================================
   ROFIMS — Posted-Out / Reliever deployment script
   Generated 2026-08-23 from rofims/rab.Data/Sql

   Bundles every SQL change for:
     * "বিমোচক ব্যতীত বদলি" reason flag on Permanent Posting (MO Change)
     * Posting-unit / ex-member rules on the posted-out reports
     * Stand Release rule (posting unit set, member not ex-member, and either the
       transfer-without-reliever flag or a reliever who joined and has not left)
     * Member-type access control on the posted-out and new-joining lists
     * RAB Unit (present battalion) filter on the posted-out list and reliever report

   HOW TO RUN
     SSMS  : open this file, pick the target database, Execute.
     sqlcmd: sqlcmd -S <server> -d <database> -E -I -f 65001 -i this_file.sql
             -I  = QUOTED_IDENTIFIER ON (required: the views touch indexed views)
             -f 65001 = UTF-8, so the Bangla literal in step 1 is not mangled.
             Use -U/-P instead of -E for SQL auth.

   SAFE TO RE-RUN. Step 1 is guarded by IF NOT EXISTS; steps 2-5 are
   CREATE OR ALTER. Run the steps IN ORDER — 2-5 read the column added by 1,
   and 5 reads columns added by 4.

   NO DATA IS DELETED. The only write is the step 1 backfill, which sets the new
   flag on rows that already carry the standard reason as free text.
   ============================================================================ */

SET NOCOUNT ON;
GO

-- Uncomment and set if you are not already connected to the right database:
-- USE [rofims];
-- GO

/* Both are required for CREATE OR ALTER VIEW on this schema. */
SET QUOTED_IDENTIFIER ON;
GO
SET ANSI_NULLS ON;
GO

PRINT '=== ROFIMS posted-out / reliever deployment: starting ===';
GO

/* ----------------------------------------------------------------------------
   STEP 1 of 5 — Alter_PermanentPostingMORecord_AddIsTransferWithoutReliever.sql
   Table + audit-log column, and backfill. MUST run first — every view below reads it.
   ---------------------------------------------------------------------------- */
PRINT '--> Step 1: Alter_PermanentPostingMORecord_AddIsTransferWithoutReliever.sql';
GO

-- Add IsTransferWithoutReliever to PermanentPostingMORecord (+ its audit log).
--
-- When "Is Reliever Assigned? = No", the entry form offers a checkbox for the one
-- standard reason: N'বিমোচক ব্যতীত বদলি' (transfer without a reliever). The free-text
-- RelieverNotGivenReason still holds the wording, but reports must not string-match
-- on it — this BIT is the flag they filter on (Stand Release group 2).
--
-- Idempotent: safe to run repeatedly.
--
-- NOTE: the backfill at the bottom contains a Bangla literal. Run this from SSMS, or
-- with `sqlcmd -f 65001`, so the literal is not mangled by the console codepage. A
-- mangled literal silently matches nothing rather than corrupting data.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecord]') AND name = 'IsTransferWithoutReliever'
)
BEGIN
    ALTER TABLE [dbo].[PermanentPostingMORecord]
    ADD [IsTransferWithoutReliever] BIT NULL;
    PRINT 'PermanentPostingMORecord.IsTransferWithoutReliever column added.';
END
ELSE
BEGIN
    PRINT 'PermanentPostingMORecord.IsTransferWithoutReliever already exists — no change needed.';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecordLog]') AND name = 'IsTransferWithoutReliever'
)
BEGIN
    ALTER TABLE [dbo].[PermanentPostingMORecordLog]
    ADD [IsTransferWithoutReliever] BIT NULL;
    PRINT 'PermanentPostingMORecordLog.IsTransferWithoutReliever column added.';
END
ELSE
BEGIN
    PRINT 'PermanentPostingMORecordLog.IsTransferWithoutReliever already exists — no change needed.';
END
GO

-- Backfill: rows already carrying the standard reason as free text are flagged, so
-- historical records classify into the right Stand Release group. Only NULL flags
-- are touched — an explicit 0 set by a user is left alone.
UPDATE [dbo].[PermanentPostingMORecord]
SET    [IsTransferWithoutReliever] = 1
WHERE  [IsTransferWithoutReliever] IS NULL
  AND  [IsReliever] = 0
  AND  LTRIM(RTRIM([RelieverNotGivenReason])) = N'বিমোচক ব্যতীত বদলি';

PRINT CONCAT('Backfilled IsTransferWithoutReliever on ', @@ROWCOUNT, ' PermanentPostingMORecord row(s).');
GO

/* ----------------------------------------------------------------------------
   STEP 2 of 5 — vw_PermanentPostingMORecordList.sql
   Posted-out list view: + IsTransferWithoutReliever, + PostedOutMemberType.
   ---------------------------------------------------------------------------- */
PRINT '--> Step 2: vw_PermanentPostingMORecordList.sql';
GO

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
    r.[PostingOrderFilesReferences],
    r.[Status],
    r.[CreatedBy],
    r.[CreatedDate],
    r.[LastUpdatedBy],
    r.[Lastupdate],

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


LEFT JOIN [dbo].[EmployeeInfo] re
    ON re.[EmployeeID] = r.[RelieverEmployeeId]

LEFT JOIN [dbo].[CommonCode] cc_rel_prefix
    ON cc_rel_prefix.[CodeId] = re.[Prefix]
   AND cc_rel_prefix.[CodeType] = N'Prefix'

-- Exclude ex-members: once a posted-out person has left RAB
-- (EmployeeInfo.PostingStatus = 'ExMember') they drop off the posted-out list.
-- Records with no linked employee are kept (NULL is not an ex-member).
WHERE e.[PostingStatus] IS NULL OR e.[PostingStatus] <> N'ExMember';
GO

/* ----------------------------------------------------------------------------
   STEP 3 of 5 — vw_PermanentPostingCombinedReport.sql
   Posted-out & reliever report view: + PostedOutMemberType.
   ---------------------------------------------------------------------------- */
PRINT '--> Step 3: vw_PermanentPostingCombinedReport.sql';
GO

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
GO

/* ----------------------------------------------------------------------------
   STEP 4 of 5 — vw_ReportLongStayNominalRoll.sql
   Nominal roll: + PostedOutUnitId, IsTransferWithoutReliever, RelieverPostingStatus.
   ---------------------------------------------------------------------------- */
PRINT '--> Step 4: vw_ReportLongStayNominalRoll.sql';
GO

-- View: Report - Nominal Roll of Stay in RAB Above N Years.
-- One row per presently-serving member. The N-years threshold and Servings filter
-- are applied in the repository layer; the view exposes all columns needed.
--
-- Columns:
--   Employee identity / display columns from vw_EmployeeServiceOverview.
--   PresentUnit / PresentUnitBN  = current Wing/Battalion (from current active PreviousRABServiceInfo).
--   MotherUnit / MotherUnitBN    = the member's parent mother-org subunit.
--   JoiningInRab                  = EmployeeInfo.JoiningDate (drives the "above N years" filter).
--   CurrentUnitFrom               = ServiceFrom of current active PreviousRABServiceInfo (drives Duration of Stay).
--   PostingOrderDate              = "প্রেষনাদেশ বাতিলের তারিখ" — latest PermanentPostingMORecord PostingOrderDate.
--   PostedOutUnit / PostedOutUnitBN = "বদলিকৃত ইউনিট" — MotherOrg name of PermanentPostingMORecord.PostingUnitId.
--   RelieverServiceId             = ServiceId of the reliever (from RelieverEmployeeId or the joinee detail row).
--   RelieverJoiningDate           = EmployeeInfo.JoiningDate looked up by the reliever ServiceId (if present in EmployeeInfo).
--
-- "Latest" PermanentPostingMORecord = highest Id per employee (the most recent posted-out record).
-- Cancelled records are deliberately included because the posted-out-person-list page shows all records.
--
-- OPTIMIZATION NOTES (vs original OUTER APPLY version):
--   * Correlated OUTER APPLYs replaced with pre-aggregated CTEs + LEFT JOINs,
--     letting the optimizer use hash/merge joins instead of per-row nested loops.
--   * ResolvedReliever uses GROUP BY + MIN() to guarantee at most one row per
--     posted-out employee even if the (ServiceId + PrefixId + MotherOrgId)
--     triple-match ever hits duplicate members — structurally prevents fan-out.
--   * All other CTEs filter on MAX() of a unique key (Id / PreviousRABServiceID),
--     so they return at most one row per employee by construction.
--   * Output columns and logic are otherwise identical to the original.

CREATE OR ALTER VIEW [dbo].[vw_ReportLongStayNominalRoll] AS
WITH LatestPosting AS (
    -- Latest PermanentPostingMORecord per posted-out employee (highest Id wins).
    -- Cancelled records deliberately included.
    SELECT
        r.[PostedOutEmployeeId],
        r.[Id],
        r.[PostingOrderDate],
        r.[PostingUnitId],
        r.[RelieverEmployeeId],
        r.[PossibleReleaseDate],
        r.[IsTransferWithoutReliever]
    FROM [dbo].[PermanentPostingMORecord] r
    WHERE r.[Id] = (
        SELECT MAX(r2.[Id])
        FROM [dbo].[PermanentPostingMORecord] r2
        WHERE r2.[PostedOutEmployeeId] = r.[PostedOutEmployeeId]
    )
),
LatestJoineeDetail AS (
    -- Latest joinee-detail row across ALL of the member's posting records —
    -- the reliever's typed-in Rank/Corps/Trade/Name/ServiceId + PossibleJoiningDate.
    -- NOTE: resolved across every PermanentPostingMORecord for the posted-out
    -- member, NOT just the latest record. The latest record may be a newer
    -- posting carrying no joinee detail, while an earlier record holds the
    -- reliever — anchoring to the latest record Id would miss it.
    SELECT
        r.[PostedOutEmployeeId],
        j.[ServiceId],
        j.[NameBangla],
        j.[Rank],
        j.[Corps],
        j.[Trade],
        j.[PossibleJoiningDate],
        j.[EmployeeId],
        j.[PrefixId],
        j.[MotherOrgId],
        j.[IsAddedInNewJoineeDataEntry]
    FROM [dbo].[PermanentPostingMORecord] r
    INNER JOIN [dbo].[PermanentPostingJoineeDetail] j
        ON j.[PermanentPostingMORecordId] = r.[Id]
    WHERE j.[Id] = (
        SELECT MAX(j2.[Id])
        FROM [dbo].[PermanentPostingMORecord] r2
        INNER JOIN [dbo].[PermanentPostingJoineeDetail] j2
            ON j2.[PermanentPostingMORecordId] = r2.[Id]
        WHERE r2.[PostedOutEmployeeId] = r.[PostedOutEmployeeId]
    )
),
CurrentActiveService AS (
    -- Current active RAB service row per employee (drives Duration of Stay).
    SELECT
        p.[EmployeeID],
        p.[ServiceFrom]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[IsCurrentlyActive] = 1
      AND p.[PreviousRABServiceID] = (
          SELECT MAX(p2.[PreviousRABServiceID])
          FROM [dbo].[PreviousRABServiceInfo] p2
          WHERE p2.[EmployeeID] = p.[EmployeeID]
            AND p2.[IsCurrentlyActive] = 1
      )
),
ResolvedReliever AS (
    -- Resolve reliever EmployeeID. Cascade so we catch every form the data may take:
    --   1. lp.RelieverEmployeeId  — explicit FK on the posting record (rare in practice).
    --   2. jd.EmployeeId          — FK on joinee detail, set when user picks from the
    --                                "Multiple Members Found — Please Select" dialog.
    --   3. (ServiceId + Prefix + MotherOrgId) match — for the common case where the
    --      joinee row was filled in by typing the three fields but never explicitly
    --      linked. The triple is required because ServiceId alone is NOT unique across
    --      EmployeeInfo (e.g. NO-4567 Army vs O-4567 Navy share the "4567" digits).
    --
    -- GROUP BY + MIN() guarantees exactly one row per posted-out employee even if
    -- the triple-match ever hits duplicate members (prevents fan-out). MIN() is a
    -- deterministic tie-break — an improvement over the original TOP(1) without
    -- ORDER BY, which was non-deterministic.
    SELECT
        lp.[PostedOutEmployeeId],
        COALESCE(
            lp.[RelieverEmployeeId],
            jd.[EmployeeId],
            MIN(v_match.[EmployeeID])
        ) AS RelieverEmployeeID
    FROM LatestPosting lp
    LEFT JOIN LatestJoineeDetail jd
        ON jd.[PostedOutEmployeeId] = lp.[PostedOutEmployeeId]
    LEFT JOIN [dbo].[vw_EmployeeServiceOverview] v_match
        ON v_match.[ServiceId]            = jd.[ServiceId]
       AND v_match.[PrefixId]             = jd.[PrefixId]
       AND v_match.[MotherOrganizationId] = jd.[MotherOrgId]
    GROUP BY
        lp.[PostedOutEmployeeId],
        lp.[RelieverEmployeeId],
        jd.[EmployeeId]
)
SELECT
    v.[EmployeeID],
    v.[ServiceId]               AS ServiceId,
    v.[ArmyRank]                AS Rank,
    v.[ArmyRankBN]              AS RankBN,
    v.[NameEnglish]             AS Name,
    v.[NameBN]                  AS NameBN,
    v.[MotherUnit]              AS MotherUnit,
    v.[MotherUnitBN]            AS MotherUnitBN,
    v.[RABUnit]                 AS PresentUnit,
    v.[RABUnitBN]               AS PresentUnitBN,
    v.[JoiningDate]             AS JoiningInRab,
    cas.[ServiceFrom]           AS CurrentUnitFrom,
    lp.[Id]                     AS PostedOutRecordId,
    lp.[PostingOrderDate]       AS PostingOrderDate,
    lp.[PossibleReleaseDate]    AS PossibleReleaseDate,
    po_unit.[OrgNameEN]         AS PostedOutUnit,
    po_unit.[OrgNameBN]         AS PostedOutUnitBN,
    -- Raw unit id behind PostedOutUnit. The posted-out report modes filter on this:
    -- a NULL PostingUnitId means the member is not actually posted out anywhere.
    -- Filtering on the resolved *name* instead would also drop rows whose unit id
    -- points at a deleted MotherOrg — a different problem wearing the same clothes.
    lp.[PostingUnitId]              AS PostedOutUnitId,
    -- বিমোচক ব্যতীত বদলি flag — a member transferred without a reliever has nothing to
    -- wait for, so Stand Release counts them as releasable on the flag alone.
    lp.[IsTransferWithoutReliever]  AS IsTransferWithoutReliever,
    COALESCE(rel_emp.[ServiceId], jd.[ServiceId])       AS RelieverServiceId,
    rel_emp.[EmployeeID]                                AS RelieverEmployeeIdInEmployeeInfo,
    rel_emp.[JoiningDate]                               AS RelieverJoiningDate,
    -- The reliever's own EmployeeInfo.PostingStatus. A reliever who has since become an
    -- ExMember has not really relieved anyone, so Stand Release must discount them.
    rel_emp.[PostingStatus]                             AS RelieverPostingStatus,
    -- Reliever identity columns. Prefer the joined EmployeeInfo row; fall back to
    -- the joinee-detail row (typed in before the reliever has joined RAB).
    rel_emp.[FullNameEN]                                AS RelieverName,
    COALESCE(rel_emp.[FullNameBN], jd.[NameBangla])     AS RelieverNameBN,
    cc_rel_rank.[CodeValueEN]                           AS RelieverRank,
    cc_rel_rank.[CodeValueBN]                           AS RelieverRankBN,
    cc_rel_corps.[CodeValueEN]                          AS RelieverCorps,
    cc_rel_corps.[CodeValueBN]                          AS RelieverCorpsBN,
    cc_rel_trade.[CodeValueEN]                          AS RelieverTrade,
    cc_rel_trade.[CodeValueBN]                          AS RelieverTradeBN,
    jd.[PossibleJoiningDate]                            AS PossibleJoiningDate,
    jd.[IsAddedInNewJoineeDataEntry]                    AS JoineeEntryAdded,
    CAST(NULL AS NVARCHAR(450))                         AS Rmks,
    v.[PostingStatus]           AS PostingStatus,
    v.[MotherOrganizationId]    AS OrgId,
    v.[ArmyRankId]              AS RankId
FROM [dbo].[vw_EmployeeServiceOverview] v

-- Current unit's ServiceFrom (drives the Duration of Stay column).
LEFT JOIN CurrentActiveService cas
    ON cas.[EmployeeID] = v.[EmployeeID]

-- Latest PermanentPostingMORecord for this member (posted-out info).
LEFT JOIN LatestPosting lp
    ON lp.[PostedOutEmployeeId] = v.[EmployeeID]

LEFT JOIN [dbo].[MotherOrg] po_unit
    ON po_unit.[OrgId] = lp.[PostingUnitId]

-- Latest joinee detail across all posting records for this member.
LEFT JOIN LatestJoineeDetail jd
    ON jd.[PostedOutEmployeeId] = v.[EmployeeID]

-- Resolved reliever EmployeeID (cascade: explicit FK → dialog FK → triple match).
LEFT JOIN ResolvedReliever rel
    ON rel.[PostedOutEmployeeId] = v.[EmployeeID]

-- Reliever's EmployeeInfo row. NOT NULL only when the resolved EmployeeID points
-- to a real row in EmployeeInfo — i.e. the reliever has actually joined RAB.
LEFT JOIN [dbo].[EmployeeInfo] rel_emp
    ON rel_emp.[EmployeeID] = rel.[RelieverEmployeeID]

-- Reliever Rank/Corps/Trade labels. Code id prefers the joined EmployeeInfo row
-- (Rank / Branch=Corps / Trade), falling back to the joinee-detail row.
LEFT JOIN [dbo].[CommonCode] cc_rel_rank
    ON cc_rel_rank.[CodeId]   = COALESCE(rel_emp.[Rank],   jd.[Rank])
   AND cc_rel_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_rel_corps
    ON cc_rel_corps.[CodeId]   = COALESCE(rel_emp.[Branch], jd.[Corps])
   AND cc_rel_corps.[CodeType] = N'Corps'
LEFT JOIN [dbo].[CommonCode] cc_rel_trade
    ON cc_rel_trade.[CodeId]   = COALESCE(rel_emp.[Trade],  jd.[Trade])
   AND cc_rel_trade.[CodeType] = N'Trade';
GO

/* ----------------------------------------------------------------------------
   STEP 5 of 5 — vw_DynamicReportLongStay.sql
   Long-stay report view. MUST run after #4 — it selects those columns from it.
   ---------------------------------------------------------------------------- */
PRINT '--> Step 5: vw_DynamicReportLongStay.sql';
GO

-- View: Dynamic Report Long-Stay / Stay-After-Reliever
-- Per-employee view backing BOTH the "Stay over (N) Years" and "Stay After
-- Reliever Joined" reports' dynamic column pickers. Built on top of
-- vw_DynamicReportEmployeeBase (every employee/service/personal column for
-- free) joined 1:1 to vw_ReportLongStayNominalRoll for the reliever /
-- posted-out columns that view already resolves (latest PermanentPosting-
-- MORecord + the reliever-EmployeeInfo cascade).
--
-- The two reports differ only in their filter, applied in the repository:
--   • Long-Stay              → JoiningDate ≤ today − N (years|months).
--   • Stay-After-Reliever    → RelieverEmployeeIdInEmployeeInfo IS NOT NULL.
-- "Duration of Stay" is computed client-side from JoiningDate, so it is NOT a
-- column here (avoids SQL/C# date-math drift).
--
-- Cardinality: ONE ROW PER EMPLOYEE — both base views are per-employee and the
-- join key is EmployeeID, so no row multiplication.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportLongStay] AS
SELECT
    b.*,
    -- Non-duplicate columns from the long-stay report view. (PresentUnit,
    -- MotherUnit, JoiningDate, Rank, Name, ServiceId already live on b.)
    ls.[PostedOutUnit]                  AS PostedOutUnit,
    ls.[PostedOutUnitBN]                AS PostedOutUnitBN,
    ls.[PostedOutUnitId]                AS PostedOutUnitId,
    ls.[IsTransferWithoutReliever]      AS IsTransferWithoutReliever,
    ls.[RelieverPostingStatus]          AS RelieverPostingStatus,
    ls.[PostedOutRecordId]              AS PostedOutRecordId,
    ls.[PostingOrderDate]               AS PostingOrderDate,
    ls.[PossibleReleaseDate]            AS PossibleReleaseDate,
    ls.[RelieverServiceId]              AS RelieverServiceId,
    ls.[RelieverJoiningDate]            AS RelieverJoiningDate,
    ls.[RelieverEmployeeIdInEmployeeInfo] AS RelieverEmployeeIdInEmployeeInfo,
    ls.[RelieverName]                   AS RelieverName,
    ls.[RelieverNameBN]                 AS RelieverNameBN,
    ls.[RelieverRank]                   AS RelieverRank,
    ls.[RelieverRankBN]                 AS RelieverRankBN,
    ls.[RelieverCorps]                  AS RelieverCorps,
    ls.[RelieverCorpsBN]                AS RelieverCorpsBN,
    ls.[RelieverTrade]                  AS RelieverTrade,
    ls.[RelieverTradeBN]                AS RelieverTradeBN,
    ls.[PossibleJoiningDate]            AS PossibleJoiningDate,
    ls.[JoineeEntryAdded]               AS JoineeEntryAdded,
    ls.[CurrentUnitFrom]                AS CurrentUnitFrom
FROM [dbo].[vw_DynamicReportEmployeeBase] b
INNER JOIN [dbo].[vw_ReportLongStayNominalRoll] ls
    ON ls.[EmployeeID] = b.[EmployeeID];
GO


/* ============================================================================
   VERIFICATION — every row below must report OK.
   ============================================================================ */
PRINT '';
PRINT '=== Verification ===';
GO

SELECT check_name, CASE WHEN found = 1 THEN 'OK' ELSE '*** MISSING ***' END AS result
FROM (
    SELECT 'PermanentPostingMORecord.IsTransferWithoutReliever' AS check_name,
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecord]')
                  AND name = 'IsTransferWithoutReliever') THEN 1 ELSE 0 END AS found
    UNION ALL SELECT 'PermanentPostingMORecordLog.IsTransferWithoutReliever',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[PermanentPostingMORecordLog]')
                  AND name = 'IsTransferWithoutReliever') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_PermanentPostingMORecordList.PostedOutMemberType',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_PermanentPostingMORecordList]')
                  AND name = 'PostedOutMemberType') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_PermanentPostingMORecordList.IsTransferWithoutReliever',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_PermanentPostingMORecordList]')
                  AND name = 'IsTransferWithoutReliever') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_PermanentPostingMORecordList.PostedOutRabUnitId',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_PermanentPostingMORecordList]')
                  AND name = 'PostedOutRabUnitId') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_PermanentPostingCombinedReport.PostedOutRabUnitId',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_PermanentPostingCombinedReport]')
                  AND name = 'PostedOutRabUnitId') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_PermanentPostingCombinedReport.PostedOutMemberType',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_PermanentPostingCombinedReport]')
                  AND name = 'PostedOutMemberType') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_ReportLongStayNominalRoll.PostedOutUnitId',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_ReportLongStayNominalRoll]')
                  AND name = 'PostedOutUnitId') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_ReportLongStayNominalRoll.RelieverPostingStatus',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_ReportLongStayNominalRoll]')
                  AND name = 'RelieverPostingStatus') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_DynamicReportLongStay.PostedOutUnitId',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_DynamicReportLongStay]')
                  AND name = 'PostedOutUnitId') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_DynamicReportLongStay.IsTransferWithoutReliever',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_DynamicReportLongStay]')
                  AND name = 'IsTransferWithoutReliever') THEN 1 ELSE 0 END
    UNION ALL SELECT 'vw_DynamicReportLongStay.RelieverPostingStatus',
           CASE WHEN EXISTS (SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'[dbo].[vw_DynamicReportLongStay]')
                  AND name = 'RelieverPostingStatus') THEN 1 ELSE 0 END
) checks
ORDER BY result, check_name;
GO

/* Smoke test — each view must still be queryable after the change. */
SELECT 'vw_PermanentPostingMORecordList'    AS view_name, COUNT(*) AS rows_readable FROM [dbo].[vw_PermanentPostingMORecordList]
UNION ALL SELECT 'vw_PermanentPostingCombinedReport', COUNT(*) FROM [dbo].[vw_PermanentPostingCombinedReport]
UNION ALL SELECT 'vw_ReportLongStayNominalRoll',      COUNT(*) FROM [dbo].[vw_ReportLongStayNominalRoll]
UNION ALL SELECT 'vw_DynamicReportLongStay',          COUNT(*) FROM [dbo].[vw_DynamicReportLongStay];
GO

PRINT '';
PRINT '=== Deployment complete. Now deploy the API build and restart it. ===';
GO
