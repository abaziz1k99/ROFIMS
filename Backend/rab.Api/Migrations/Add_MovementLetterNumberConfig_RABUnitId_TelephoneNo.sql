-- MovementLetterNumberConfig: make the letter-number configuration RAB-unit wise
-- and store the issuing unit's contact telephone number.
--
--   RABUnitId   → CommonCode.CodeId where CodeType = 'RabUnit' (the /basic-setup/rab-unit
--                 master). NULL = global fallback config, used when the issuing unit
--                 has no config of its own. Existing rows stay NULL, so current
--                 numbering keeps working unchanged.
--   TelephoneNo → free-text contact number printed on the movement letter
--                 (string, so "9012345, Ext-201" fits).
--   NumberPadding → width the sequence is zero-padded to, taken from how the user
--                 typed the Start Number ("001" → 3, "0001000" → 7). 0 = no
--                 padding, which is what existing rows keep.
--
-- The old one-row-per-MoveOrderType unique constraint is replaced by
-- one row per (RABUnitId, MoveOrderType). SQL Server treats NULLs as equal in a
-- unique index, so at most one global row can exist per move-order type.
--
-- Idempotent — safe to re-run.

IF COL_LENGTH('dbo.MovementLetterNumberConfig', 'RABUnitId') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ADD [RABUnitId] INT NULL;
    PRINT 'Added MovementLetterNumberConfig.RABUnitId';
END
GO

IF COL_LENGTH('dbo.MovementLetterNumberConfig', 'TelephoneNo') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ADD [TelephoneNo] NVARCHAR(50) NULL;
    PRINT 'Added MovementLetterNumberConfig.TelephoneNo';
END
GO

-- Prefix must be nullable (config rows may carry no prefix at all).
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'Prefix'
      AND is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig] ALTER COLUMN [Prefix] NVARCHAR(50) NULL;
END
GO

-- Swap the per-type unique constraint for the per-(unit, type) one.
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'UQ_MovementLetterNumberConfig_MoveOrderType'
)
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        DROP CONSTRAINT [UQ_MovementLetterNumberConfig_MoveOrderType];
    PRINT 'Dropped UQ_MovementLetterNumberConfig_MoveOrderType';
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
    PRINT 'Added UQ_MovementLetterNumberConfig_Unit_MoveOrderType';
END
GO

-- Zero-padding width for the sequence. Existing rows default to 0 (unpadded),
-- so their numbering is unchanged until someone re-saves the config.
IF COL_LENGTH('dbo.MovementLetterNumberConfig', 'NumberPadding') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        ADD [NumberPadding] INT NOT NULL
        CONSTRAINT [DF_MovementLetterNumberConfig_NumberPadding] DEFAULT (0);
    PRINT 'Added MovementLetterNumberConfig.NumberPadding';
END
GO
