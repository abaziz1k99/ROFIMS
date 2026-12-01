-- Creates the AuditLog table used by the CRUD audit logging pipeline (Audit.NET).
--
-- The Entity DbContext is database-first (EF Core Power Tools scaffold), so schema
-- changes are applied via these SQL scripts rather than EF migrations. This script
-- IS the migration for the audit feature.
--
-- INDEX POLICY (mandatory): create ONLY the two indexes below. Over-indexing the
-- audit table cripples the write path (every business write also writes an audit row).
--   IX_AuditLog_Table_Timestamp : (TableName, TimestampUtc DESC) - "this table's recent history"
--   IX_AuditLog_UserId          : (UserId)                       - "what did this user do"
--
-- Apply once. Idempotent: skips if table already exists.

IF NOT EXISTS (
    SELECT 1
    FROM   sys.tables
    WHERE  name = N'AuditLog'
    AND    SCHEMA_NAME(schema_id) = N'dbo'
)
BEGIN
    CREATE TABLE [dbo].[AuditLog]
    (
        [Id]             BIGINT IDENTITY(1,1) NOT NULL,
        [TableName]      NVARCHAR(256)   NOT NULL,
        [Action]         NVARCHAR(16)    NOT NULL,   -- Created | Updated | Deleted
        [KeyValues]      NVARCHAR(MAX)   NULL,       -- PK as JSON
        [OldValues]      NVARCHAR(MAX)   NULL,       -- JSON, null on Create
        [NewValues]      NVARCHAR(MAX)   NULL,       -- JSON, null on Delete
        [ChangedColumns] NVARCHAR(MAX)   NULL,       -- JSON array of changed column names
        [UserId]         NVARCHAR(256)   NULL,
        [UserName]       NVARCHAR(256)   NULL,
        [TimestampUtc]   DATETIME2(7)    NOT NULL CONSTRAINT [DF_AuditLog_TimestampUtc] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_AuditLog] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    CREATE NONCLUSTERED INDEX [IX_AuditLog_Table_Timestamp]
        ON [dbo].[AuditLog] ([TableName] ASC, [TimestampUtc] DESC);

    CREATE NONCLUSTERED INDEX [IX_AuditLog_UserId]
        ON [dbo].[AuditLog] ([UserId] ASC);
END
GO
