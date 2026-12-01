-- Create UserNotification table for persistent user notifications.
-- Run this against the same database used by Entity (DefaultConnection).

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserNotification')
BEGIN
    CREATE TABLE [dbo].[UserNotification] (
        [Id]              BIGINT IDENTITY(1,1) NOT NULL,
        [RecipientUserId] NVARCHAR(450) NOT NULL,
        [Type]            NVARCHAR(100) NOT NULL,
        [Title]           NVARCHAR(200) NOT NULL,
        [Message]         NVARCHAR(500) NOT NULL,
        [Link]            NVARCHAR(500) NULL,
        [DataJson]        NVARCHAR(2000) NULL,
        [IsRead]          BIT NOT NULL DEFAULT 0,
        [CreatedAt]       DATETIMEOFFSET NOT NULL CONSTRAINT DF_UserNotification_CreatedAt DEFAULT (SYSDATETIMEOFFSET()),
        [SourceId]        INT NULL,
        CONSTRAINT [PK_UserNotification] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_UserNotification_RecipientUserId] ON [dbo].[UserNotification]([RecipientUserId]);
    CREATE INDEX [IX_UserNotification_CreatedAt] ON [dbo].[UserNotification]([CreatedAt] DESC);
END
GO
