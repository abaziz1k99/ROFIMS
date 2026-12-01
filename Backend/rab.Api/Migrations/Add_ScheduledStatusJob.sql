-- ============================================================================
-- Create ScheduledStatusJob:
--   Generic tracking row for Hangfire-scheduled deferred actions, keyed by
--   (SourceType, SourceId). One row per deferred action:
--     - SourceType='Movement',      SourceId=MovementId
--         → MovementMembershipSideEffects fires on Date of Reduce
--     - SourceType='PresentStatus', SourceId=PresentStatusID
--         → PresentStatusInfo Regular-Posting-Out activation fires on Date of Reduce
--   Hangfire's own job tables are opaque; this is the pointer the app uses
--   to find / cancel / replace jobs when the source row is edited.
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.tables WHERE Name = N'ScheduledStatusJob' AND SCHEMA_NAME(schema_id) = N'dbo'
)
BEGIN
    CREATE TABLE dbo.ScheduledStatusJob (
        SourceType       VARCHAR(50)     NOT NULL,
        SourceId         INT             NOT NULL,
        HangfireJobId    VARCHAR(50)     NOT NULL,
        ScheduledForUtc  DATETIMEOFFSET  NOT NULL,
        Status           VARCHAR(20)     NOT NULL,
        CreatedBy        VARCHAR(100)    NOT NULL,
        CreatedDate      DATETIMEOFFSET  NOT NULL CONSTRAINT DF_ScheduledStatusJob_CreatedDate DEFAULT (SYSDATETIMEOFFSET()),
        LastUpdatedBy    VARCHAR(100)    NOT NULL,
        Lastupdate       DATETIMEOFFSET  NOT NULL CONSTRAINT DF_ScheduledStatusJob_Lastupdate  DEFAULT (SYSDATETIMEOFFSET()),

        CONSTRAINT PK_ScheduledStatusJob PRIMARY KEY CLUSTERED (SourceType, SourceId),
        CONSTRAINT CK_ScheduledStatusJob_Status
            CHECK (Status IN ('Scheduled', 'Executed', 'Cancelled', 'Failed')),
        CONSTRAINT CK_ScheduledStatusJob_SourceType
            CHECK (SourceType IN ('Movement', 'PresentStatus'))
    );

    -- Drives the defensive daily sweep (PR 3): "find all Scheduled rows whose
    -- ScheduledForUtc is in the past so we can re-run them".
    CREATE NONCLUSTERED INDEX IX_ScheduledStatusJob_Status_ScheduledForUtc
        ON dbo.ScheduledStatusJob (Status, ScheduledForUtc);
END
GO

PRINT '✓ ScheduledStatusJob table ready';
GO
