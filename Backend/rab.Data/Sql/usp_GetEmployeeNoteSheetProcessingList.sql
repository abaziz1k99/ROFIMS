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
