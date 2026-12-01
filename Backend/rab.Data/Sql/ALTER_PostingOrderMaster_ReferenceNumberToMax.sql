-- Expand ReferenceNumber column on PostingOrderMaster to NVARCHAR(MAX)
-- Required because ReferenceNumber now stores a JSON array of references
-- (সূত্র) — the first is the linked note-sheet's number + approval date, and
-- more can be added. A single legacy plain-string value still parses fine.

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PostingOrderMaster]')
      AND name = 'ReferenceNumber'
      AND max_length <> -1   -- -1 means MAX; anything else is a fixed length
)
BEGIN
    ALTER TABLE [dbo].[PostingOrderMaster]
    ALTER COLUMN [ReferenceNumber] NVARCHAR(MAX) NULL;
    PRINT 'PostingOrderMaster.ReferenceNumber changed to NVARCHAR(MAX)';
END
ELSE
BEGIN
    PRINT 'PostingOrderMaster.ReferenceNumber is already NVARCHAR(MAX) — no change needed';
END
GO
