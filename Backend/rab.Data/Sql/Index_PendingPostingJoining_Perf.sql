-- Performance indexes for vw_PendingPostingJoining (pending-posting-joining and
-- pending-joining-transfer-unit pages). Each OUTER APPLY in the view probes these
-- per row; without them SQL Server falls back to scans.
-- Idempotent — safe to re-run.

-- PostingReceive is always filtered by ReceiveStatus = 'Pending'.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PostingReceive_ReceiveStatus' AND object_id = OBJECT_ID('dbo.PostingReceive'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PostingReceive_ReceiveStatus
        ON [dbo].[PostingReceive] ([ReceiveStatus])
        INCLUDE ([EmployeeId], [DraftPostingMasterId], [TransferRabUnitId], [NoteSheetId]);
END
GO

-- prs apply: employee's currently-active RAB service.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PreviousRABServiceInfo_Emp_Active' AND object_id = OBJECT_ID('dbo.PreviousRABServiceInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PreviousRABServiceInfo_Emp_Active
        ON [dbo].[PreviousRABServiceInfo] ([EmployeeID], [IsCurrentlyActive])
        INCLUDE ([RABUnitCodeId], [PreviousRABServiceID]);
END
GO

-- mv apply: latest movement for this posting order.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MovementInfo_OfficeOrderId' AND object_id = OBJECT_ID('dbo.MovementInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_MovementInfo_OfficeOrderId
        ON [dbo].[MovementInfo] ([OfficeOrderId], [Status])
        INCLUDE ([MoveOrderType]);
END
GO

-- abs_ps apply: employee's active Absent present-status.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PresentStatusInfo_Emp_Active_Type' AND object_id = OBJECT_ID('dbo.PresentStatusInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PresentStatusInfo_Emp_Active_Type
        ON [dbo].[PresentStatusInfo] ([EmployeeID], [IsActive], [PresentStatusType]);
END
GO

-- rabrank apply: RAB-equivalent rank lookup (TOP 1 by SortOrder per employee rank).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RankEquivalent_MotherOrgRank' AND object_id = OBJECT_ID('dbo.RankEquivalent'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_RankEquivalent_MotherOrgRank
        ON [dbo].[RankEquivalent] ([MotherOrgRankId], [SortOrder], [EquivalentNameID]);
END
GO

-- PostingOrderMaster joined by NoteSheetId (also helps the posting-order list).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PostingOrderMaster_NoteSheetId' AND object_id = OBJECT_ID('dbo.PostingOrderMaster'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PostingOrderMaster_NoteSheetId
        ON [dbo].[PostingOrderMaster] ([NoteSheetId], [IsDeleted])
        INCLUDE ([PostingOrderNo], [PostingOrderDate], [PostingType], [ApprovalStatus]);
END
GO

-- PostingOrderDetail joined by (PostingOrderMasterId, EmployeeId).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PostingOrderDetail_Master_Emp' AND object_id = OBJECT_ID('dbo.PostingOrderDetail'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PostingOrderDetail_Master_Emp
        ON [dbo].[PostingOrderDetail] ([PostingOrderMasterId], [EmployeeId], [IsDeleted])
        INCLUDE ([JoinStatus], [CancelReason], [CancelledBy], [CancelledDate]);
END
GO
