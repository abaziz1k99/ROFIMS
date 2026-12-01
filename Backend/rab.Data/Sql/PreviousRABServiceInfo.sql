-- Create PreviousRABServiceInfo table if not exists
-- Run this script on your ROFIMS database if the table is missing (data not saving).

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PreviousRABServiceInfo')
BEGIN
    CREATE TABLE [dbo].[PreviousRABServiceInfo] (
        [EmployeeID] INT NOT NULL,
        [PreviousRABServiceID] INT NOT NULL,
        [RABUnitCodeId] INT NULL,
        [RABWingCodeId] INT NULL,
        [RABBranchCodeId] INT NULL,
        [RABSubBranchCodeId] INT NULL,
        [RABSectionCodeId] INT NULL,
        [RABSubSectionCodeId] INT NULL,
        [ServiceFrom] DATE NULL,
        [ServiceTo] DATE NULL,
        [ServiceFromPrecision] CHAR(1) NULL,
        [ServiceToPrecision] CHAR(1) NULL,
        [Appointment] INT NULL,
        [PostingAuth] NVARCHAR(100) NULL,
        [Remarks] NVARCHAR(450) NULL,
        [DocumentPath] NVARCHAR(500) NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [CreatedDate] DATETIMEOFFSET NOT NULL CONSTRAINT [DF_PreviousRABServiceInfo_CreatedDate] DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy] NVARCHAR(100) NULL,
        [Lastupdate] DATETIMEOFFSET NOT NULL CONSTRAINT [DF_PreviousRABServiceInfo_Lastupdate] DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_PreviousRABServiceInfo] PRIMARY KEY ([EmployeeID], [PreviousRABServiceID]),
        CONSTRAINT [CK_PreviousRABServiceInfo_ServiceFromPrecision] CHECK ([ServiceFromPrecision] IS NULL OR [ServiceFromPrecision] IN ('D','M','Y')),
        CONSTRAINT [CK_PreviousRABServiceInfo_ServiceToPrecision] CHECK ([ServiceToPrecision] IS NULL OR [ServiceToPrecision] IN ('D','M','Y')),
        CONSTRAINT [FK_PreviousRABServiceInfo_EmployeeInfo] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeInfo] ([EmployeeID]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABUnit] FOREIGN KEY ([RABUnitCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABWing] FOREIGN KEY ([RABWingCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABBranch] FOREIGN KEY ([RABBranchCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSubBranch] FOREIGN KEY ([RABSubBranchCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSection] FOREIGN KEY ([RABSectionCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_RABSubSection] FOREIGN KEY ([RABSubSectionCodeId]) REFERENCES [dbo].[CommonCode] ([CodeId]),
        CONSTRAINT [FK_PreviousRABServiceInfo_CommonCode_Appointment] FOREIGN KEY ([Appointment]) REFERENCES [dbo].[CommonCode] ([CodeId])
    );
    PRINT 'Table PreviousRABServiceInfo created.';
END
ELSE
    PRINT 'Table PreviousRABServiceInfo already exists.';
GO
