-- Adds an Attachments JSON column to DirectMessage so direct messages can carry one or more file attachments.
-- Storage format: nvarchar(max) JSON array, e.g.
--   [{"FileId":42,"FileName":"plan.pdf","ContentType":"application/pdf","Size":18234}, ...]
-- Idempotent: only adds the column when it isn't already present.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'Attachments'
      AND Object_ID = Object_ID(N'dbo.DirectMessage')
)
BEGIN
    ALTER TABLE dbo.DirectMessage
    ADD Attachments NVARCHAR(MAX) NULL;
END
GO
