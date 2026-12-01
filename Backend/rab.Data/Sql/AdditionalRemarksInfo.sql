-- =============================================
-- Table: AdditionalRemarksInfo
-- Description: Stores additional remarks/notes for employees
-- Primary Key: EmployeeID (Foreign Key to EmployeeInfo)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AdditionalRemarksInfo]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AdditionalRemarksInfo](
        [AdditionalRemarksId] [int] IDENTITY(1,1) NOT NULL,
        [EmployeeID] [int] NOT NULL,
        [AdditionalRemarks] [nvarchar](2000) NULL,
        [IsConfidential] [bit] NOT NULL,
        [CreatedBy] [varchar](100) NOT NULL,
        [CreatedDate] [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy] [varchar](100) NOT NULL,
        [Lastupdate] [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_AdditionalRemarksInfo] PRIMARY KEY CLUSTERED
        (
            [AdditionalRemarksId] ASC
        ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY];

    -- Add Foreign Key Constraint to EmployeeInfo
    ALTER TABLE [dbo].[AdditionalRemarksInfo]
    ADD CONSTRAINT [FK_AdditionalRemarksInfo_EmployeeInfo] 
    FOREIGN KEY([EmployeeID])
    REFERENCES [dbo].[EmployeeInfo] ([EmployeeID])
    ON DELETE CASCADE;

    -- Add Default Constraints for CreatedDate and Lastupdate
    ALTER TABLE [dbo].[AdditionalRemarksInfo]
    ADD CONSTRAINT [DF_AdditionalRemarksInfo_CreatedDate] 
    DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];

    ALTER TABLE [dbo].[AdditionalRemarksInfo]
    ADD CONSTRAINT [DF_AdditionalRemarksInfo_Lastupdate]
    DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];

    ALTER TABLE [dbo].[AdditionalRemarksInfo]
    ADD CONSTRAINT [DF_AdditionalRemarksInfo_IsConfidential]
    DEFAULT ((0)) FOR [IsConfidential];

    PRINT 'Table [dbo].[AdditionalRemarksInfo] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [dbo].[AdditionalRemarksInfo] already exists.';
END
GO

-- =============================================
-- Migration: Add IsConfidential column to existing table
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AdditionalRemarksInfo]') AND type in (N'U'))
   AND NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'IsConfidential' AND Object_ID = OBJECT_ID(N'[dbo].[AdditionalRemarksInfo]'))
BEGIN
    ALTER TABLE [dbo].[AdditionalRemarksInfo]
    ADD [IsConfidential] [bit] NOT NULL CONSTRAINT [DF_AdditionalRemarksInfo_IsConfidential] DEFAULT ((0));

    PRINT 'Column [IsConfidential] added to [dbo].[AdditionalRemarksInfo].';
END
GO

-- =============================================
-- Indexes (Optional - for better query performance)
-- =============================================

-- Index on EmployeeID (already covered by Primary Key, but can add non-clustered if needed)
-- IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AdditionalRemarksInfo_EmployeeID')
-- BEGIN
--     CREATE NONCLUSTERED INDEX [IX_AdditionalRemarksInfo_EmployeeID]
--     ON [dbo].[AdditionalRemarksInfo] ([EmployeeID]);
-- END
-- GO
