-- Table: LeaveApplication (System Generated Leave - apply and approve/reject workflow)
-- Run this script if the table is missing.
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LeaveApplication')
BEGIN
    CREATE TABLE [dbo].[LeaveApplication](
        [LeaveApplicationId] [int] IDENTITY(1,1) NOT NULL,
        [ApplicantEmployeeId] [int] NOT NULL,
        [AppliedByEmployeeId] [int] NOT NULL,
        [LeaveTypeId] [int] NOT NULL,
        [FromDate] [date] NOT NULL,
        [ToDate] [date] NOT NULL,
        [RelieverEmployeeId] [int] NULL,
        [AddressDuringLeave] [nvarchar](500) NULL,
        [Remarks] [nvarchar](450) NULL,
        [FinalApproverId] [int] NULL,
        [LeaveApplicationStatusId] [int] NOT NULL,
        [ApprovedByEmployeeId] [int] NULL,
        [ApprovedDate] [date] NULL,
        [DeclinedByEmployeeId] [int] NULL,
        [DeclinedDate] [date] NULL,
        [Remark] [nvarchar](450) NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_LeaveApplication] PRIMARY KEY CLUSTERED ([LeaveApplicationId] ASC)
    );
    ALTER TABLE [dbo].[LeaveApplication] ADD CONSTRAINT [DF_LeaveApplication_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];
    ALTER TABLE [dbo].[LeaveApplication] ADD CONSTRAINT [DF_LeaveApplication_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];
    PRINT 'Table LeaveApplication created.';
END
ELSE
    PRINT 'Table LeaveApplication already exists.';
GO
