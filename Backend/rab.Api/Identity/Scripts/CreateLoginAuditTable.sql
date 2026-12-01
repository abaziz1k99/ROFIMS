-- Create LoginAudit table for tracking login attempts
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LoginAudits')
BEGIN
    CREATE TABLE [dbo].[LoginAudits] (
        [Id]              INT             IDENTITY(1,1) NOT NULL,
        [AttemptedEmail]  NVARCHAR(256)   NOT NULL,
        [AttemptedAt]     DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
        [IsSuccess]       BIT             NOT NULL DEFAULT 0,
        [FailureReason]   NVARCHAR(50)    NULL,
        [IpAddress]       NVARCHAR(50)    NULL,
        [MacAddress]      NVARCHAR(50)    NULL,
        [UserAgent]       NVARCHAR(500)   NULL,
        [UserId]          NVARCHAR(450)   NULL,
        CONSTRAINT [PK_LoginAudits] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    -- Index for querying by email
    CREATE NONCLUSTERED INDEX [IX_LoginAudits_AttemptedEmail]
        ON [dbo].[LoginAudits] ([AttemptedEmail]);

    -- Index for querying by date range
    CREATE NONCLUSTERED INDEX [IX_LoginAudits_AttemptedAt]
        ON [dbo].[LoginAudits] ([AttemptedAt] DESC);

    -- Index for querying by user
    CREATE NONCLUSTERED INDEX [IX_LoginAudits_UserId]
        ON [dbo].[LoginAudits] ([UserId]);
END
GO
