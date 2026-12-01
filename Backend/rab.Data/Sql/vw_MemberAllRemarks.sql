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
--   8. RTURemark                  - member marked RTU (EmployeeInfo.IsRTU) by the
--                                   approval of an RTU-category office order:
--                                   "RTU (<subject>, <letter date>)".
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
),
-- (8) RTU: member flagged EmployeeInfo.IsRTU by an approved RTU-category office order
--     (EmployeeInfo.RTUOfficeOrderId). Subject from the subject master in the column's
--     language (the order's own subject id, else its note sheet's), falling back to the
--     order's stored subject text; date = the order's letter date, else EmployeeInfo.RTUDate.
RT AS (
    SELECT
        e.[EmployeeID],
        [RTURemark] = N'RTU'
            + ISNULL(N' (' + NULLIF(CONCAT_WS(N', ',
                  NULLIF(LTRIM(RTRIM(COALESCE(sj.[SubjectEN], oo.[Subject]))), N''),
                  CONVERT(NVARCHAR(10), COALESCE(oo.[LetterDate], e.[RTUDate]), 105)), N'') + N')', N''),
        [RTURemarkBN] = N'আরটিইউ'
            + ISNULL(N' (' + NULLIF(CONCAT_WS(N', ',
                  NULLIF(LTRIM(RTRIM(COALESCE(sj.[SubjectBN], sj.[SubjectEN], oo.[Subject]))), N''),
                  dbo.fn_ToBanglaDigits(CONVERT(NVARCHAR(10), COALESCE(oo.[LetterDate], e.[RTUDate]), 105))), N'') + N')', N'')
    FROM [dbo].[EmployeeInfo] e
    LEFT JOIN [dbo].[GeneralNotesheetOfficeOrder] oo
        ON oo.[Id] = e.[RTUOfficeOrderId]
    LEFT JOIN [dbo].[NoteSheetInfo] ns
        ON ns.[NoteSheetId] = oo.[NoteSheetId]
    LEFT JOIN [dbo].[NoteSheetSubject] sj
        ON sj.[Id] = COALESCE(oo.[NoteSheetSubjectId], ns.[NoteSheetSubjectId])
    WHERE e.[IsRTU] = 1
)
-- One row per employee appearing in ANY remark CTE. FULL JOINs (instead of a
-- UNION-of-ids driver + LEFT JOINs) evaluate each CTE ONCE, not twice.
SELECT
    COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID], ar.[EmployeeID], oo.[EmployeeId], rt.[EmployeeID]) AS EmployeeId,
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
    oo.[OfficeOrderRemarkBN],
    rt.[RTURemark],
    rt.[RTURemarkBN]
FROM PS ps
FULL JOIN PO po ON po.[EmployeeID] = ps.[EmployeeID]
FULL JOIN IP ip ON ip.[EmployeeId] = COALESCE(ps.[EmployeeID], po.[EmployeeID])
FULL JOIN LV lv ON lv.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId])
FULL JOIN MV mv ON mv.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID])
FULL JOIN AR ar ON ar.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID])
FULL JOIN OO oo ON oo.[EmployeeId] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID], ar.[EmployeeID])
FULL JOIN RT rt ON rt.[EmployeeID] = COALESCE(ps.[EmployeeID], po.[EmployeeID], ip.[EmployeeId], lv.[EmployeeID], mv.[EmployeeID], ar.[EmployeeID], oo.[EmployeeId]);
GO
