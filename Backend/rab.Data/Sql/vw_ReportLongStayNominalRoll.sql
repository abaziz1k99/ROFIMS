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
        r.[IsTransferWithoutReliever],
        r.[OrderFormat]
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
    lp.[OrderFormat]                AS OrderFormat,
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