-- Performance indexes for vw_EmployeePostingProcessingStatus view.
-- Run once on the database.

-- 1. NoteSheetInfo: composite index for the CTE joins
--    Covers: DraftPostingMasterId + NoteSheetType + IsDeleted filter
--    Includes columns read by the view to avoid key lookups
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_NoteSheetInfo_DraftPostingMasterId_Type' AND object_id = OBJECT_ID('dbo.NoteSheetInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_NoteSheetInfo_DraftPostingMasterId_Type
    ON [dbo].[NoteSheetInfo] (DraftPostingMasterId, NoteSheetType, IsDeleted)
    INCLUDE (NoteSheetId, NoteSheetNo, CurrentStatus, FinalApprovalStatus);
END
GO

-- 2. PostingReceive: composite index for the CTE joins
--    Covers: EmployeeId + DraftPostingMasterId lookup
--    Includes ReceiveStatus to avoid key lookup
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PostingReceive_Employee_DraftMaster' AND object_id = OBJECT_ID('dbo.PostingReceive'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_PostingReceive_Employee_DraftMaster
    ON [dbo].[PostingReceive] (EmployeeId, DraftPostingMasterId)
    INCLUDE (ReceiveStatus);
END
GO
