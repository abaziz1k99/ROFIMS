/* =============================================================================
   ROFIMS - New / Inter Posting Remark Routing - COMPLETE DEPLOYMENT
   =============================================================================
   ONE FILE: includes the split/merge prerequisites, remark-routing schema,
   backfills, constraints/indexes, all nine updated SQL definitions, and history
   view refresh. No other SQL files or SQLCMD mode are needed.

   HOW TO RUN IN SSMS
     1. Open this file and select your ROFIMS database in the database dropdown.
     2. Execute the ENTIRE file (F5), including both sections, in one connection.
     3. Check the Messages tab for errors before restarting the rebuilt API and
        deploying the updated frontend.

   Test on a database copy first. Existing ROFIMS base tables/views are required.
   The scripts are rerunnable. Historical types are not inferred; already joined
   history/confidential entries are not rewritten.

   SECTION A: Posting order split/merge prerequisites and dependent views/menus.
   SECTION B: New joinee and inter-posting remark routing and the final updated view/SP definitions.
   The second section intentionally replaces overlapping definitions from A.

   Generated from:
     rab.Api/Migrations/Deploy_PostingOrderSplitMerge.sql
     rab.Api/Migrations/Deploy_NewJoineeRemarkRouting.sql
   ============================================================================= */

PRINT N'=== SECTION A: split/merge prerequisites ===';
GO

/* =============================================================================
   ROFIMS — Split / Merge Posting Orders (Notesheet ↔ Office Order, many-to-many)
   -----------------------------------------------------------------------------
   Plan: PostingOrder-SplitMerge-Plan.md

   1. PostingOrderDetail.NoteSheetId (FK → NoteSheetInfo) — the member's SOURCE
      notesheet, so one order can hold members of several notesheets (merge) and
      one notesheet can feed several orders (split). Backfilled from
      PostingOrderMaster.NoteSheetId, which stays as the order's PRIMARY notesheet.
   2. UX_PostingOrderDetail_NoteSheet_Employee — a notesheet member can be on only
      one (active) posting-order line.
   3. NoteSheetInfo.IsPostingOrderClosed — set to 1 ONCE, when the column is first
      added, for every notesheet that already has an order, so old notesheets do not
      reappear in the generate dropdowns because of members dropped under the old rules.
   4. Views / SP re-created to resolve the member's source notesheet with
      COALESCE(pd.NoteSheetId, pm.NoteSheetId):
        vw_PostingOrderWithEmployees, vw_NewPostingOrderWithEmployees,
        vw_PendingPostingJoining, vw_EmployeePostingProcessingStatus,
        usp_GetEmployeeNoteSheetProcessingList
      (the standalone copies in rab.Data/Sql are kept in sync).
   5. Menus: /posting/posting-order-split-merge and
      /posting/inter-posting-order-split-merge, cloned (incl. every role's
      permissions) from the existing posting-order-generate menus.

   HOW TO RUN
     SSMS : open this file, pick the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -i Deploy_PostingOrderSplitMerge.sql
     Run it on a TEST database first.

   Safe to re-run: every column / constraint / index / menu is added only when
   missing; the IsPostingOrderClosed backfill runs only when the column is created.

   AFTER RUNNING: restart the API so it serves the rebuilt code.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/5: PostingOrderDetail.NoteSheetId ---';
GO

IF COL_LENGTH('dbo.PostingOrderDetail', 'NoteSheetId') IS NULL
BEGIN
    ALTER TABLE dbo.PostingOrderDetail ADD NoteSheetId INT NULL;
    PRINT 'PostingOrderDetail.NoteSheetId added';
END
ELSE
    PRINT 'PostingOrderDetail.NoteSheetId already exists — skipped';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PostingOrderDetail_NoteSheetInfo')
BEGIN
    ALTER TABLE dbo.PostingOrderDetail
        ADD CONSTRAINT FK_PostingOrderDetail_NoteSheetInfo
        FOREIGN KEY (NoteSheetId) REFERENCES dbo.NoteSheetInfo (NoteSheetId);
    PRINT 'FK_PostingOrderDetail_NoteSheetInfo added';
END
ELSE
    PRINT 'FK_PostingOrderDetail_NoteSheetInfo already exists — skipped';
GO

-- Backfill: every existing line came from its order's (single) notesheet.
UPDATE pd
SET    pd.NoteSheetId = pm.NoteSheetId
FROM   dbo.PostingOrderDetail pd
INNER JOIN dbo.PostingOrderMaster pm ON pm.Id = pd.PostingOrderMasterId
WHERE  pd.NoteSheetId IS NULL;
PRINT CONCAT('PostingOrderDetail.NoteSheetId backfilled: ', @@ROWCOUNT, ' row(s)');
GO

PRINT '--- Step 2/5: UX_PostingOrderDetail_NoteSheet_Employee ---';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_PostingOrderDetail_NoteSheet_Employee'
                 AND object_id = OBJECT_ID('dbo.PostingOrderDetail'))
BEGIN
    -- Legacy data may already hold a member twice for one notesheet. Report and skip
    -- instead of failing; clean the rows listed below and re-run.
    IF EXISTS (SELECT 1 FROM dbo.PostingOrderDetail
               WHERE NoteSheetId IS NOT NULL AND IsDeleted = 0
               GROUP BY NoteSheetId, EmployeeId HAVING COUNT(*) > 1)
    BEGIN
        SELECT NoteSheetId, EmployeeId, COUNT(*) AS ActiveLines,
               STRING_AGG(CAST(PostingOrderMasterId AS NVARCHAR(20)), ',') AS PostingOrderMasterIds
        FROM dbo.PostingOrderDetail
        WHERE NoteSheetId IS NOT NULL AND IsDeleted = 0
        GROUP BY NoteSheetId, EmployeeId
        HAVING COUNT(*) > 1;
        RAISERROR('Duplicate active (NoteSheetId, EmployeeId) lines exist (listed above). UX_PostingOrderDetail_NoteSheet_Employee NOT created — fix them and re-run.', 10, 1) WITH NOWAIT;
    END
    ELSE
    BEGIN
        -- Removed (soft-deleted) lines are excluded so a removed member can be re-added.
        CREATE UNIQUE NONCLUSTERED INDEX UX_PostingOrderDetail_NoteSheet_Employee
            ON dbo.PostingOrderDetail (NoteSheetId, EmployeeId)
            WHERE NoteSheetId IS NOT NULL AND IsDeleted = 0;
        PRINT 'UX_PostingOrderDetail_NoteSheet_Employee created';
    END
END
ELSE
    PRINT 'UX_PostingOrderDetail_NoteSheet_Employee already exists — skipped';
GO

PRINT '--- Step 3/5: NoteSheetInfo.IsPostingOrderClosed ---';
GO

IF COL_LENGTH('dbo.NoteSheetInfo', 'IsPostingOrderClosed') IS NULL
BEGIN
    ALTER TABLE dbo.NoteSheetInfo
        ADD IsPostingOrderClosed BIT NOT NULL
        CONSTRAINT DF_NoteSheetInfo_IsPostingOrderClosed DEFAULT (0);
    PRINT 'NoteSheetInfo.IsPostingOrderClosed added';

    -- One-time freeze (only when the column is created): notesheets that already have
    -- an order keep the old "one order per notesheet" rule. Dynamic SQL because the
    -- column does not exist when this batch is compiled.
    EXEC (N'
        UPDATE ns
        SET    ns.IsPostingOrderClosed = 1
        FROM   dbo.NoteSheetInfo ns
        WHERE  EXISTS (SELECT 1 FROM dbo.PostingOrderMaster pm
                       WHERE pm.NoteSheetId = ns.NoteSheetId AND pm.IsDeleted = 0);
        PRINT CONCAT(''IsPostingOrderClosed = 1 set on '', @@ROWCOUNT, '' notesheet(s)'');');
END
ELSE
    PRINT 'NoteSheetInfo.IsPostingOrderClosed already exists — skipped (no backfill)';
GO

PRINT '--- Step 4/5: views + stored procedure ---';
GO

-- ===== vw_PostingOrderWithEmployees (copy of rab.Data/Sql/vw_PostingOrderWithEmployees.sql) =====
-- View: PostingOrderMaster + PostingOrderDetail + NoteSheetInfo + DraftPostingDetail/DraftInterPostingDetail + vw_EmployeeList
-- Provides all data needed for Posting Order preview/export in a single query.
-- Includes EN/BN columns, districts (via AddressInfo), transfer unit (via DraftPostingDetail or DraftInterPostingDetail).
-- PreviousRabUnits uses STRING_AGG from PreviousRABServiceInfo.
-- Run in SSMS after vw_EmployeeList.sql and vw_DraftPostingWithEmployees.sql

-- Choose the remark source for the schema installed on this database.
DECLARE @RemarkViewSql NVARCHAR(MAX) = N'CREATE OR ALTER VIEW [dbo].[vw_PostingOrderWithEmployees] AS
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
    e_mo.[SendingRemark],

    -- ── Transfer unit (from DraftPostingDetail or DraftInterPostingDetail) ─────────────
    COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId]) AS TransferRabUnitId,
    CONCAT_WS('', '', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS('', '', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,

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
-- Split / merge: join the member''s SOURCE notesheet (detail row), falling back to the
-- order''s primary notesheet for rows written before PostingOrderDetail.NoteSheetId existed.
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = COALESCE(pd.[NoteSheetId], pm.[NoteSheetId])

-- DraftPostingDetail (for TransferRabUnitId when PostingType = NewPosting) — match by DraftPostingMasterId + EmployeeId
LEFT JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND dd.[EmployeeId] = pd.[EmployeeId]

-- DraftInterPostingDetail (for TransferRabUnitId when PostingType = InterPosting) — match by DraftInterPostingMasterId + EmployeeId
LEFT JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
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
        STRING_AGG(cc_u.[CodeValueEN], '', '') AS UnitNamesEN,
        STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), '', '') AS UnitNamesBN
    FROM [dbo].[RABUnitAOR] aor
    INNER JOIN [dbo].[CommonCode] cc_u
        ON cc_u.[CodeId] = aor.[RABUnitId]
       AND cc_u.[CodeType] = N''RabUnit''
    WHERE aor.[Status] = 1
      AND COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) IS NOT NULL
      AND '','' + aor.[DistrictIds] + '','' LIKE ''%,'' + CAST(COALESCE(e_mo.[LastMotherUnitDistrictId], mo_direct.[DistrictId]) AS NVARCHAR(20)) + '',%''
) aor_mo

-- Special qualifications (comma-separated CommonCode ids → resolved names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], '', '') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), '', '') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e_mo.[SpecialQualifications], '''') AS NVARCHAR(MAX)), '','') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N''SpecialQualification''
    WHERE LTRIM(RTRIM(sq.value)) <> ''''
) spec_qual

-- Professional qualifications (PersonalInfo, comma-separated CommonCode ids → names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_pq.[CodeValueEN], '', '') AS NamesEN,
        STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), '', '') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pinfo.[ProfessionalQualification], '''') AS NVARCHAR(MAX)), '','') AS pq
    INNER JOIN [dbo].[CommonCode] cc_pq
        ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
       AND cc_pq.[CodeType] = N''ProfessionalQualification''
    WHERE LTRIM(RTRIM(pq.value)) <> ''''
) prof_qual

-- Gallantry awards / decorations (PersonalInfo.Awards, comma-separated CommonCode ids → names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_dec.[CodeValueEN], '', '') AS NamesEN,
        STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), '', '') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pinfo.[Awards], '''') AS NVARCHAR(MAX)), '','') AS aw
    INNER JOIN [dbo].[CommonCode] cc_dec
        ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
       AND cc_dec.[CodeType] = N''Decoration''
    WHERE LTRIM(RTRIM(aw.value)) <> ''''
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
      AND [LocationType] = N''Permanent''
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_perm
LEFT JOIN [dbo].[CommonCode] cc_perm
    ON cc_perm.[CodeId] = addr_perm.[DistrictType]
   AND cc_perm.[CodeType] = N''District''

-- Spouse permanent address
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = pd.[EmployeeId]
      AND [LocationType] IN (N''SpousePermanent'', N''WifePermanent'')
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_sp
LEFT JOIN [dbo].[CommonCode] cc_sp_dist
    ON cc_sp_dist.[CodeId] = addr_sp.[DistrictType]
   AND cc_sp_dist.[CodeType] = N''District''

-- Previous RAB service units (all records for the employee)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_u.[CodeValueEN], '', '') AS UnitNamesEN,
        STRING_AGG(COALESCE(cc_u.[CodeValueBN], cc_u.[CodeValueEN]), '', '') AS UnitNamesBN
    FROM [dbo].[PreviousRABServiceInfo] p
    INNER JOIN [dbo].[CommonCode] cc_u
        ON cc_u.[CodeId] = p.[RABUnitCodeId]
       AND (cc_u.[CodeType] = N''RABUNIT'' OR cc_u.[CodeType] = N''RabUnit'')
    WHERE p.[EmployeeID] = pd.[EmployeeId]
) prev_rab

WHERE pm.[IsDeleted] = 0;';
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkCapturedAt') IS NOT NULL
BEGIN
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'e_mo.[SendingRemark],',
        N'CASE WHEN ns.[NoteSheetType] = N''NewPosting'' THEN dd.[SendingRemark] ELSE e_mo.[SendingRemark] END AS SendingRemark,
    CASE WHEN ns.[NoteSheetType] = N''NewPosting'' THEN dd.[SendingRemarkType] END AS SendingRemarkType,');
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]',
        N'ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId] AND ns.[NoteSheetType] = N''NewPosting''');
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]',
        N'ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId] AND ns.[NoteSheetType] = N''InterPosting''');
END;
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkCapturedAt') IS NOT NULL
BEGIN
    SET @RemarkViewSql = REPLACE(@RemarkViewSql,
        N'COALESCE(dd.[Remarks], did.[Remarks]) AS NoteSheetRemarks,',
        N'COALESCE(dd.[Remarks], did.[Remarks]) AS NoteSheetRemarks,
    did.[InterPostingRemark], did.[InterPostingRemarkType],');
END;
EXEC sys.sp_executesql @RemarkViewSql;

GO

GO
PRINT 'vw_PostingOrderWithEmployees re-created';
GO

-- ===== vw_NewPostingOrderWithEmployees (copy of rab.Data/Sql/vw_NewPostingOrderWithEmployees.sql) =====
-- Optimized view for posting-order-preview page.
-- FLATTENED: No nested views (vw_EmployeeList, vw_ServingMemberFilter eliminated).
-- Each base table (EmployeeInfo, PersonalInfo, MotherOrg, PreviousRABServiceInfo, AddressInfo) is joined exactly ONCE.
-- Includes approval columns directly from PostingOrderMaster.

-- Choose the remark source for the schema installed on this database.
DECLARE @RemarkViewSql NVARCHAR(MAX) = N'CREATE OR ALTER VIEW [dbo].[vw_NewPostingOrderWithEmployees] AS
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
    e.[SendingRemark],
    e.[InterPostingRemark],

    -- ── Transfer unit ───────────────────────────────────────
    COALESCE(dd.[TransferRabUnitId], did.[TransferRabUnitId]) AS TransferRabUnitId,
    CONCAT_WS('', '', cc_tu_p5.[CodeValueEN], cc_tu_p4.[CodeValueEN], cc_tu_p3.[CodeValueEN], cc_tu_p2.[CodeValueEN], cc_tu_p1.[CodeValueEN], cc_tu.[CodeValueEN]) AS TransferRabUnitName,
    CONCAT_WS('', '', COALESCE(cc_tu_p5.[CodeValueBN], cc_tu_p5.[CodeValueEN]), COALESCE(cc_tu_p4.[CodeValueBN], cc_tu_p4.[CodeValueEN]), COALESCE(cc_tu_p3.[CodeValueBN], cc_tu_p3.[CodeValueEN]), COALESCE(cc_tu_p2.[CodeValueBN], cc_tu_p2.[CodeValueEN]), COALESCE(cc_tu_p1.[CodeValueBN], cc_tu_p1.[CodeValueEN]), COALESCE(cc_tu.[CodeValueBN], cc_tu.[CodeValueEN])) AS TransferRabUnitNameBN,
    -- HQ destination flag: the transfer unit''s top-level ancestor has the smallest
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
    -- Corps code (EmployeeInfo.Branch) + the employee''s top-level Mother Organization.
    -- Used to resolve the Corps Office (basic-setup/corps-office) scoped to the
    -- employee''s OWN mother org, so no other org''s office is pulled in by name.
    e.[Branch]                  AS CorpsId,
    COALESCE(mo.[ParentOrg], mo.[OrgId], e.[OrgId]) AS MotherOrgId,
    -- Employee''s Member Type (EmployeeType CommonCode). The Corps Office অনুলিপি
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
    -- under the rank in the posting order (matches the notesheet''s পদবি column).
    spec_qual.QualNamesEN       AS SpecialQualifications,
    spec_qual.QualNamesBN       AS SpecialQualificationsBN,
    mo.[OrgNameEN]              AS MotherUnitName,
    mo.[OrgNameBN]              AS MotherUnitNameBN,
    -- পূর্ববতী কর্মস্থলের জেলা: EmployeeInfo.LastMotherUnitDistrictId (MotherOrg
    -- fallback) — rendered after the mother-unit name, comma-separated. Police members
    -- are the exception: no district is appended for them. The unit name itself is
    -- never altered — this only returns NULL so the UI has nothing to append.
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = ''Police'' THEN NULL
         ELSE cc_mo_dist.[CodeValueEN] END AS MotherUnitDistrictName,
    CASE WHEN COALESCE(mo_root.[OrgNameEN], mo.[OrgNameEN]) = ''Police'' THEN NULL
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
    -- seniority, then by RankSortOrder (the member''s own mother-org rank ladder).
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

    -- পূর্ববতী কর্মস্থল অংশ ২ (inter posting): ''/''-joined chain of the member''s full RAB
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
-- Split / merge: join the member''s SOURCE notesheet (detail row), falling back to the
-- order''s primary notesheet for rows written before PostingOrderDetail.NoteSheetId existed.
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = COALESCE(pd.[NoteSheetId], pm.[NoteSheetId])

-- DraftPostingDetail (TransferRabUnitId for NewPosting)
LEFT JOIN [dbo].[DraftPostingDetail] dd
    ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
   AND dd.[EmployeeId] = pd.[EmployeeId]

-- DraftInterPostingDetail (TransferRabUnitId for InterPosting)
LEFT JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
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
   AND cc_mo_dist.[CodeType] = N''District''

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
   AND cc_prefix.[CodeType] = N''Prefix''
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = e.[Rank]
   AND cc_rank.[CodeType] = N''MotherOrgRank''
LEFT JOIN [dbo].[CommonCode] cc_corps
    ON cc_corps.[CodeId] = e.[Branch]
   AND cc_corps.[CodeType] = N''Corps''
LEFT JOIN [dbo].[CommonCode] cc_trade
    ON cc_trade.[CodeId] = e.[Trade]
   AND cc_trade.[CodeType] = N''Trade''

-- ── RAB-equivalent rank: MotherOrgRank → RankEquivalent → EquivalentName CommonCode ──
OUTER APPLY (
    SELECT TOP (1) re.[EquivalentNameID]
    FROM [dbo].[RankEquivalent] re
    WHERE re.[MotherOrgRankId] = e.[Rank]
    ORDER BY re.[SortOrder], re.[EquivalentNameID]
) rabrank
LEFT JOIN [dbo].[CommonCode] cc_rabrank
    ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
   AND cc_rabrank.[CodeType] = N''EquivalentName''

-- ── নিজ জেলা (Permanent) ─────────────────────────────────────
OUTER APPLY (
    SELECT TOP (1) cc.[CodeValueEN] AS DistrictEN, cc.[CodeValueBN] AS DistrictBN
    FROM [dbo].[AddressInfo] a
    INNER JOIN [dbo].[CommonCode] cc ON cc.[CodeId] = a.[DistrictType] AND cc.[CodeType] = N''District''
    WHERE a.[EmployeeID] = pd.[EmployeeId] AND a.[Active] = 1 AND a.[LocationType] = N''Permanent''
    ORDER BY a.[AddressId] DESC
) addr_perm

-- ── Professional Qualification (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_pq.[CodeValueEN], '', '') AS NamesEN,
        STRING_AGG(COALESCE(cc_pq.[CodeValueBN], cc_pq.[CodeValueEN]), '', '') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[ProfessionalQualification], '''') AS NVARCHAR(MAX)), '','') AS pq
    INNER JOIN [dbo].[CommonCode] cc_pq
        ON cc_pq.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
       AND cc_pq.[CodeType] = N''ProfessionalQualification''
    WHERE LTRIM(RTRIM(pq.value)) <> ''''
) prof_qual

-- ── Gallantry Awards / Decoration (multi-value CommonCode ids on PersonalInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_dec.[CodeValueEN], '', '') AS NamesEN,
        STRING_AGG(COALESCE(cc_dec.[CodeValueBN], cc_dec.[CodeValueEN]), '', '') AS NamesBN
    FROM STRING_SPLIT(CAST(ISNULL(pi.[Awards], '''') AS NVARCHAR(MAX)), '','') AS gw
    INNER JOIN [dbo].[CommonCode] cc_dec
        ON cc_dec.[CodeId] = TRY_CAST(LTRIM(RTRIM(gw.value)) AS INT)
       AND cc_dec.[CodeType] = N''Decoration''
    WHERE LTRIM(RTRIM(gw.value)) <> ''''
) gallantry

-- ── Special Qualifications / পদবি বিবরণ (multi-value CommonCode ids on EmployeeInfo) ──
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.[CodeValueEN], '', '') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.[CodeValueBN], cc_sq.[CodeValueEN]), '', '') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e.[SpecialQualifications], '''') AS NVARCHAR(MAX)), '','') AS sq
    INNER JOIN [dbo].[CommonCode] cc_sq
        ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
       AND cc_sq.[CodeType] = N''SpecialQualification''
    WHERE LTRIM(RTRIM(sq.value)) <> ''''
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
-- deepest node of every PreviousRABServiceInfo posting, ''/''-joined, oldest→present
-- (ServiceFrom ascending; the currently-active posting forced last).
OUTER APPLY (
    SELECT
        STRING_AGG(x.deepestEN, ''/ '') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainEN,
        STRING_AGG(x.deepestBN, ''/ '') WITHIN GROUP (ORDER BY x.sortActive, x.ServiceFrom, x.PreviousRABServiceID) AS ChainBN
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
            ON cc_pun.[CodeId] = prs.[RABUnitCodeId]       AND (cc_pun.[CodeType] = N''RABUNIT'' OR cc_pun.[CodeType] = N''RabUnit'')
        LEFT JOIN [dbo].[CommonCode] cc_pwg
            ON cc_pwg.[CodeId] = prs.[RABWingCodeId]       AND cc_pwg.[CodeType] = N''RabWing''
        LEFT JOIN [dbo].[CommonCode] cc_pbr
            ON cc_pbr.[CodeId] = prs.[RABBranchCodeId]     AND cc_pbr.[CodeType] = N''RabBranch''
        LEFT JOIN [dbo].[CommonCode] cc_psb
            ON cc_psb.[CodeId] = prs.[RABSubBranchCodeId]  AND cc_psb.[CodeType] = N''RabSubBranch''
        LEFT JOIN [dbo].[CommonCode] cc_pse
            ON cc_pse.[CodeId] = prs.[RABSectionCodeId]    AND cc_pse.[CodeType] = N''RabSection''
        LEFT JOIN [dbo].[CommonCode] cc_pss
            ON cc_pss.[CodeId] = prs.[RABSubSectionCodeId] AND cc_pss.[CodeType] = N''RabSubSection''
        WHERE prs.[EmployeeID] = pd.[EmployeeId]
    ) x
) prev_rab

-- Smallest RabUnit SortOrder = RAB HQ (single-row scalar; used by the TransferIsHq flag).
CROSS JOIN (
    SELECT MIN([SortOrder]) AS HqSortOrder
    FROM [dbo].[CommonCode]
    WHERE [CodeType] IN (N''RabUnit'', N''RABUNIT'') AND [Status] = 1
) hq

WHERE pm.[IsDeleted] = 0;';
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkCapturedAt') IS NOT NULL
BEGIN
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'e.[SendingRemark],',
        N'CASE WHEN ns.[NoteSheetType] = N''NewPosting'' THEN dd.[SendingRemark] ELSE e.[SendingRemark] END AS SendingRemark,
    CASE WHEN ns.[NoteSheetType] = N''NewPosting'' THEN dd.[SendingRemarkType] END AS SendingRemarkType,');
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId]',
        N'ON dd.[DraftPostingMasterId] = ns.[DraftPostingMasterId] AND ns.[NoteSheetType] = N''NewPosting''');
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]',
        N'ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId] AND ns.[NoteSheetType] = N''InterPosting''');
END;
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkCapturedAt') IS NOT NULL
BEGIN
    SET @RemarkViewSql = REPLACE(@RemarkViewSql, N'e.[InterPostingRemark],',
        N'did.[InterPostingRemark], did.[InterPostingRemarkType],');
END;
EXEC sys.sp_executesql @RemarkViewSql;

GO

GO
PRINT 'vw_NewPostingOrderWithEmployees re-created';
GO

-- ===== vw_PendingPostingJoining (copy of rab.Data/Sql/vw_PendingPostingJoining.sql) =====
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

GO
PRINT 'vw_PendingPostingJoining re-created';
GO

-- ===== vw_EmployeePostingProcessingStatus (copy of rab.Data/Sql/vw_EmployeePostingProcessingStatus.sql) =====
-- View: vw_EmployeePostingProcessingStatus
-- Returns New Posting and Inter Posting processing status per employee.
-- NULL step = not in any flow OR flow is complete (posting order generated AND received).
-- Terminal "exit" states are surfaced (non-null) so a profile can show them:
--   PostingOrderCancelled  – the whole posting order was cancelled (master ApprovalStatus = 'cancel')
--   JoiningCancelled       – the member's joining was cancelled from Pending Posting Joining
--                            (PostingOrderDetail.JoinStatus = 'Cancel', row still present)
--   RemovedFromPosting     – the member was removed from the posting order in edit mode
--                            (PostingOrderDetail soft-deleted)
CREATE OR ALTER VIEW [dbo].[vw_EmployeePostingProcessingStatus]
AS
WITH NewPostingCTE AS (
    SELECT
        dpd.EmployeeId,
        ns.NoteSheetNo,
        ns.CurrentStatus AS NoteSheetCurrentStatus,
        ns.FinalApprovalStatus,
        COALESCE(pod.PostingOrderId, po.Id) AS PostingOrderId,
        COALESCE(pod.ApprovalStatus, po.ApprovalStatus) AS PostingOrderApprovalStatus,
        pod.JoinStatus AS PostingOrderJoinStatus,
        pod.IsDeleted AS PostingOrderDetailDeleted,
        pr.ReceiveStatus,
        ROW_NUMBER() OVER (PARTITION BY dpd.EmployeeId ORDER BY dpm.CreatedDate DESC) AS rn
    FROM [dbo].[DraftPostingDetail] dpd
    INNER JOIN [dbo].[DraftPostingMaster] dpm ON dpm.Id = dpd.DraftPostingMasterId
    LEFT JOIN [dbo].[NoteSheetInfo] ns
        ON ns.DraftPostingMasterId = dpm.Id
        AND ns.NoteSheetType = N'NewPosting'
        AND ns.IsDeleted = 0
    -- Member's line on a posting order generated from THIS notesheet. Split / merge:
    -- a notesheet can feed several orders, so match the detail row's source notesheet
    -- (falls back to the order's primary notesheet for rows written before
    -- PostingOrderDetail.NoteSheetId existed). Prefer the active (non-deleted) row;
    -- fall back to the most recent removed row so removals are detectable.
    OUTER APPLY (
        SELECT TOP (1) m.Id AS PostingOrderId, m.ApprovalStatus, d.JoinStatus, d.IsDeleted
        FROM [dbo].[PostingOrderDetail] d
        INNER JOIN [dbo].[PostingOrderMaster] m
            ON m.Id = d.PostingOrderMasterId
           AND m.IsDeleted = 0
           AND m.PostingType IN (N'NewPosting', N'New')   -- stored value is 'NewPosting'; 'New' kept for legacy rows
        WHERE d.EmployeeId = dpd.EmployeeId
          AND COALESCE(d.NoteSheetId, m.NoteSheetId) = ns.NoteSheetId
        ORDER BY d.IsDeleted ASC, d.Id DESC
    ) pod
    -- Closed (pre split/merge) notesheet: a member not on its order is still counted as
    -- "order generated", exactly as before — the notesheet never reopens.
    OUTER APPLY (
        SELECT TOP (1) m.Id, m.ApprovalStatus
        FROM [dbo].[PostingOrderMaster] m
        WHERE pod.PostingOrderId IS NULL
          AND ns.IsPostingOrderClosed = 1
          AND m.NoteSheetId = ns.NoteSheetId
          AND m.PostingType IN (N'NewPosting', N'New')
          AND m.IsDeleted = 0
        ORDER BY m.Id DESC
    ) po
    LEFT JOIN [dbo].[PostingReceive] pr
        ON pr.EmployeeId = dpd.EmployeeId
        AND pr.DraftPostingMasterId = dpm.Id
),
InterPostingCTE AS (
    SELECT
        dipd.EmployeeId,
        ns.NoteSheetNo,
        ns.CurrentStatus AS NoteSheetCurrentStatus,
        ns.FinalApprovalStatus,
        COALESCE(pod.PostingOrderId, po.Id) AS PostingOrderId,
        COALESCE(pod.ApprovalStatus, po.ApprovalStatus) AS PostingOrderApprovalStatus,
        pod.JoinStatus AS PostingOrderJoinStatus,
        pod.IsDeleted AS PostingOrderDetailDeleted,
        pr.ReceiveStatus,
        ROW_NUMBER() OVER (PARTITION BY dipd.EmployeeId ORDER BY dipm.CreatedDate DESC) AS rn
    FROM [dbo].[DraftInterPostingDetail] dipd
    INNER JOIN [dbo].[DraftInterPostingMaster] dipm ON dipm.Id = dipd.DraftInterPostingMasterId
    LEFT JOIN [dbo].[NoteSheetInfo] ns
        ON ns.DraftPostingMasterId = dipm.Id
        AND ns.NoteSheetType = N'InterPosting'
        AND ns.IsDeleted = 0
    -- Member's line on a posting order generated from THIS notesheet. Split / merge:
    -- a notesheet can feed several orders, so match the detail row's source notesheet
    -- (falls back to the order's primary notesheet for rows written before
    -- PostingOrderDetail.NoteSheetId existed). Prefer the active (non-deleted) row;
    -- fall back to the most recent removed row so removals are detectable.
    OUTER APPLY (
        SELECT TOP (1) m.Id AS PostingOrderId, m.ApprovalStatus, d.JoinStatus, d.IsDeleted
        FROM [dbo].[PostingOrderDetail] d
        INNER JOIN [dbo].[PostingOrderMaster] m
            ON m.Id = d.PostingOrderMasterId
           AND m.IsDeleted = 0
           AND m.PostingType IN (N'InterPosting', N'Inter')   -- stored value is 'InterPosting'; 'Inter' kept for legacy rows
        WHERE d.EmployeeId = dipd.EmployeeId
          AND COALESCE(d.NoteSheetId, m.NoteSheetId) = ns.NoteSheetId
        ORDER BY d.IsDeleted ASC, d.Id DESC
    ) pod
    -- Closed (pre split/merge) notesheet: a member not on its order is still counted as
    -- "order generated", exactly as before — the notesheet never reopens.
    OUTER APPLY (
        SELECT TOP (1) m.Id, m.ApprovalStatus
        FROM [dbo].[PostingOrderMaster] m
        WHERE pod.PostingOrderId IS NULL
          AND ns.IsPostingOrderClosed = 1
          AND m.NoteSheetId = ns.NoteSheetId
          AND m.PostingType IN (N'InterPosting', N'Inter')
          AND m.IsDeleted = 0
        ORDER BY m.Id DESC
    ) po
    LEFT JOIN [dbo].[PostingReceive] pr
        ON pr.EmployeeId = dipd.EmployeeId
        AND pr.DraftPostingMasterId = dipm.Id
),
EmployeeIds AS (
    SELECT EmployeeId FROM [dbo].[DraftPostingDetail]
    UNION
    SELECT EmployeeId FROM [dbo].[DraftInterPostingDetail]
)
SELECT
    e.EmployeeId,
    -- New Posting
    CASE
        WHEN np.EmployeeId IS NULL THEN NULL
        WHEN np.PostingOrderId IS NOT NULL AND np.ReceiveStatus = 'Received' THEN NULL
        -- Cancelled note-sheet: member is out of the flow (draft row kept for history).
        WHEN np.NoteSheetCurrentStatus = 'cancel' THEN NULL
        WHEN np.PostingOrderApprovalStatus = 'cancel' THEN 'PostingOrderCancelled'
        WHEN np.PostingOrderJoinStatus = 'Cancel' AND np.PostingOrderDetailDeleted = 0 THEN 'JoiningCancelled'
        WHEN np.PostingOrderDetailDeleted = 1 THEN 'RemovedFromPosting'
        WHEN np.PostingOrderId IS NOT NULL AND np.PostingOrderApprovalStatus = 'approve' THEN 'PostingOrderApproved'
        WHEN np.PostingOrderId IS NOT NULL THEN 'PostingOrderGenerated'
        WHEN np.FinalApprovalStatus = 'approve' THEN 'NoteSheetApproved'
        WHEN np.NoteSheetCurrentStatus = 'final_approval' THEN 'NoteSheetFinalApproval'
        WHEN np.NoteSheetCurrentStatus = 'recommender' THEN 'NoteSheetRecommender'
        WHEN np.NoteSheetCurrentStatus = 'initiator' THEN 'NoteSheetInitiator'
        WHEN np.NoteSheetCurrentStatus = 'draft' THEN 'NoteSheetDraft'
        ELSE 'DraftPosting'
    END AS NewPostingStep,
    np.NoteSheetNo AS NewPostingNoteSheetNo,
    np.NoteSheetCurrentStatus AS NewPostingNoteSheetStatus,
    CAST(CASE WHEN np.PostingOrderId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS NewPostingForceOrderGenerated,
    CAST(CASE WHEN np.PostingOrderId IS NOT NULL AND np.PostingOrderApprovalStatus = 'approve' THEN 1 ELSE 0 END AS BIT) AS NewPostingForceOrderApproved,
    CAST(CASE WHEN np.ReceiveStatus = 'Received' THEN 1 ELSE 0 END AS BIT) AS NewPostingOrderReceived,
    -- Inter Posting
    CASE
        WHEN ip.EmployeeId IS NULL THEN NULL
        WHEN ip.PostingOrderId IS NOT NULL AND ip.ReceiveStatus = 'Received' THEN NULL
        -- Cancelled note-sheet: member is out of the flow (draft row kept for history).
        WHEN ip.NoteSheetCurrentStatus = 'cancel' THEN NULL
        WHEN ip.PostingOrderApprovalStatus = 'cancel' THEN 'PostingOrderCancelled'
        WHEN ip.PostingOrderJoinStatus = 'Cancel' AND ip.PostingOrderDetailDeleted = 0 THEN 'JoiningCancelled'
        WHEN ip.PostingOrderDetailDeleted = 1 THEN 'RemovedFromPosting'
        WHEN ip.PostingOrderId IS NOT NULL AND ip.PostingOrderApprovalStatus = 'approve' THEN 'PostingOrderApproved'
        WHEN ip.PostingOrderId IS NOT NULL THEN 'PostingOrderGenerated'
        WHEN ip.FinalApprovalStatus = 'approve' THEN 'NoteSheetApproved'
        WHEN ip.NoteSheetCurrentStatus = 'final_approval' THEN 'NoteSheetFinalApproval'
        WHEN ip.NoteSheetCurrentStatus = 'recommender' THEN 'NoteSheetRecommender'
        WHEN ip.NoteSheetCurrentStatus = 'initiator' THEN 'NoteSheetInitiator'
        WHEN ip.NoteSheetCurrentStatus = 'draft' THEN 'NoteSheetDraft'
        ELSE 'DraftInterPosting'
    END AS InterPostingStep,
    ip.NoteSheetNo AS InterPostingNoteSheetNo,
    ip.NoteSheetCurrentStatus AS InterPostingNoteSheetStatus,
    CAST(CASE WHEN ip.PostingOrderId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS InterPostingForceOrderGenerated,
    CAST(CASE WHEN ip.PostingOrderId IS NOT NULL AND ip.PostingOrderApprovalStatus = 'approve' THEN 1 ELSE 0 END AS BIT) AS InterPostingForceOrderApproved,
    CAST(CASE WHEN ip.ReceiveStatus = 'Received' THEN 1 ELSE 0 END AS BIT) AS InterPostingOrderReceived
FROM EmployeeIds e
LEFT JOIN NewPostingCTE np ON np.EmployeeId = e.EmployeeId AND np.rn = 1
LEFT JOIN InterPostingCTE ip ON ip.EmployeeId = e.EmployeeId AND ip.rn = 1;
GO

GO
PRINT 'vw_EmployeePostingProcessingStatus re-created';
GO

-- ===== usp_GetEmployeeNoteSheetProcessingList (copy of rab.Data/Sql/usp_GetEmployeeNoteSheetProcessingList.sql) =====
-- =============================================================================
-- Stored Procedure: usp_GetEmployeeNoteSheetProcessingList
-- -----------------------------------------------------------------------------
-- Returns ONE unified list, for a single employee, of every note-sheet the
-- employee is involved in across all four note-sheet types, together with the
-- status of its downstream document.
--
-- Two document categories ("2 types"):
--   Posting      -> NewPosting / InterPosting  -> Posting Order (+ joining)
--   OfficeOrder  -> General / ExBDLeave        -> Office Order
--
-- Employee -> note-sheet linkage per type:
--   NewPosting    : NoteSheetInfo.DraftPostingMasterId = DraftPostingMaster.Id
--                   member = DraftPostingDetail.EmployeeId
--   InterPosting  : NoteSheetInfo.DraftPostingMasterId = DraftInterPostingMaster.Id
--                   member = DraftInterPostingDetail.EmployeeId
--   General       : NoteSheetReferenceEmployee.EmployeeId
--   ExBDLeave     : NoteSheetInfo.ExBdLeaveApplicationId
--                   -> ExBdLeaveApplication.ApplicantEmployeeId
--
-- Implementation note: built with temp tables + ROW_NUMBER (no OUTER APPLY /
-- correlated picks). Each stage is filtered to the single @EmployeeId first, so
-- the temp sets are tiny and every join is a plain equality join.
--
-- ProcessingStatus values:
--   Posting      : DraftPosting | NoteSheetDraft | NoteSheetInitiator |
--                  NoteSheetRecommender | NoteSheetFinalApproval | NoteSheetApproved |
--                  PostingOrderGenerated | PostingOrderApproved | RemovedFromPosting |
--                  JoiningCancelled | PostingOrderCancelled | Joined
--   OfficeOrder  : NoteSheetDraft | NoteSheetInitiator | NoteSheetRecommender |
--                  NoteSheetFinalApproval | NoteSheetApproved |
--                  OfficeOrderGenerated | OfficeOrderApproved | OfficeOrderCancelled
--
-- Lists the FULL history (one row per note-sheet involvement).
-- =============================================================================
CREATE OR ALTER PROCEDURE [dbo].[usp_GetEmployeeNoteSheetProcessingList]
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- -------------------------------------------------------------------------
    -- 0) Drop temp tables if they linger (defensive for re-entrant sessions)
    -- -------------------------------------------------------------------------
    IF OBJECT_ID('tempdb..#Sheets')      IS NOT NULL DROP TABLE #Sheets;
    IF OBJECT_ID('tempdb..#PostingOrder') IS NOT NULL DROP TABLE #PostingOrder;
    IF OBJECT_ID('tempdb..#PostingDetail') IS NOT NULL DROP TABLE #PostingDetail;
    IF OBJECT_ID('tempdb..#PostingReceive') IS NOT NULL DROP TABLE #PostingReceive;
    IF OBJECT_ID('tempdb..#OfficeOrder') IS NOT NULL DROP TABLE #OfficeOrder;

    -- -------------------------------------------------------------------------
    -- 1) #Sheets : every note-sheet involvement for this employee (all 4 types)
    --    NoteSheetId can be NULL for a NewPosting/InterPosting draft that has
    --    not generated its note-sheet yet (status = DraftPosting).
    -- -------------------------------------------------------------------------
    CREATE TABLE #Sheets (
        DocumentCategory          NVARCHAR(20)  NOT NULL,
        NoteSheetType             NVARCHAR(50)  NOT NULL,
        NoteSheetId               INT           NULL,
        EmployeeId                INT           NOT NULL,
        DraftMasterId             INT           NULL,   -- posting only (for PostingReceive)
        NoteSheetNo               NVARCHAR(200) NULL,
        NoteSheetDate             DATE          NULL,
        Subject                   NVARCHAR(450) NULL,
        NoteSheetCurrentStatus    NVARCHAR(20)  NULL,
        NoteSheetFinalApprovalStatus NVARCHAR(20) NULL,
        NoteSheetApprovedDate     DATETIMEOFFSET NULL,
        SortDate                  DATETIMEOFFSET NULL
    );

    -- NewPosting
    INSERT INTO #Sheets
    SELECT N'Posting', N'NewPosting', ns.NoteSheetId, dpd.EmployeeId, dpm.Id,
           ns.NoteSheetNo, ns.NoteSheetDate, ns.Subject,
           ns.CurrentStatus, ns.FinalApprovalStatus, ns.FinalApprovalApprovedDate,
           COALESCE(ns.CreatedDate, dpm.CreatedDate)
    FROM [dbo].[DraftPostingDetail] dpd
    INNER JOIN [dbo].[DraftPostingMaster] dpm ON dpm.Id = dpd.DraftPostingMasterId
    LEFT JOIN [dbo].[NoteSheetInfo] ns
        ON ns.DraftPostingMasterId = dpm.Id
        AND ns.NoteSheetType = N'NewPosting'
        AND ns.IsDeleted = 0
    WHERE dpd.EmployeeId = @EmployeeId;

    -- InterPosting
    INSERT INTO #Sheets
    SELECT N'Posting', N'InterPosting', ns.NoteSheetId, dipd.EmployeeId, dipm.Id,
           ns.NoteSheetNo, ns.NoteSheetDate, ns.Subject,
           ns.CurrentStatus, ns.FinalApprovalStatus, ns.FinalApprovalApprovedDate,
           COALESCE(ns.CreatedDate, dipm.CreatedDate)
    FROM [dbo].[DraftInterPostingDetail] dipd
    INNER JOIN [dbo].[DraftInterPostingMaster] dipm ON dipm.Id = dipd.DraftInterPostingMasterId
    LEFT JOIN [dbo].[NoteSheetInfo] ns
        ON ns.DraftPostingMasterId = dipm.Id
        AND ns.NoteSheetType = N'InterPosting'
        AND ns.IsDeleted = 0
    WHERE dipd.EmployeeId = @EmployeeId;

    -- General
    INSERT INTO #Sheets
    SELECT N'OfficeOrder', N'General', ns.NoteSheetId, re.EmployeeId, NULL,
           ns.NoteSheetNo, ns.NoteSheetDate, ns.Subject,
           ns.CurrentStatus, ns.FinalApprovalStatus, ns.FinalApprovalApprovedDate,
           ns.CreatedDate
    FROM [dbo].[NoteSheetReferenceEmployee] re
    INNER JOIN [dbo].[NoteSheetInfo] ns
        ON ns.NoteSheetId = re.NoteSheetId
        AND ns.NoteSheetType = N'General'
        AND ns.IsDeleted = 0
    WHERE re.EmployeeId = @EmployeeId;

    -- ExBDLeave
    INSERT INTO #Sheets
    SELECT N'OfficeOrder', N'ExBDLeave', ns.NoteSheetId, app.ApplicantEmployeeId, NULL,
           ns.NoteSheetNo, ns.NoteSheetDate, ns.Subject,
           ns.CurrentStatus, ns.FinalApprovalStatus, ns.FinalApprovalApprovedDate,
           ns.CreatedDate
    FROM [dbo].[ExBdLeaveApplication] app
    INNER JOIN [dbo].[NoteSheetInfo] ns
        ON ns.ExBdLeaveApplicationId = app.ExBdLeaveApplicationId
        AND ns.NoteSheetType = N'ExBDLeave'
        AND ns.IsDeleted = 0
    WHERE app.ApplicantEmployeeId = @EmployeeId
      AND app.IsDeleted = 0;

    CREATE CLUSTERED INDEX IX_Sheets_NoteSheetId ON #Sheets (NoteSheetId);

    -- -------------------------------------------------------------------------
    -- 2) #PostingOrder : preferred posting order per note-sheet
    --    (prefer non-cancelled, then latest). Set-based pick via ROW_NUMBER.
    --    Split / merge: a note-sheet can feed several orders, so the order that
    --    counts is the one holding THIS employee's line from that note-sheet
    --    (PostingOrderDetail.NoteSheetId, falling back to the order's primary
    --    note-sheet for older rows). A closed (pre split/merge) note-sheet keeps
    --    the old rule: any order of the note-sheet counts.
    -- -------------------------------------------------------------------------
    SELECT
        x.NoteSheetId,
        po.Id              AS PostingOrderId,
        po.PostingOrderNo,
        po.PostingOrderDate,
        po.Status,
        po.ApprovalStatus,
        rn = ROW_NUMBER() OVER (
                PARTITION BY x.NoteSheetId
                ORDER BY x.Pri, CASE WHEN po.ApprovalStatus = N'cancel' THEN 1 ELSE 0 END, po.Id DESC)
    INTO #PostingOrder
    FROM (
        SELECT COALESCE(d.NoteSheetId, m.NoteSheetId) AS NoteSheetId, m.Id AS MasterId, 0 AS Pri
        FROM [dbo].[PostingOrderDetail] d
        INNER JOIN [dbo].[PostingOrderMaster] m
            ON m.Id = d.PostingOrderMasterId AND m.IsDeleted = 0
        WHERE d.EmployeeId = @EmployeeId
        UNION ALL
        SELECT m.NoteSheetId, m.Id, 1
        FROM [dbo].[PostingOrderMaster] m
        INNER JOIN [dbo].[NoteSheetInfo] cns
            ON cns.NoteSheetId = m.NoteSheetId AND cns.IsPostingOrderClosed = 1
        WHERE m.IsDeleted = 0
    ) x
    INNER JOIN [dbo].[PostingOrderMaster] po
        ON po.Id = x.MasterId
    WHERE x.NoteSheetId IN (SELECT NoteSheetId FROM #Sheets
                            WHERE DocumentCategory = N'Posting' AND NoteSheetId IS NOT NULL);

    DELETE FROM #PostingOrder WHERE rn <> 1;
    CREATE CLUSTERED INDEX IX_PostingOrder_NoteSheetId ON #PostingOrder (NoteSheetId);

    -- -------------------------------------------------------------------------
    -- 3) #PostingDetail : this employee's line on each posting order
    --    (prefer active row, fall back to most recent removed row).
    -- -------------------------------------------------------------------------
    SELECT
        d.PostingOrderMasterId,
        d.JoinStatus,
        d.IsDeleted,
        rn = ROW_NUMBER() OVER (
                PARTITION BY d.PostingOrderMasterId
                ORDER BY d.IsDeleted ASC, d.Id DESC)
    INTO #PostingDetail
    FROM [dbo].[PostingOrderDetail] d
    WHERE d.EmployeeId = @EmployeeId
      AND d.PostingOrderMasterId IN (SELECT PostingOrderId FROM #PostingOrder);

    DELETE FROM #PostingDetail WHERE rn <> 1;
    CREATE CLUSTERED INDEX IX_PostingDetail_Master ON #PostingDetail (PostingOrderMasterId);

    -- -------------------------------------------------------------------------
    -- 4) #PostingReceive : this employee's receive row per draft master
    -- -------------------------------------------------------------------------
    SELECT
        pr.DraftPostingMasterId,
        pr.ReceiveStatus,
        rn = ROW_NUMBER() OVER (
                PARTITION BY pr.DraftPostingMasterId
                ORDER BY pr.Id DESC)
    INTO #PostingReceive
    FROM [dbo].[PostingReceive] pr
    WHERE pr.EmployeeId = @EmployeeId
      AND pr.DraftPostingMasterId IN (SELECT DraftMasterId FROM #Sheets WHERE DraftMasterId IS NOT NULL);

    DELETE FROM #PostingReceive WHERE rn <> 1;
    CREATE CLUSTERED INDEX IX_PostingReceive_Master ON #PostingReceive (DraftPostingMasterId);

    -- -------------------------------------------------------------------------
    -- 5) #OfficeOrder : preferred office order per note-sheet
    --    (General + ExBDLeave unioned; a note-sheet is only ever one of them).
    -- -------------------------------------------------------------------------
    SELECT NoteSheetId, OfficeOrderId, LetterNo, LetterDate, Status, ApprovalStatus,
           rn = ROW_NUMBER() OVER (
                    PARTITION BY NoteSheetId
                    ORDER BY CASE WHEN ApprovalStatus = N'cancel' THEN 1 ELSE 0 END, OfficeOrderId DESC)
    INTO #OfficeOrder
    FROM (
        SELECT o.NoteSheetId, o.Id AS OfficeOrderId, o.LetterNo, o.LetterDate, o.Status, o.ApprovalStatus
        FROM [dbo].[GeneralNotesheetOfficeOrder] o
        WHERE o.IsDeleted = 0
          AND o.NoteSheetId IN (SELECT NoteSheetId FROM #Sheets WHERE NoteSheetType = N'General')
        UNION ALL
        SELECT o.NoteSheetId, o.Id, o.LetterNo, o.LetterDate, o.Status, o.ApprovalStatus
        FROM [dbo].[ExBdLeaveOfficeOrder] o
        WHERE o.IsDeleted = 0
          AND o.NoteSheetId IN (SELECT NoteSheetId FROM #Sheets WHERE NoteSheetType = N'ExBDLeave')
    ) x;

    DELETE FROM #OfficeOrder WHERE rn <> 1;
    CREATE CLUSTERED INDEX IX_OfficeOrder_NoteSheetId ON #OfficeOrder (NoteSheetId);

    -- -------------------------------------------------------------------------
    -- 6) Final projection : straight equality joins, unified columns + status
    -- -------------------------------------------------------------------------
    SELECT
        s.EmployeeId,
        emp.ServiceId,
        emp.FullNameEN,
        emp.FullNameBN,
        s.DocumentCategory,
        s.NoteSheetType,
        s.NoteSheetId,
        s.NoteSheetNo,
        s.NoteSheetDate,
        s.Subject,
        s.NoteSheetCurrentStatus,
        s.NoteSheetFinalApprovalStatus,
        s.NoteSheetApprovedDate,
        CASE WHEN s.DocumentCategory = N'Posting' THEN N'PostingOrder' ELSE N'OfficeOrder' END AS DownstreamDocType,
        DownstreamDocId          = CASE WHEN s.DocumentCategory = N'Posting' THEN po.PostingOrderId ELSE oo.OfficeOrderId END,
        DownstreamDocNo          = CASE WHEN s.DocumentCategory = N'Posting' THEN CAST(po.PostingOrderNo AS NVARCHAR(100)) ELSE CAST(oo.LetterNo AS NVARCHAR(100)) END,
        DownstreamDocDate        = CASE WHEN s.DocumentCategory = N'Posting' THEN po.PostingOrderDate ELSE oo.LetterDate END,
        DownstreamDocStatus      = CASE WHEN s.DocumentCategory = N'Posting' THEN po.Status ELSE oo.Status END,
        DownstreamApprovalStatus = CASE WHEN s.DocumentCategory = N'Posting' THEN po.ApprovalStatus ELSE oo.ApprovalStatus END,
        DownstreamGenerated = CAST(CASE WHEN (s.DocumentCategory = N'Posting' AND po.PostingOrderId IS NOT NULL)
                                          OR (s.DocumentCategory = N'OfficeOrder' AND oo.OfficeOrderId IS NOT NULL)
                                         THEN 1 ELSE 0 END AS BIT),
        DownstreamApproved  = CAST(CASE WHEN (s.DocumentCategory = N'Posting' AND po.ApprovalStatus = N'approve')
                                          OR (s.DocumentCategory = N'OfficeOrder' AND oo.ApprovalStatus = N'approve')
                                         THEN 1 ELSE 0 END AS BIT),
        MemberJoinStatus    = pod.JoinStatus,
        ReceiveStatus       = pr.ReceiveStatus,
        IsRemovedFromMember = CAST(CASE WHEN pod.IsDeleted = 1 THEN 1 ELSE 0 END AS BIT),
        ProcessingStatus =
            CASE
                WHEN s.DocumentCategory = N'Posting' THEN
                    CASE
                        WHEN po.PostingOrderId IS NOT NULL AND pr.ReceiveStatus = N'Received' THEN N'Joined'
                        WHEN po.ApprovalStatus = N'cancel'                                    THEN N'PostingOrderCancelled'
                        WHEN pod.JoinStatus = N'Cancel' AND ISNULL(pod.IsDeleted,0) = 0       THEN N'JoiningCancelled'
                        WHEN pod.IsDeleted = 1                                                THEN N'RemovedFromPosting'
                        WHEN po.ApprovalStatus = N'approve'                                   THEN N'PostingOrderApproved'
                        WHEN po.PostingOrderId IS NOT NULL                                    THEN N'PostingOrderGenerated'
                        WHEN s.NoteSheetCurrentStatus = N'cancel'                             THEN N'NoteSheetCancelled'
                        WHEN s.NoteSheetFinalApprovalStatus = N'approve'                      THEN N'NoteSheetApproved'
                        WHEN s.NoteSheetCurrentStatus = N'final_approval'                     THEN N'NoteSheetFinalApproval'
                        WHEN s.NoteSheetCurrentStatus = N'recommender'                        THEN N'NoteSheetRecommender'
                        WHEN s.NoteSheetCurrentStatus = N'initiator'                          THEN N'NoteSheetInitiator'
                        WHEN s.NoteSheetCurrentStatus = N'draft'                              THEN N'NoteSheetDraft'
                        WHEN s.NoteSheetId IS NULL                                            THEN N'DraftPosting'
                        ELSE N'NoteSheetDraft'
                    END
                ELSE
                    CASE
                        WHEN oo.ApprovalStatus = N'cancel' OR oo.Status = N'Cancelled'        THEN N'OfficeOrderCancelled'
                        WHEN oo.ApprovalStatus = N'approve'                                   THEN N'OfficeOrderApproved'
                        WHEN oo.OfficeOrderId IS NOT NULL                                     THEN N'OfficeOrderGenerated'
                        WHEN s.NoteSheetCurrentStatus = N'cancel'                             THEN N'NoteSheetCancelled'
                        WHEN s.NoteSheetFinalApprovalStatus = N'approve'                      THEN N'NoteSheetApproved'
                        WHEN s.NoteSheetCurrentStatus = N'final_approval'                     THEN N'NoteSheetFinalApproval'
                        WHEN s.NoteSheetCurrentStatus = N'recommender'                        THEN N'NoteSheetRecommender'
                        WHEN s.NoteSheetCurrentStatus = N'initiator'                          THEN N'NoteSheetInitiator'
                        ELSE N'NoteSheetDraft'
                    END
            END
    FROM #Sheets s
    LEFT JOIN #PostingOrder   po  ON s.DocumentCategory = N'Posting'     AND po.NoteSheetId = s.NoteSheetId
    LEFT JOIN #PostingDetail  pod ON pod.PostingOrderMasterId = po.PostingOrderId
    LEFT JOIN #PostingReceive pr  ON pr.DraftPostingMasterId = s.DraftMasterId
    LEFT JOIN #OfficeOrder    oo  ON s.DocumentCategory = N'OfficeOrder' AND oo.NoteSheetId = s.NoteSheetId
    LEFT JOIN [dbo].[EmployeeInfo] emp ON emp.EmployeeID = s.EmployeeId
    ORDER BY s.SortDate DESC, s.NoteSheetId DESC;

    -- -------------------------------------------------------------------------
    -- 7) Cleanup
    -- -------------------------------------------------------------------------
    DROP TABLE #Sheets;
    DROP TABLE #PostingOrder;
    DROP TABLE #PostingDetail;
    DROP TABLE #PostingReceive;
    DROP TABLE #OfficeOrder;
END
GO

GO
PRINT 'usp_GetEmployeeNoteSheetProcessingList re-created';
GO


PRINT '--- Step 5/5: Split / Merge menus (cloned from posting-order-generate) ---';
GO

DECLARE @Clone TABLE (SrcRoute NVARCHAR(300), NewRoute NVARCHAR(300), NameEn NVARCHAR(200), NameBn NVARCHAR(200));
INSERT INTO @Clone VALUES
    (N'posting/posting-order-generate',       N'/posting/posting-order-split-merge',
     N'Split / Merge Posting Order',          N'বদলি আদেশ বিভাজন / একত্রীকরণ'),
    (N'posting/inter-posting-order-generate', N'/posting/inter-posting-order-split-merge',
     N'Split / Merge Inter Posting Order',    N'আন্তঃ বদলি আদেশ বিভাজন / একত্রীকরণ');

DECLARE @SrcRoute NVARCHAR(300), @NewRoute NVARCHAR(300), @NameEn NVARCHAR(200), @NameBn NVARCHAR(200);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT SrcRoute, NewRoute, NameEn, NameBn FROM @Clone;
OPEN c;
FETCH NEXT FROM c INTO @SrcRoute, @NewRoute, @NameEn, @NameBn;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- Menu rows are stored with or without the leading slash — accept both.
    DECLARE @SrcMenuId INT = (SELECT TOP 1 Id FROM dbo.Menu
                              WHERE RouterName IN (@SrcRoute, N'/' + @SrcRoute) ORDER BY Id);

    IF @SrcMenuId IS NULL
        PRINT CONCAT('Source menu ''', @SrcRoute, ''' not found — ', @NewRoute, ' NOT added; add it manually.');
    ELSE
    BEGIN
        -- Match the source's slash style for the new route.
        DECLARE @SrcRouterName NVARCHAR(300) = (SELECT RouterName FROM dbo.Menu WHERE Id = @SrcMenuId);
        DECLARE @Route NVARCHAR(300) = CASE WHEN LEFT(@SrcRouterName, 1) = N'/' THEN @NewRoute ELSE SUBSTRING(@NewRoute, 2, 300) END;

        IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE RouterName IN (@NewRoute, SUBSTRING(@NewRoute, 2, 300)))
        BEGIN
            INSERT INTO dbo.Menu
                (MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass,
                 MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target,
                 RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey,
                 CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
            SELECT
                @NameEn, @NameBn, ParentMenuId, N'pi-fw pi-sitemap', IconType, CssClass,
                MenuType, @Route, ExactMatch, RouterOutlet, IsExternal, Url, Target,
                RouteParamsJson, SortOrder + 1, IsVisible, IsActive, PermissionKey,
                N'System', SYSDATETIMEOFFSET(), N'System', SYSDATETIMEOFFSET()
            FROM dbo.Menu
            WHERE Id = @SrcMenuId;
            PRINT CONCAT('Menu ', @Route, ' added');
        END
        ELSE
            PRINT CONCAT('Menu ', @NewRoute, ' already exists — skipped');

        DECLARE @NewMenuId INT = (SELECT TOP 1 Id FROM dbo.Menu
                                  WHERE RouterName IN (@NewRoute, SUBSTRING(@NewRoute, 2, 300)) ORDER BY Id);

        -- Same users get the same access as on the original generate page.
        INSERT INTO dbo.RoleMenuPermission
            (RoleId, MenuId, CanView, CanInsert, CanUpdate, CanDelete, IsActive,
             CreatedBy, CreatedDate, LastUpdatedBy, LastUpdatedDate)
        SELECT
            src.RoleId, @NewMenuId, src.CanView, src.CanInsert, src.CanUpdate, src.CanDelete,
            src.IsActive, N'System', SYSDATETIMEOFFSET(), N'System', SYSDATETIMEOFFSET()
        FROM dbo.RoleMenuPermission src
        WHERE src.MenuId = @SrcMenuId
          AND NOT EXISTS (SELECT 1 FROM dbo.RoleMenuPermission dst
                          WHERE dst.MenuId = @NewMenuId AND dst.RoleId = src.RoleId);
        PRINT CONCAT('Role permissions copied to ', @NewRoute, ': ', @@ROWCOUNT, ' row(s)');
    END

    FETCH NEXT FROM c INTO @SrcRoute, @NewRoute, @NameEn, @NameBn;
END
CLOSE c;
DEALLOCATE c;
GO

PRINT '--- Done. Restart the API. ---';
GO

PRINT N'=== SECTION B: new joinee and inter-posting remark routing ===';
GO

/* New Joinee and Inter-posting Remark Routing
   Split/merge prerequisites are included in Section A above. Run before deploying the API/frontend.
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

PRINT N'=== COMPLETE: check Messages for errors, then restart the rebuilt API and deploy the frontend. ===';
GO
