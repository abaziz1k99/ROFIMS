-- Add SubText column to PostingOrderMaster
-- SubText is a secondary rich-text field shown between Posting Text and Note on the generate form.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingOrderMaster]')
      AND name = 'SubText'
)
BEGIN
    ALTER TABLE [dbo].[PostingOrderMaster]
    ADD [SubText] NVARCHAR(MAX) NULL;
    PRINT 'PostingOrderMaster.SubText column added';
END
ELSE
BEGIN
    PRINT 'PostingOrderMaster.SubText already exists — no change needed';
END
GO
