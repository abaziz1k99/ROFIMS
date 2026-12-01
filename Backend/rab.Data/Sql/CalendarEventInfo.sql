-- =============================================
-- Table: CalendarEventInfo
-- Description: Pending tasks and upcoming events for calendar (reminders)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CalendarEventInfo]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CalendarEventInfo](
        [CalendarEventId] [int] IDENTITY(1,1) NOT NULL,
        [Title] [nvarchar](500) NOT NULL,
        [StartDate] [datetimeoffset](7) NOT NULL,
        [EndDate] [datetimeoffset](7) NULL,
        [AllDay] [bit] NOT NULL CONSTRAINT [DF_CalendarEventInfo_AllDay] DEFAULT ((0)),
        [Description] [nvarchar](2000) NULL,
        [Reminder] [nvarchar](200) NULL,
        [EventType] [varchar](50) NULL,
        [Color] [varchar](20) NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_CalendarEventInfo] PRIMARY KEY CLUSTERED ([CalendarEventId] ASC)
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY];

    ALTER TABLE [dbo].[CalendarEventInfo]
    ADD CONSTRAINT [DF_CalendarEventInfo_CreatedDate]
    DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];

    ALTER TABLE [dbo].[CalendarEventInfo]
    ADD CONSTRAINT [DF_CalendarEventInfo_Lastupdate]
    DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];

    PRINT 'Table [dbo].[CalendarEventInfo] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[CalendarEventInfo] already exists.';
END
GO
