IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PostingOrderNumberConfig')
BEGIN
    CREATE TABLE [dbo].[PostingOrderNumberConfig](
        [ConfigId]       [int] IDENTITY(1,1) NOT NULL,
        [PostingType]    [nvarchar](50) NOT NULL,
        [Prefix]         [nvarchar](50) NOT NULL,
        [PrefixBN]       [nvarchar](100) NULL,
        [StartNumber]    [int] NOT NULL,
        [CurrentNumber]  [int] NOT NULL,
        [CurrentYear]    [int] NOT NULL,
        [CurrentMonth]   [int] NOT NULL,
        [Status]         [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]      [varchar](100) NOT NULL,
        [CreatedDate]    [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]  [varchar](100) NOT NULL,
        [Lastupdate]     [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_PostingOrderNumberConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC),
        CONSTRAINT [UQ_PostingOrderNumberConfig_Type] UNIQUE ([PostingType])
    );
END
GO
