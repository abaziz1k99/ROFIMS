/* =============================================================================
   ROFIMS — CLIENT SERVER DEPLOY: Office Order without note sheet
   -----------------------------------------------------------------------------
   One script for everything this release needs in the database:

   1. GeneralNotesheetOfficeOrder.NoteSheetId becomes NULLable ("Office Order
      without notesheet" on the office-order screen).
   2. GeneralNotesheetOfficeOrder new columns: NoteSheetSubjectId, EmployeeTypeIds,
      ShowMembersTable, OrderFormat (Formal | Clearance | NULL), UnitId,
      WingBattalionId, BranchId, SubBranchId, SectionId, SubSectionId.
   3. New table GeneralNotesheetOfficeOrderMember (members of such an order).
   4. vw_GeneralNotesheetOfficeOrderDetails re-created with the new columns.
   5. vw_MemberAllRemarks re-created with OfficeOrderRemark / OfficeOrderRemarkBN
      ("Formal is given (subject, date)" / "Clearance is given (subject, date)") for the
      member-type report Remarks column and the member profile.

   HOW TO RUN
     SSMS : open this file, select the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -f 65001 -i Deploy_ClientServer_OfficeOrderWithoutNoteSheet.sql
            (-U <user> -P <password> instead of -E for SQL authentication;
             -f 65001 keeps the Bangla text intact)

   Safe to re-run: columns / table / constraints are added only when missing and
   both views are re-created. No existing data is modified.

   AFTER RUNNING: deploy the new API + frontend build and restart the API.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/5: GeneralNotesheetOfficeOrder.NoteSheetId -> NULL ---';
GO

IF EXISTS (SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder')
      AND name = 'NoteSheetId' AND is_nullable = 0)
BEGIN
    -- The FK and index reference the column, so they must be dropped around ALTER COLUMN.
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GeneralNotesheetOfficeOrder_NoteSheetInfo')
        ALTER TABLE dbo.GeneralNotesheetOfficeOrder DROP CONSTRAINT FK_GeneralNotesheetOfficeOrder_NoteSheetInfo;
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_GeneralNotesheetOfficeOrder_NoteSheetId'
               AND object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder'))
        DROP INDEX IX_GeneralNotesheetOfficeOrder_NoteSheetId ON dbo.GeneralNotesheetOfficeOrder;

    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ALTER COLUMN NoteSheetId INT NULL;
    PRINT 'NoteSheetId is now NULLable';
END
ELSE
    PRINT 'NoteSheetId already NULLable — skipped';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GeneralNotesheetOfficeOrder_NoteSheetInfo')
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder
        ADD CONSTRAINT FK_GeneralNotesheetOfficeOrder_NoteSheetInfo
        FOREIGN KEY (NoteSheetId) REFERENCES dbo.NoteSheetInfo (NoteSheetId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_GeneralNotesheetOfficeOrder_NoteSheetId'
               AND object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder'))
    CREATE INDEX IX_GeneralNotesheetOfficeOrder_NoteSheetId ON dbo.GeneralNotesheetOfficeOrder (NoteSheetId);
GO

PRINT '--- Step 2/5: GeneralNotesheetOfficeOrder new columns ---';
GO

IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'NoteSheetSubjectId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD NoteSheetSubjectId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'EmployeeTypeIds') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD EmployeeTypeIds NVARCHAR(200) NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'ShowMembersTable') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD ShowMembersTable BIT NOT NULL
        CONSTRAINT DF_GeneralNotesheetOfficeOrder_ShowMembersTable DEFAULT (1);
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'OrderFormat') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD OrderFormat NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'UnitId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD UnitId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'WingBattalionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD WingBattalionId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'BranchId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD BranchId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SubBranchId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SubBranchId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SectionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SectionId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SubSectionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SubSectionId INT NULL;
GO

PRINT '--- Step 3/5: GeneralNotesheetOfficeOrderMember table ---';
GO

IF OBJECT_ID('dbo.GeneralNotesheetOfficeOrderMember', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GeneralNotesheetOfficeOrderMember (
        Id              INT IDENTITY(1,1) NOT NULL,
        OfficeOrderId   INT               NOT NULL,
        EmployeeId      INT               NOT NULL,
        PostedOutId     INT               NULL,
        InformationJson NVARCHAR(MAX)     NULL,
        CreatedBy       VARCHAR(100)      NOT NULL,
        CreatedDate     DATETIMEOFFSET    NOT NULL CONSTRAINT DF_GnOoMember_CreatedDate DEFAULT (SYSDATETIMEOFFSET()),
        LastUpdatedBy   VARCHAR(100)      NOT NULL,
        Lastupdate      DATETIMEOFFSET    NOT NULL CONSTRAINT DF_GnOoMember_Lastupdate  DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT PK_GeneralNotesheetOfficeOrderMember PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_GnOoMember_OfficeOrder FOREIGN KEY (OfficeOrderId)
            REFERENCES dbo.GeneralNotesheetOfficeOrder (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_GnOoMember_OfficeOrderId ON dbo.GeneralNotesheetOfficeOrderMember (OfficeOrderId);
    CREATE INDEX IX_GnOoMember_EmployeeId    ON dbo.GeneralNotesheetOfficeOrderMember (EmployeeId);
    CREATE UNIQUE INDEX UX_GnOoMember_Order_Emp ON dbo.GeneralNotesheetOfficeOrderMember (OfficeOrderId, EmployeeId);
    PRINT 'Created GeneralNotesheetOfficeOrderMember';
END
ELSE
    PRINT 'GeneralNotesheetOfficeOrderMember already exists — skipped';
GO

PRINT '--- Step 4/5: vw_GeneralNotesheetOfficeOrderDetails ---';
GO

IF OBJECT_ID('dbo.vw_GeneralNotesheetOfficeOrderDetails', 'V') IS NOT NULL
    DROP VIEW dbo.vw_GeneralNotesheetOfficeOrderDetails;
GO

CREATE VIEW dbo.vw_GeneralNotesheetOfficeOrderDetails
AS
SELECT
    oo.[Id],
    oo.[LetterNo],
    oo.[LetterDate],
    oo.[NoteSheetId],
    ns.[NoteSheetNo],
    oo.[Subject],
    oo.[AddressTo],
    oo.[ReferenceNo],
    oo.[Body],
    oo.[Onulipi],
    oo.[Attachments],
    oo.[TextType],
    oo.[FilesReferences],
    oo.[Status],
    oo.[Remarks],
    oo.[CreatedBy],
    oo.[CreatedDate],
    oo.[LastUpdatedBy],
    oo.[Lastupdate],
    oo.[IsDeleted],
    -- Office order without a note sheet: its own note-sheet style inputs
    oo.[NoteSheetSubjectId],
    oo.[EmployeeTypeIds],
    oo.[ShowMembersTable],
    oo.[OrderFormat],
    oo.[UnitId],
    oo.[WingBattalionId],
    oo.[BranchId],
    oo.[SubBranchId],
    oo.[SectionId],
    oo.[SubSectionId],
    -- Approval fields
    oo.[ApprovalEmployeeId],
    oo.[ApprovalStatus],
    oo.[ApprovalNote],
    oo.[CancelReason],
    oo.[ApprovalDate],
    -- NoteSheet content (for combined preview) — NULL for orders without a note sheet
    ns.[MainText]                   AS NsMainText,
    ns.[Note]                       AS NsNote,
    ns.[ParagraphText]              AS NsParagraphText,
    -- Approval person details — frozen snapshot (captured at sign time) wins;
    -- live employee record is the fallback for rows approved before snapshots existed.
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameEN'),        emp.[FullNameEN])      AS ApprovalEmployeeName,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameBN'),        emp.[FullNameBN])      AS ApprovalEmployeeNameBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankEN'),        cc_rank.[CodeValueEN]) AS ApprovalEmployeeRank,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankBN'),        cc_rank.[CodeValueBN]) AS ApprovalEmployeeRankBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentEN'), cc_appt.[CodeValueEN]) AS ApprovalEmployeeAppointment,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentBN'), cc_appt.[CodeValueBN]) AS ApprovalEmployeeAppointmentBN,
    psh.[RABUnit]                   AS ApprovalEmployeeRabUnit,
    psh.[RABUnitBN]                 AS ApprovalEmployeeRabUnitBN
FROM [dbo].[GeneralNotesheetOfficeOrder] oo
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = oo.[NoteSheetId]
LEFT JOIN [dbo].[EmployeeInfo] emp
    ON emp.[EmployeeID] = oo.[ApprovalEmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = emp.[Rank]
    AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_appt
    ON cc_appt.[CodeId] = emp.[Appointment]
    AND cc_appt.[CodeType] = N'AppointmentCategory'
OUTER APPLY (
    SELECT TOP (1)
        cu.[CodeValueEN]  AS RABUnit,
        cu.[CodeValueBN]  AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
        AND cu.[CodeType] = N'RABUNIT'
    WHERE p.[EmployeeID] = emp.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh;
GO

PRINT '--- Step 5/5: vw_MemberAllRemarks ---';
GO

-- View: vw_MemberAllRemarks
-- Consolidates ALL remark types per member, keyed by EmployeeId, for the
-- Member-Type / RAB-Unit reports. One row per employee who has ANY remark.
-- Bilingual (EN + BN). Meant to be LEFT JOINed into the report by EmployeeId
-- (untagged employees simply get NULLs).
--
--   1. PresentStatusRemark        - latest active PresentStatusInfo type label
--                                   (+ its reason/detail when present).
--   2. PostedOutRemark            - member sits on the Posted Out Person List:
--                                   "Reversion Order Received with/without Reliever".
--   3. InterPostingJoiningRemark  - "Inter Posting - <transfer unit hierarchy>"
--                                   for members with an APPROVED inter-posting
--                                   office order not yet received at the new unit.
--   4. LeaveRemark                - approved leave (ongoing/upcoming): type + window.
--   5. MoveOrderRemark            - current TEMPORARY movement (not returned):
--                                   reason + destination unit + release date.
--   6. AdditionalRemarks          - every non-confidential AdditionalRemarksInfo
--                                   entry, comma-joined.
--   7. OfficeOrderRemark          - member of an APPROVED office order (generated
--                                   without a note sheet) tagged Formal / Clearance:
--                                   "Formal is given (<subject>, <letter date>)" /
--                                   "Clearance is given (<subject>, <letter date>)".
-- Dates: Latin digits in EN columns, Bangla digits (fn_ToBanglaDigits) in BN.
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[vw_MemberAllRemarks] AS
WITH
-- (1) Present status: latest ACTIVE row per member. Per-status remark format
--     (status label + its own field + the status date `Dated`, dd-mm-yyyy):
--       Absent   -> 'Absent - <absent type> (<Dated>)'
--       Arrested -> 'Arrested from <Dated>'
--       RTU      -> 'RTU - <RTUCause> (<Dated>)'
--       Deceased -> 'Deceased - <reason>';  Regular Posting Out -> label only;
--       On Duty  -> dropped (normal state, no remark).
--     Dates: Latin digits in EN, Bangla digits (fn_ToBanglaDigits) in BN.
PS AS (
    SELECT
        x.[EmployeeID],
        [PresentStatusRemark] =
            CASE x.[PresentStatusType]
                WHEN 'Absent' THEN
                    N'Absent'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(x.[AbsentTypeEN])), N'') IS NULL
                           THEN N'' ELSE N' - ' + x.[AbsentTypeEN] END
                    + N' (' + x.[DatedEN] + N')'
                WHEN 'Arrested' THEN
                    N'Arrested from ' + x.[DatedEN]
                WHEN 'RTUOnDisciplineIssue' THEN
                    N'RTU'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(x.[RTUCause])), N'') IS NULL
                           THEN N'' ELSE N' - ' + x.[RTUCause] END
                    + N' (' + x.[DatedEN] + N')'
                WHEN 'Deceased' THEN
                    N'Deceased'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(x.[DeceasedReason])), N'') IS NULL
                           THEN N'' ELSE N' - ' + x.[DeceasedReason] END
                WHEN 'RegularPostingOut' THEN N'Regular Posting Out'
                ELSE x.[PresentStatusType]
            END,
        [PresentStatusRemarkBN] =
            CASE x.[PresentStatusType]
                WHEN 'Absent' THEN
                    N'অনুপস্থিত'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(COALESCE(x.[AbsentTypeBN], x.[AbsentTypeEN]))), N'') IS NULL
                           THEN N'' ELSE N' - ' + COALESCE(x.[AbsentTypeBN], x.[AbsentTypeEN]) END
                    + N' (' + x.[DatedBN] + N')'
                WHEN 'Arrested' THEN
                    N'গ্রেফতার ' + x.[DatedBN] + N' থেকে'
                WHEN 'RTUOnDisciplineIssue' THEN
                    N'আরটিইউ'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(x.[RTUCause])), N'') IS NULL
                           THEN N'' ELSE N' - ' + x.[RTUCause] END
                    + N' (' + x.[DatedBN] + N')'
                WHEN 'Deceased' THEN
                    N'মৃত'
                    + CASE WHEN NULLIF(LTRIM(RTRIM(x.[DeceasedReason])), N'') IS NULL
                           THEN N'' ELSE N' - ' + x.[DeceasedReason] END
                WHEN 'RegularPostingOut' THEN N'নিয়মিত পোস্টিং আউট'
                ELSE x.[PresentStatusType]
            END
    FROM (
        SELECT
            p.[EmployeeID],
            p.[PresentStatusType],
            p.[RTUCause],
            p.[DeceasedReason],
            [AbsentTypeEN] = at.[CodeValueEN],
            [AbsentTypeBN] = at.[CodeValueBN],
            [DatedEN] = CONVERT(NVARCHAR(10), p.[Dated], 105),
            [DatedBN] = dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), p.[Dated], 105)),
            [rn] = ROW_NUMBER() OVER (PARTITION BY p.[EmployeeID] ORDER BY p.[PresentStatusID] DESC)
        FROM [dbo].[PresentStatusInfo] p
        LEFT JOIN [dbo].[CommonCode] at
            ON at.[CodeId] = p.[AbsentTypeID] AND at.[CodeType] = N'AbsentType'
        WHERE p.[IsActive] = 1
    ) x
    WHERE x.[rn] = 1
      AND x.[PresentStatusType] <> N'OnDuty'   -- drop "On Duty" (no present-status remark)
),
-- (2) Posted out (Mother-Org permanent posting): the member sits on the Posted
--     Out Person List, i.e. a PermanentPostingMORecord names them as the
--     posted-out person. Reproduces vw_PermanentPostingMORecordList exactly:
--       • latest record per member wins (MAX(Id)) — the list is per-record, but
--         a remark must be per-member;
--       • Draft/Cancelled records are deliberately KEPT (the posted-out-person-list
--         page shows every record regardless of Status — same call as
--         vw_ReportLongStayNominalRoll);
--       • ex-members drop off the list once EmployeeInfo.PostingStatus = 'ExMember'.
--     IsReliever is the record's own "Is Reliever Assigned?" answer — the exact
--     flag the list page filters on. NULL ("not stated") reads as no reliever.
PO AS (
    SELECT
        r.[PostedOutEmployeeId] AS [EmployeeID],
        [PostedOutRemark]   = CASE WHEN r.[IsReliever] = 1
                                   THEN N'Reversion Order Received with Reliever'
                                   ELSE N'Reversion Order Received without Reliever' END,
        [PostedOutRemarkBN] = CASE WHEN r.[IsReliever] = 1
                                   THEN N'বিমোচক সহ বদলি আদেশ প্রাপ্ত'
                                   ELSE N'বিমোচক ব্যতীত বদলি আদেশ প্রাপ্ত' END
    FROM [dbo].[PermanentPostingMORecord] r
    WHERE r.[PostedOutEmployeeId] IS NOT NULL
      AND r.[Id] = (
            SELECT MAX(r2.[Id])
            FROM [dbo].[PermanentPostingMORecord] r2
            WHERE r2.[PostedOutEmployeeId] = r.[PostedOutEmployeeId]
      )
      AND EXISTS (
            SELECT 1
            FROM [dbo].[EmployeeInfo] e
            WHERE e.[EmployeeID] = r.[PostedOutEmployeeId]
              AND (e.[PostingStatus] IS NULL OR e.[PostingStatus] <> N'ExMember')
      )
),
-- (3) Inter-posting joining: APPROVED inter-posting order not yet received.
--     Built DIRECTLY from the base tables (PostingReceive -> NoteSheetInfo ->
--     PostingOrderMaster -> PostingOrderDetail) instead of vw_PendingPostingJoining,
--     which drags in the heavy vw_DynamicReportEmployeeBase. CommonCode parent
--     chain is walked ONCE for both EN and BN hierarchy.
IP AS (
    SELECT
        j.[EmployeeId],
        [InterPostingJoiningRemark]   = N'Inter Posting - '
            + CONCAT_WS(N', ', n4.[CodeValueEN], n3.[CodeValueEN], n2.[CodeValueEN], n1.[CodeValueEN], n0.[CodeValueEN]),
        [InterPostingJoiningRemarkBN] = N'আন্তঃপোস্টিং - '
            + CONCAT_WS(N', ', n4.[CodeValueBN], n3.[CodeValueBN], n2.[CodeValueBN], n1.[CodeValueBN], n0.[CodeValueBN])
    FROM (
        SELECT
            pr.[EmployeeId], pr.[TransferRabUnitId],
            [rn] = ROW_NUMBER() OVER (PARTITION BY pr.[EmployeeId] ORDER BY pom.[Id] DESC)
        FROM [dbo].[PostingReceive] pr
        INNER JOIN [dbo].[NoteSheetInfo] ns
            ON ns.[DraftPostingMasterId] = pr.[DraftPostingMasterId]
           AND ns.[FinalApprovalStatus] = N'approve'
        INNER JOIN [dbo].[PostingOrderMaster] pom
            ON pom.[NoteSheetId] = ns.[NoteSheetId]
           AND pom.[IsDeleted]   = 0
           AND pom.[PostingType] = N'InterPosting'
        INNER JOIN [dbo].[PostingOrderDetail] pod
            ON pod.[PostingOrderMasterId] = pom.[Id]
           AND pod.[EmployeeId]           = pr.[EmployeeId]
           AND pod.[IsDeleted]            = 0
        WHERE pr.[ReceiveStatus] = 'Pending'
    ) j
    LEFT JOIN [dbo].[CommonCode] n0 ON n0.[CodeId] = j.[TransferRabUnitId]
    LEFT JOIN [dbo].[CommonCode] n1 ON n1.[CodeId] = n0.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] n2 ON n2.[CodeId] = n1.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] n3 ON n3.[CodeId] = n2.[ParentCodeId]
    LEFT JOIN [dbo].[CommonCode] n4 ON n4.[CodeId] = n3.[ParentCodeId]
    WHERE j.[rn] = 1
),
-- (4) Additional remarks: all non-confidential entries, oldest-first, comma-joined.
AR AS (
    SELECT
        a.[EmployeeID],
        [AdditionalRemarks] = STRING_AGG(CAST(LTRIM(RTRIM(a.[AdditionalRemarks])) AS NVARCHAR(MAX)), N', ')
                              WITHIN GROUP (ORDER BY a.[AdditionalRemarksId])
    FROM [dbo].[AdditionalRemarksInfo] a
    WHERE a.[IsConfidential] = 0
      AND NULLIF(LTRIM(RTRIM(a.[AdditionalRemarks])), N'') IS NOT NULL
    GROUP BY a.[EmployeeID]
),
-- (5) Leave: member CURRENTLY on an APPROVED leave (LeaveApplicationStatusId = 3
--     and today falls within From-To). Latest such application wins.
LV AS (
    SELECT
        la.[EmployeeID],
        [LeaveRemark]   = N'On Leave - ' + ISNULL(la.[LeaveType], N'')
                          + N' (' + la.[FromDateEN] + N' to ' + la.[ToDateEN] + N')',
        -- Fully-Bangla remark: Bangla digits (০-৯) for the date window.
        [LeaveRemarkBN] = N'ছুটিতে - ' + COALESCE(la.[LeaveTypeBN], la.[LeaveType], N'')
                          + N' (' + la.[FromDateBN] + N' - ' + la.[ToDateBN] + N')'
    FROM (
        SELECT
            la.[ApplicantEmployeeId] AS [EmployeeID],
            cc_lt.[CodeValueEN] AS [LeaveType], cc_lt.[CodeValueBN] AS [LeaveTypeBN],
            [FromDateEN] = CONVERT(NVARCHAR(10), la.[FromDate], 105),
            [ToDateEN]   = CONVERT(NVARCHAR(10), la.[ToDate],   105),
            [FromDateBN] = dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), la.[FromDate], 105)),
            [ToDateBN]   = dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), la.[ToDate],   105)),
            [rn] = ROW_NUMBER() OVER (PARTITION BY la.[ApplicantEmployeeId]
                                      ORDER BY la.[FromDate] ASC, la.[LeaveApplicationId] DESC)
        FROM [dbo].[LeaveApplication] la
        LEFT JOIN [dbo].[CommonCode] cc_lt
            ON cc_lt.[CodeId] = la.[LeaveTypeId] AND cc_lt.[CodeType] = N'LeaveType'
        WHERE la.[LeaveApplicationStatusId] = 3   -- Approved only
          AND la.[FromDate] IS NOT NULL AND la.[ToDate] IS NOT NULL
          AND la.[ToDate]  >= CAST(GETDATE() AS DATE)   -- ongoing or upcoming (not yet ended)
    ) la
    WHERE la.[rn] = 1
),
-- (6) Temporary move order: member CURRENTLY on a TEMPORARY movement
--     (MovementType = 2, Status = 1, not yet returned).
--     'Temporary Movement - <cause> - <destination unit> (<release date>)'
--     Destination = whichever the movement targets: Mother-org unit
--     (DestinedMotherUnitId -> MotherOrg) or RAB unit (DestinedRABUnitId -> CommonCode).
MV AS (
    SELECT
        m.[EmployeeID],
        [MoveOrderRemark] = N'Temporary Movement'
            + CASE WHEN NULLIF(LTRIM(RTRIM(m.[Reason])), N'') IS NULL
                   THEN N'' ELSE N' - ' + m.[Reason] END
            + CASE WHEN NULLIF(LTRIM(RTRIM(m.[DestUnitEN])), N'') IS NULL
                   THEN N'' ELSE N' - ' + m.[DestUnitEN] END
            + CASE WHEN m.[DateOfRelease] IS NULL
                   THEN N'' ELSE N' (' + CONVERT(NVARCHAR(10), m.[DateOfRelease], 105) + N')' END,
        [MoveOrderRemarkBN] = N'অস্থায়ী মুভমেন্ট'
            + CASE WHEN NULLIF(LTRIM(RTRIM(COALESCE(m.[ReasonBN], m.[Reason]))), N'') IS NULL
                   THEN N'' ELSE N' - ' + COALESCE(m.[ReasonBN], m.[Reason]) END
            + CASE WHEN NULLIF(LTRIM(RTRIM(COALESCE(m.[DestUnitBN], m.[DestUnitEN]))), N'') IS NULL
                   THEN N'' ELSE N' - ' + COALESCE(m.[DestUnitBN], m.[DestUnitEN]) END
            + CASE WHEN m.[DateOfRelease] IS NULL
                   THEN N'' ELSE N' (' + dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), m.[DateOfRelease], 105)) + N')' END
    FROM (
        SELECT
            me.[EmployeeId] AS [EmployeeID],
            m.[DateOfRelease],
            cc_rsn.[CodeValueEN] AS [Reason], cc_rsn.[CodeValueBN] AS [ReasonBN],
            -- Destination unit: Mother-org unit wins if set, else the RAB unit.
            [DestUnitEN] = COALESCE(mo_du.[OrgNameEN], cc_du.[CodeValueEN]),
            [DestUnitBN] = COALESCE(mo_du.[OrgNameBN], cc_du.[CodeValueBN]),
            [rn] = ROW_NUMBER() OVER (PARTITION BY me.[EmployeeId]
                                      ORDER BY m.[DateOfRelease] DESC, m.[MovementId] DESC)
        FROM [dbo].[MovementInfo] m
        INNER JOIN [dbo].[MovementEmployee] me ON me.[MovementId] = m.[MovementId]
        LEFT JOIN [dbo].[CommonCode] cc_rsn
            ON cc_rsn.[CodeId] = m.[MovementReasonId] AND cc_rsn.[CodeType] = N'MovementReason'
        LEFT JOIN [dbo].[MotherOrg] mo_du
            ON mo_du.[OrgId] = m.[DestinedMotherUnitId]
        LEFT JOIN [dbo].[CommonCode] cc_du
            ON cc_du.[CodeId] = m.[DestinedRABUnitId]
        WHERE m.[Status] = 1
          AND m.[MovementType] = 2                              -- Temporary
          AND (m.[IsReturned] = 0 OR m.[IsReturned] IS NULL)    -- currently out (not returned)
    ) m
    WHERE m.[rn] = 1
),
-- (7) Office order: member of an APPROVED office order (generated without a note
--     sheet, so its members live in GeneralNotesheetOfficeOrderMember) whose
--     Order Format tag is Formal or Clearance. Latest approved order per member wins.
--     The subject is printed as stored (in the order's own language), followed by the
--     order's letter date (dd-mm-yyyy; Bangla digits in the BN column).
OO AS (
    SELECT
        x.[EmployeeId],
        [OfficeOrderRemark] =
            CASE x.[OrderFormat] WHEN N'Formal' THEN N'Formal is given' ELSE N'Clearance is given' END
            + N' (' + CONCAT_WS(N', ', NULLIF(LTRIM(RTRIM(x.[Subject])), N''), x.[LetterDateEN]) + N')',
        [OfficeOrderRemarkBN] =
            CASE x.[OrderFormat] WHEN N'Formal' THEN N'ফরমাল প্রদান করা হয়েছে' ELSE N'ক্লিয়ারেন্স প্রদান করা হয়েছে' END
            + N' (' + CONCAT_WS(N', ', NULLIF(LTRIM(RTRIM(x.[Subject])), N''), x.[LetterDateBN]) + N')'
    FROM (
        SELECT
            m.[EmployeeId],
            oo.[OrderFormat],
            oo.[Subject],
            [LetterDateEN] = CONVERT(NVARCHAR(10), oo.[LetterDate], 105),
            [LetterDateBN] = dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), oo.[LetterDate], 105)),
            [rn] = ROW_NUMBER() OVER (PARTITION BY m.[EmployeeId]
                                      ORDER BY oo.[ApprovalDate] DESC, oo.[Id] DESC)
        FROM [dbo].[GeneralNotesheetOfficeOrderMember] m
        INNER JOIN [dbo].[GeneralNotesheetOfficeOrder] oo
            ON oo.[Id] = m.[OfficeOrderId]
        WHERE oo.[IsDeleted] = 0
          AND oo.[ApprovalStatus] = N'approve'
          AND oo.[OrderFormat] IN (N'Formal', N'Clearance')
    ) x
    WHERE x.[rn] = 1
)
-- One row per employee appearing in ANY remark CTE. FULL JOINs (instead of a
-- UNION-of-ids driver + LEFT JOINs) evaluate each CTE ONCE, not twice.
SELECT
    COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID], ar.[EmployeeID], oo.[EmployeeId]) AS EmployeeId,
    ps.[PresentStatusRemark],
    ps.[PresentStatusRemarkBN],
    po.[PostedOutRemark],
    po.[PostedOutRemarkBN],
    ip.[InterPostingJoiningRemark],
    ip.[InterPostingJoiningRemarkBN],
    lv.[LeaveRemark],
    lv.[LeaveRemarkBN],
    mv.[MoveOrderRemark],
    mv.[MoveOrderRemarkBN],
    ar.[AdditionalRemarks],
    oo.[OfficeOrderRemark],
    oo.[OfficeOrderRemarkBN]
FROM PS ps
FULL JOIN PO po ON po.[EmployeeID] = ps.[EmployeeID]
FULL JOIN IP ip ON ip.[EmployeeId] = COALESCE(ps.[EmployeeID], po.[EmployeeID])
FULL JOIN LV lv ON lv.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId])
FULL JOIN MV mv ON mv.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID])
FULL JOIN AR ar ON ar.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID])
FULL JOIN OO oo ON oo.[EmployeeId] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID], ar.[EmployeeID]);
GO

PRINT '--- Done ---';
GO
