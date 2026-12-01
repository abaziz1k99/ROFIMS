-- Create ExBdLeaveApplication table for Ex-BD (External Bangladesh) Leave feature
-- Workflow: Received → Processing → Approved → Cleared

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ExBdLeaveApplication')
BEGIN
    CREATE TABLE [dbo].[ExBdLeaveApplication] (
        [ExBdLeaveApplicationId] INT IDENTITY(1,1) PRIMARY KEY,
        [ApplicationDate]        DATE NOT NULL,
        [ApplicantEmployeeId]    INT NOT NULL,
        [VisitTypeId]            INT NULL,
        [DestinationCountriesJson] NVARCHAR(MAX) NULL,
        [FromDate]               DATE NOT NULL,
        [ToDate]                 DATE NOT NULL,
        [TotalDays]              INT NOT NULL,
        [FamilyMembersJson]      NVARCHAR(MAX) NULL,
        [FilesReferencesJson]    NVARCHAR(MAX) NULL,
        [ApplicationStatus]      VARCHAR(50) NOT NULL DEFAULT 'Processing',
        [NoteSheetId]            INT NULL,
        [Remarks]                NVARCHAR(MAX) NULL,
        [CreatedBy]              VARCHAR(100) NULL,
        [CreatedDate]            DATETIMEOFFSET NULL,
        [LastUpdatedBy]          VARCHAR(100) NULL,
        [Lastupdate]             DATETIMEOFFSET NULL,
        [IsDeleted]              BIT NOT NULL DEFAULT 0,
        [DeletedBy]              VARCHAR(100) NULL
    );
END
GO
