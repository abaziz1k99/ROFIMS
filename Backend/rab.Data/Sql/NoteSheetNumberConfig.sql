IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetNumberConfig')
BEGIN
    CREATE TABLE [dbo].[NoteSheetNumberConfig](
        [ConfigId]       [int] IDENTITY(1,1) NOT NULL,
        [NoteSheetType]  [nvarchar](50) NOT NULL,
        [Prefix]         [nvarchar](50) NOT NULL,
        [StartNumber]    [int] NOT NULL,
        [CurrentNumber]  [int] NOT NULL,
        [CurrentYear]    [int] NOT NULL,
        [CurrentMonth]   [int] NOT NULL,
        [Status]         [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]      [varchar](100) NOT NULL,
        [CreatedDate]    [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]  [varchar](100) NOT NULL,
        [Lastupdate]     [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_NoteSheetNumberConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC),
        CONSTRAINT [UQ_NoteSheetNumberConfig_Type] UNIQUE ([NoteSheetType])
    );
END
GO
