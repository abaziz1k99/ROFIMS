-- Create ChatGroup, ChatGroupMember, and GroupMessage tables for group messaging.
-- Run this against the same database used by Entity (DefaultConnection).

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChatGroup')
BEGIN
    CREATE TABLE [dbo].[ChatGroup] (
        [GroupId]       BIGINT IDENTITY(1,1) NOT NULL,
        [GroupName]     NVARCHAR(200) NOT NULL,
        [CreatedByUserId] NVARCHAR(450) NOT NULL,
        [InsertBy]      NVARCHAR(100) NULL,
        [UpdateBy]      NVARCHAR(100) NULL,
        [DateAdded]     DATETIMEOFFSET NOT NULL CONSTRAINT DF_ChatGroup_DateAdded DEFAULT (SYSDATETIMEOFFSET()),
        [DateUpdate]    DATETIMEOFFSET NOT NULL CONSTRAINT DF_ChatGroup_DateUpdate DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT [PK_ChatGroup] PRIMARY KEY ([GroupId])
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChatGroupMember')
BEGIN
    CREATE TABLE [dbo].[ChatGroupMember] (
        [MemberId]  BIGINT IDENTITY(1,1) NOT NULL,
        [GroupId]   BIGINT NOT NULL,
        [UserId]    NVARCHAR(450) NOT NULL,
        [Role]      NVARCHAR(50) NULL,
        [JoinedAt]  DATETIMEOFFSET NOT NULL CONSTRAINT DF_ChatGroupMember_JoinedAt DEFAULT (SYSDATETIMEOFFSET()),
        [InsertBy]  NVARCHAR(100) NULL,
        [UpdateBy]  NVARCHAR(100) NULL,
        [DateAdded] DATETIMEOFFSET NOT NULL CONSTRAINT DF_ChatGroupMember_DateAdded DEFAULT (SYSDATETIMEOFFSET()),
        [DateUpdate] DATETIMEOFFSET NOT NULL CONSTRAINT DF_ChatGroupMember_DateUpdate DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT [PK_ChatGroupMember] PRIMARY KEY ([MemberId]),
        CONSTRAINT [FK_ChatGroupMember_ChatGroup] FOREIGN KEY ([GroupId]) REFERENCES [dbo].[ChatGroup]([GroupId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_ChatGroupMember_GroupId] ON [dbo].[ChatGroupMember]([GroupId]);
    CREATE INDEX [IX_ChatGroupMember_UserId] ON [dbo].[ChatGroupMember]([UserId]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GroupMessage')
BEGIN
    CREATE TABLE [dbo].[GroupMessage] (
        [MessageId]     BIGINT IDENTITY(1,1) NOT NULL,
        [GroupId]       BIGINT NOT NULL,
        [SenderUserId]  NVARCHAR(450) NOT NULL,
        [MessageContent] NVARCHAR(2000) NOT NULL,
        [SentTime]      DATETIMEOFFSET NOT NULL CONSTRAINT DF_GroupMessage_SentTime DEFAULT (SYSDATETIMEOFFSET()),
        [IsSeen]        BIT NOT NULL DEFAULT 0,
        [IsDeleted]     BIT NOT NULL DEFAULT 0,
        [InsertBy]      NVARCHAR(100) NULL,
        [UpdateBy]      NVARCHAR(100) NULL,
        [DateAdded]     DATETIMEOFFSET NOT NULL CONSTRAINT DF_GroupMessage_DateAdded DEFAULT (SYSDATETIMEOFFSET()),
        [DateUpdate]    DATETIMEOFFSET NOT NULL CONSTRAINT DF_GroupMessage_DateUpdate DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT [PK_GroupMessage] PRIMARY KEY ([MessageId]),
        CONSTRAINT [FK_GroupMessage_ChatGroup] FOREIGN KEY ([GroupId]) REFERENCES [dbo].[ChatGroup]([GroupId]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_GroupMessage_GroupId] ON [dbo].[GroupMessage]([GroupId]);
    CREATE INDEX [IX_GroupMessage_SentTime] ON [dbo].[GroupMessage]([SentTime]);
END
GO

-- Add IsSeen to GroupMessage if table already existed without it.
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GroupMessage')
   AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.GroupMessage') AND name = 'IsSeen')
BEGIN
    ALTER TABLE [dbo].[GroupMessage] ADD [IsSeen] BIT NOT NULL DEFAULT 0;
END
GO
