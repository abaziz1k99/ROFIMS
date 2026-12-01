IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MovementLetterNumberConfig')
BEGIN
    CREATE TABLE [dbo].[MovementLetterNumberConfig](
        [ConfigId]        [int] IDENTITY(1,1) NOT NULL,
        [RABUnitId]       [int] NULL,                                           -- CommonCode.CodeId where CodeType = 'RabUnit'; NULL = global fallback
        [MoveOrderType]   [int] NOT NULL,                                       -- enum: CC=1, MO=2, Article47Handover=3, Article47Takeover=4
        [Prefix]          [nvarchar](50) NULL,
        [PrefixBN]        [nvarchar](100) NULL,
        [StartNumber]     [int] NOT NULL,
        [NumberPadding]   [int] NOT NULL DEFAULT ((0)),                         -- zero-pad width taken from how StartNumber was typed ("001" → 3)
        [CurrentNumber]   [int] NOT NULL,
        [CurrentYear]     [int] NOT NULL,
        [CurrentMonth]    [int] NOT NULL,
        [IncludeDateInNumber] [bit] NOT NULL DEFAULT ((0)),
        [TelephoneNo]     [nvarchar](50) NULL,                                  -- unit contact number printed on the movement letter
        [IsDefault]       [bit] NOT NULL DEFAULT ((0)),                         -- fallback config for the move-order type when the issuing unit has none
        [Status]          [bit] NOT NULL DEFAULT ((1)),
        [CreatedBy]       [varchar](100) NOT NULL,
        [CreatedDate]     [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        [LastUpdatedBy]   [varchar](100) NOT NULL,
        [Lastupdate]      [datetimeoffset](7) NOT NULL DEFAULT (sysdatetimeoffset()),
        CONSTRAINT [PK_MovementLetterNumberConfig] PRIMARY KEY CLUSTERED ([ConfigId] ASC),
        -- One config per (RAB unit, move-order type). SQL Server treats NULLs as
        -- equal here, so at most one global (RABUnitId IS NULL) row per type.
        CONSTRAINT [UQ_MovementLetterNumberConfig_Unit_MoveOrderType] UNIQUE ([RABUnitId], [MoveOrderType])
    );
END
GO

-- Prefix is now optional: make the column nullable on existing databases.
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'Prefix'
      AND is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ALTER COLUMN [Prefix] [nvarchar](50) NULL;
END
GO

-- ─────────────────────────────────────────────────────────────────────────────
-- RAB-unit-wise configuration + unit telephone number.
-- ─────────────────────────────────────────────────────────────────────────────

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig') AND name = 'RABUnitId'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ADD [RABUnitId] [int] NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig') AND name = 'TelephoneNo'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ADD [TelephoneNo] [nvarchar](50) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig') AND name = 'NumberPadding'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        ADD [NumberPadding] [int] NOT NULL
        CONSTRAINT [DF_MovementLetterNumberConfig_NumberPadding] DEFAULT ((0));
END
GO

-- Existing rows were global (no unit). They stay RABUnitId = NULL and keep acting
-- as the fallback for units that have not configured their own numbering yet.

-- Swap the old per-type unique constraint for the per-(unit, type) one.
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'UQ_MovementLetterNumberConfig_MoveOrderType'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        DROP CONSTRAINT [UQ_MovementLetterNumberConfig_MoveOrderType];
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'UQ_MovementLetterNumberConfig_Unit_MoveOrderType'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        ADD CONSTRAINT [UQ_MovementLetterNumberConfig_Unit_MoveOrderType]
        UNIQUE ([RABUnitId], [MoveOrderType]);
END
GO

-- ─────────────────────────────────────────────────────────────────────────────
-- Default (fallback) config per move-order type.
-- ─────────────────────────────────────────────────────────────────────────────

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig') AND name = 'IsDefault'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        ADD [IsDefault] [bit] NOT NULL
        CONSTRAINT [DF_MovementLetterNumberConfig_IsDefault] DEFAULT ((0));
END
GO

-- Filtered unique index: only one row per move-order type may be the default;
-- non-default rows are unconstrained.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'UQ_MovementLetterNumberConfig_Default'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_MovementLetterNumberConfig_Default]
        ON [dbo].[MovementLetterNumberConfig] ([MoveOrderType])
        WHERE [IsDefault] = 1;
END
GO
