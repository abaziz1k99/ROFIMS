IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetApproverConfig')
BEGIN
    CREATE TABLE [dbo].[NoteSheetApproverConfig](
        [ConfigId]              [int] IDENTITY(1,1) NOT NULL,
        [NoteSheetType]         [nvarchar](50) NOT NULL,
        [Status]                [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]             [varchar](100) NOT NULL,
        [CreatedDate]           [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]         [varchar](100) NOT NULL,
        [Lastupdate]            [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_NoteSheetApproverConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC),
        CONSTRAINT [UQ_NoteSheetApproverConfig_Type] UNIQUE ([NoteSheetType])
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetApproverConfigDetail')
BEGIN
    CREATE TABLE [dbo].[NoteSheetApproverConfigDetail](
        [DetailId]      [int] IDENTITY(1,1) NOT NULL,
        [ConfigId]      [int] NOT NULL,
        [RoleType]      [nvarchar](50) NOT NULL,   -- 'Initiator', 'Recommender', 'FinalApprover'
        [EmployeeId]    [int] NOT NULL,
        CONSTRAINT [PK_NoteSheetApproverConfigDetail] PRIMARY KEY CLUSTERED ([DetailId] ASC),
        CONSTRAINT [FK_NoteSheetApproverConfigDetail_Config]
            FOREIGN KEY ([ConfigId])
            REFERENCES [dbo].[NoteSheetApproverConfig]([ConfigId])
            ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_NoteSheetApproverConfigDetail_ConfigId]
        ON [dbo].[NoteSheetApproverConfigDetail]([ConfigId]);

    CREATE NONCLUSTERED INDEX [IX_NoteSheetApproverConfigDetail_RoleType]
        ON [dbo].[NoteSheetApproverConfigDetail]([ConfigId], [RoleType]);
END
GO
