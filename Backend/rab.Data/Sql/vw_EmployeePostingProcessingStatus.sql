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
