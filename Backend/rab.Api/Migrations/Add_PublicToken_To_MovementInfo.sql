-- ============================================================================
-- Add PublicToken to MovementInfo:
--   PublicToken VARCHAR(64) NULL  -- opaque, URL-safe random token used by the QR
--                                    code so external scanners cannot enumerate
--                                    movements by sequential ID.
-- Backfills existing rows with a NEWID()-derived token.
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'PublicToken' AND Object_ID = Object_ID(N'dbo.MovementInfo')
)
BEGIN
    ALTER TABLE dbo.MovementInfo
        ADD PublicToken VARCHAR(64) NULL;
END
GO

-- Backfill any rows still missing a token (one-time).
UPDATE dbo.MovementInfo
   SET PublicToken = REPLACE(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), ' ', '')
                  +  REPLACE(REPLACE(CAST(NEWID() AS VARCHAR(36)), '-', ''), ' ', '')
 WHERE PublicToken IS NULL;
GO

-- Unique index for fast lookup; allows multiple NULLs only in case backfill
-- is interrupted, but the partial filter keeps duplicates impossible.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_MovementInfo_PublicToken' AND Object_ID = Object_ID(N'dbo.MovementInfo')
)
BEGIN
    CREATE UNIQUE INDEX UX_MovementInfo_PublicToken
        ON dbo.MovementInfo(PublicToken)
        WHERE PublicToken IS NOT NULL;
END
GO

PRINT '✓ MovementInfo.PublicToken column + unique index ready';
GO
