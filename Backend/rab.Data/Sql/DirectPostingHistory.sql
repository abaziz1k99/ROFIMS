-- Create DirectPostingHistory table if not exists.
-- Tracks each Direct Join (Supernumerary -> Serving) and Direct Transfer action
-- performed from the Service Posting Entry screen. Run on the ROFIMS database.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DirectPostingHistory')
BEGIN
    CREATE TABLE [dbo].[DirectPostingHistory] (
        [DirectPostingHistoryId] INT IDENTITY(1,1) NOT NULL,
        [EmployeeID] INT NOT NULL,
        [RABID] NVARCHAR(50) NULL,
        -- 'DirectJoin' | 'DirectTransfer'
        [ActionType] VARCHAR(20) NOT NULL,
        -- New posting battalion / unit (CommonCode RabUnit).
        [RABUnitCodeId] INT NULL,
        -- New posting start date.
        [ServiceFrom] DATE NULL,
        [Appointment] INT NULL,
        [PerformedBy] NVARCHAR(100) NULL,
        [PerformedDate] DATETIMEOFFSET NOT NULL
            CONSTRAINT [DF_DirectPostingHistory_PerformedDate] DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_DirectPostingHistory] PRIMARY KEY ([DirectPostingHistoryId]),
        CONSTRAINT [CK_DirectPostingHistory_ActionType] CHECK ([ActionType] IN ('DirectJoin','DirectTransfer')),
        CONSTRAINT [FK_DirectPostingHistory_EmployeeInfo] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeInfo] ([EmployeeID]),
        CONSTRAINT [FK_DirectPostingHistory_CommonCode_RABUnit] FOREIGN KEY ([RABUnitCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_DirectPostingHistory_CommonCode_Appointment] FOREIGN KEY ([Appointment]) REFERENCES [dbo].[CommonCode] ([CodeId])
    );
    PRINT 'Table DirectPostingHistory created.';
END
ELSE
    PRINT 'Table DirectPostingHistory already exists.';
GO
