-- Adds an Attachments JSON column to GroupMessage so group messages can carry one or more file attachments.
-- Storage format: nvarchar(max) JSON array, e.g.
--   [{"FileId":42,"FileName":"plan.pdf","ContentType":"application/pdf","Size":18234}, ...]
-- Also relaxes the MessageContent column to allow NULL so a message with only attachments is valid.
-- Idempotent: safe to run multiple times.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'Attachments'
      AND Object_ID = Object_ID(N'dbo.GroupMessage')
)
BEGIN
    ALTER TABLE dbo.GroupMessage
    ADD Attachments NVARCHAR(MAX) NULL;
END
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'MessageContent'
      AND Object_ID = Object_ID(N'dbo.GroupMessage')
      AND is_nullable = 0
)
BEGIN
    ALTER TABLE dbo.GroupMessage
    ALTER COLUMN MessageContent NVARCHAR(2000) NULL;
END
GO
