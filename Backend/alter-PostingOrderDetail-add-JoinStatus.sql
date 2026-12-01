-- ============================================================================
-- Add PostingOrderDetail.JoinStatus + cancel-audit columns.
--
-- Per-member joining state stored directly on the posting-order line.
-- Values: 'Pending' | 'Received' | 'Cancel' (nullable). Lets the posting-order
-- preview show a Join Status per employee without resolving the PostingReceive
-- join at read time.
--
-- Cancel audit (set when JoinStatus -> 'Cancel' from the Pending Posting Joining
-- page; keeps the general Remarks column clean):
--   CancelReason  – why the joining was cancelled
--   CancelledBy   – user who cancelled
--   CancelledDate – when
--
-- This script:
--   1. Adds the columns if missing (all NULLABLE).
--   2. Backfills JoinStatus from PostingReceive (same match the
--      vw_NewPostingOrderWithEmployees view uses: NoteSheet -> DraftPostingMaster
--      + EmployeeId). A 'Received' receive maps to 'Received'; everything else
--      (incl. no receive record) maps to 'Pending', matching the lifecycle where
--      a generated posting-order line starts as 'Pending'.
--
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'JoinStatus' AND Object_ID = Object_ID(N'dbo.PostingOrderDetail')
)
BEGIN
    ALTER TABLE dbo.PostingOrderDetail
        ADD JoinStatus NVARCHAR(30) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'CancelReason' AND Object_ID = Object_ID(N'dbo.PostingOrderDetail')
)
BEGIN
    ALTER TABLE dbo.PostingOrderDetail
        ADD CancelReason  NVARCHAR(500)  NULL,
            CancelledBy   NVARCHAR(100)  NULL,
            CancelledDate DATETIMEOFFSET NULL;
END
GO

-- Backfill from PostingReceive: 'Received' stays 'Received'; everything else
-- (incl. no receive record) becomes 'Pending'.
UPDATE pd
SET pd.JoinStatus = CASE WHEN pr.ReceiveStatus = N'Received' THEN N'Received' ELSE N'Pending' END
FROM dbo.PostingOrderDetail pd
INNER JOIN dbo.PostingOrderMaster pm ON pm.Id = pd.PostingOrderMasterId
LEFT JOIN dbo.NoteSheetInfo ns      ON ns.NoteSheetId = pm.NoteSheetId
LEFT JOIN dbo.PostingReceive pr     ON pr.DraftPostingMasterId = ns.DraftPostingMasterId
                                   AND pr.EmployeeId = pd.EmployeeId;
GO

PRINT '✓ PostingOrderDetail.JoinStatus ready (column + backfill)';
GO
