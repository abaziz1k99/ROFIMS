-- Add PostingOrder context columns to PostingMemberRemovalHistory
-- These columns track which posting order the removal originated from.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingMemberRemovalHistory]')
      AND name = N'PostingOrderMasterId'
)
BEGIN
    ALTER TABLE [dbo].[PostingMemberRemovalHistory]
        ADD [PostingOrderMasterId] INT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingMemberRemovalHistory]')
      AND name = N'PostingOrderNo'
)
BEGIN
    ALTER TABLE [dbo].[PostingMemberRemovalHistory]
        ADD [PostingOrderNo] NVARCHAR(100) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingMemberRemovalHistory]')
      AND name = N'PostingOrderApprovalStatusAtRemoval'
)
BEGIN
    ALTER TABLE [dbo].[PostingMemberRemovalHistory]
        ADD [PostingOrderApprovalStatusAtRemoval] NVARCHAR(20) NULL;
END
GO
