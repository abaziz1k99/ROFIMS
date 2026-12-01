-- LeaveCardNumberConfig: singleton plain-integer counter for the auto-incrementing
-- ছুটির সনদপত্র নং- (Leave Certificate No.) printed on each approved leave card.
-- Mirrors RabIdSerial (MinId / CurrentId), but as a single global row.
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LeaveCardNumberConfig')
BEGIN
    CREATE TABLE [dbo].[LeaveCardNumberConfig](
        [ConfigId]      [int] IDENTITY(1,1) NOT NULL,
        [MinId]         [int] NOT NULL,
        [CurrentId]     [int] NULL,
        [CreatedBy]     [varchar](100) NOT NULL,
        [CreatedDate]   [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate]    [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_LeaveCardNumberConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC)
    );
END
GO
