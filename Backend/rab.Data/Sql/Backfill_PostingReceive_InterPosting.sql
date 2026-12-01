-- Backfill PostingReceive records for InterPosting notesheets that were
-- finally approved but never got PostingReceive rows created.
-- Run this once after deploying the updated ApproveNoteSheetInfoHandler.

INSERT INTO [dbo].[PostingReceive]
    ([DraftPostingMasterId], [DraftPostingDetailId], [NoteSheetId],
     [EmployeeId], [TransferRabUnitId], [ReceiveStatus],
     [CreatedBy], [CreatedDate])
SELECT
    ns.[DraftPostingMasterId],
    did.[Id]                   AS DraftPostingDetailId,
    ns.[NoteSheetId],
    did.[EmployeeId],
    did.[TransferRabUnitId],
    N'Pending',
    N'system',
    SYSDATETIMEOFFSET()
FROM [dbo].[NoteSheetInfo] ns
INNER JOIN [dbo].[DraftInterPostingDetail] did
    ON did.[DraftInterPostingMasterId] = ns.[DraftPostingMasterId]
WHERE ns.[NoteSheetType]       = N'InterPosting'
  AND ns.[FinalApprovalStatus] = N'approve'
  AND ns.[DraftPostingMasterId] IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM [dbo].[PostingReceive] pr
      WHERE pr.[DraftPostingMasterId] = ns.[DraftPostingMasterId]
        AND pr.[EmployeeId]           = did.[EmployeeId]
  );
