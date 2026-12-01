-- RAB Unit AOR: Add IdentificationColor column.
-- Run once. Stores the unit's identification color (CSS hex, e.g. "#8c3a1f") used to tint
-- the upazila map. NULL = no color assigned (renderer falls back to a default tint).

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[RABUnitAOR]')
      AND name = N'IdentificationColor'
)
    ALTER TABLE [dbo].[RABUnitAOR]
        ADD [IdentificationColor] NVARCHAR(20) NULL;
GO
