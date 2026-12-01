-- Expand Remarks column on PostingOrderMaster to NVARCHAR(MAX)
-- Required because Remarks now stores Rich Text (HTML) from the editor.

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingOrderMaster]')
      AND name = 'Remarks'
      AND max_length <> -1   -- -1 means MAX; anything else is a fixed length
)
BEGIN
    ALTER TABLE [dbo].[PostingOrderMaster]
    ALTER COLUMN [Remarks] NVARCHAR(MAX) NULL;
    PRINT 'PostingOrderMaster.Remarks changed to NVARCHAR(MAX)';
END
ELSE
BEGIN
    PRINT 'PostingOrderMaster.Remarks is already NVARCHAR(MAX) — no change needed';
END
GO
