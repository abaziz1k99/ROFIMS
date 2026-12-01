-- Adds the LeaveApplicationReturnHistory child table — audit trail of every "Return to applicant"
-- action on a LeaveApplication. Visible only to the applicant; multiple returns per application
-- are supported.

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LeaveApplicationReturnHistory')
BEGIN
    CREATE TABLE [dbo].[LeaveApplicationReturnHistory](
        [LeaveApplicationReturnHistoryId] [int] IDENTITY(1,1) NOT NULL,
        [LeaveApplicationId]              [int] NOT NULL,
        [ReturnedByEmployeeId]            [int] NOT NULL,
        [ReturnedDate]                    [datetimeoffset](7) NOT NULL,
        [Reason]                          [nvarchar](1000) NULL,
        CONSTRAINT [PK_LeaveApplicationReturnHistory] PRIMARY KEY CLUSTERED ([LeaveApplicationReturnHistoryId] ASC),
        CONSTRAINT [FK_LeaveApplicationReturnHistory_LeaveApplication]
            FOREIGN KEY ([LeaveApplicationId])
            REFERENCES [dbo].[LeaveApplication]([LeaveApplicationId])
            ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_LeaveApplicationReturnHistory_LeaveApplicationId]
        ON [dbo].[LeaveApplicationReturnHistory]([LeaveApplicationId]);

    PRINT 'Table LeaveApplicationReturnHistory created.';
END
ELSE
    PRINT 'Table LeaveApplicationReturnHistory already exists.';
GO
