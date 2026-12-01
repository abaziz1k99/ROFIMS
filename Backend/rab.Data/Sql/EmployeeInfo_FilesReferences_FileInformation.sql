-- Add FilesReferences column to EmployeeInfo (stores JSON array of { FileId, fileName })
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.EmployeeInfo') AND name = 'FilesReferences')
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [FilesReferences] NVARCHAR(MAX) NULL;
END
GO

-- Create FileInformation table for uploaded file metadata and path
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'FileInformation')
BEGIN
    CREATE TABLE [dbo].[FileInformation] (
        [FileID] INT IDENTITY(1,1) PRIMARY KEY,
        [FileName] NVARCHAR(255) NOT NULL,
        [FilePath] NVARCHAR(1024) NOT NULL,
        [FileSize] BIGINT NULL,
        [FileType] NVARCHAR(50) NULL,
        [FileByte] VARBINARY(MAX) NULL,
        [CorrelationId] UNIQUEIDENTIFIER NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [CreatedDate] DATETIMEOFFSET(7) DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy] NVARCHAR(100) NULL,
        [LastUpdate] DATETIMEOFFSET(7) DEFAULT SYSDATETIMEOFFSET()
    );
END
GO
