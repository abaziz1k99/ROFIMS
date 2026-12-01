-- MovementLetterNumberConfig: mark one configuration per move-order type as the
-- default (fallback) used when the issuing unit has no configuration of its own.
--
--   IsDefault → BIT NOT NULL DEFAULT 0. Letter-number generation resolves a config
--               in this order: the issuing unit's own row → the row flagged
--               IsDefault for that move-order type → the legacy global row
--               (RABUnitId IS NULL). Existing rows default to 0, so current
--               numbering keeps working unchanged.
--
-- A filtered unique index enforces at most one default per MoveOrderType; the
-- Insert/Update handlers clear the previous default before saving a new one.
--
-- Idempotent — safe to re-run.

IF COL_LENGTH('dbo.MovementLetterNumberConfig', 'IsDefault') IS NULL
BEGIN
    ALTER TABLE [dbo].[MovementLetterNumberConfig]
        ADD [IsDefault] BIT NOT NULL
        CONSTRAINT [DF_MovementLetterNumberConfig_IsDefault] DEFAULT (0);
    PRINT 'Added MovementLetterNumberConfig.IsDefault';
END
GO

-- Safety net for databases that somehow already hold more than one default per
-- type (e.g. rows inserted before this index existed): keep the lowest ConfigId.
UPDATE c
SET    c.IsDefault = 0
FROM   [dbo].[MovementLetterNumberConfig] c
WHERE  c.IsDefault = 1
  AND  c.ConfigId > (
           SELECT MIN(k.ConfigId)
           FROM   [dbo].[MovementLetterNumberConfig] k
           WHERE  k.MoveOrderType = c.MoveOrderType
             AND  k.IsDefault = 1
       );
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.MovementLetterNumberConfig')
      AND name = 'UQ_MovementLetterNumberConfig_Default'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_MovementLetterNumberConfig_Default]
        ON [dbo].[MovementLetterNumberConfig] ([MoveOrderType])
        WHERE [IsDefault] = 1;
    PRINT 'Added UQ_MovementLetterNumberConfig_Default';
END
GO
