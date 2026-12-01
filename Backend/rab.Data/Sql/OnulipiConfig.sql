-- ============================================================
-- OnulipiConfig
-- Stores the অনুলিপি (copy-to / distribution) list per Office Order Type.
-- One row per PostingType (NewPosting | InterPosting | General | ExBdLeave).
-- The serial-ordered lists are stored as JSON, Bangla and English in separate columns:
--   OnulipiJsonBN: [{ "serial": 1, "text": "সেনা সদর, এমএস শাখা" }, ...]
--   OnulipiJsonEN: [{ "serial": 1, "text": "Army HQ, MS Branch" }, ...]
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OnulipiConfig')
BEGIN
    CREATE TABLE [dbo].[OnulipiConfig](
        [ConfigId]       [int] IDENTITY(1,1) NOT NULL,
        [PostingType]    [nvarchar](50)  NOT NULL,   -- NewPosting | InterPosting | General | ExBdLeave
        [OnulipiJsonBN]  [nvarchar](max) NOT NULL,    -- serial-ordered Bangla array: { serial, text }
        [OnulipiJsonEN]  [nvarchar](max) NOT NULL,    -- serial-ordered English array: { serial, text }
        [Status]         [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]      [varchar](100) NOT NULL,
        [CreatedDate]    [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]  [varchar](100) NOT NULL,
        [Lastupdate]     [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_OnulipiConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC),
        CONSTRAINT [UQ_OnulipiConfig_Type] UNIQUE ([PostingType]),
        CONSTRAINT [CK_OnulipiConfig_JsonBN] CHECK (ISJSON([OnulipiJsonBN]) = 1),
        CONSTRAINT [CK_OnulipiConfig_JsonEN] CHECK (ISJSON([OnulipiJsonEN]) = 1)
    );
END
GO
