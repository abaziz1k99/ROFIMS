-- Create Notice + NoticeRecipient tables for the admin Notice feature.
-- Run this against the same database used by Entity (DefaultConnection).

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notice')
BEGIN
    CREATE TABLE [dbo].[Notice] (
        [NoticeId]       INT IDENTITY(1,1) NOT NULL,
        [Topic]          NVARCHAR(300) NOT NULL,
        [Details]        NVARCHAR(MAX) NOT NULL,
        [ExpireDate]     DATETIMEOFFSET NULL,
        [AudienceType]   VARCHAR(20) NOT NULL CONSTRAINT DF_Notice_AudienceType DEFAULT ('All'),
        [Tags]           NVARCHAR(MAX) NULL,
        [IsComplete]     BIT NOT NULL CONSTRAINT DF_Notice_IsComplete DEFAULT (0),
        [IsActive]       BIT NOT NULL CONSTRAINT DF_Notice_IsActive DEFAULT (1),
        [HangfireJobId]  VARCHAR(100) NULL,
        [CreatedBy]      VARCHAR(100) NOT NULL,
        [CreatedDate]    DATETIMEOFFSET NOT NULL CONSTRAINT DF_Notice_CreatedDate DEFAULT (SYSDATETIMEOFFSET()),
        [LastUpdatedBy]  VARCHAR(100) NOT NULL,
        [Lastupdate]     DATETIMEOFFSET NOT NULL CONSTRAINT DF_Notice_Lastupdate DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT [PK_Notice] PRIMARY KEY ([NoticeId]),
        CONSTRAINT [CK_Notice_AudienceType] CHECK ([AudienceType] IN ('All','Specific'))
    );
    CREATE INDEX [IX_Notice_IsActive_ExpireDate] ON [dbo].[Notice]([IsActive], [ExpireDate]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoticeRecipient')
BEGIN
    CREATE TABLE [dbo].[NoticeRecipient] (
        [Id]        BIGINT IDENTITY(1,1) NOT NULL,
        [NoticeId]  INT NOT NULL,
        [UserId]    NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_NoticeRecipient] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NoticeRecipient_Notice] FOREIGN KEY ([NoticeId])
            REFERENCES [dbo].[Notice]([NoticeId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_NoticeRecipient_NoticeId] ON [dbo].[NoticeRecipient]([NoticeId]);
    CREATE INDEX [IX_NoticeRecipient_UserId] ON [dbo].[NoticeRecipient]([UserId]);
END
GO
