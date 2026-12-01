-- Add partial-date precision columns to PreviousRABServiceInfo.
-- Precision values:
--   'D' = full date (day + month + year)   — ServiceFrom / ServiceTo stored as YYYY-MM-DD
--   'M' = month + year only (day unknown)  — stored as YYYY-MM-01
--   'Y' = year only (day + month unknown)  — stored as YYYY-01-01
-- NULL precision = unknown legacy row; reports should treat as 'D' for backward compatibility.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'ServiceFromPrecision')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [ServiceFromPrecision] CHAR(1) NULL
        CONSTRAINT [CK_PreviousRABServiceInfo_ServiceFromPrecision] CHECK ([ServiceFromPrecision] IN ('D','M','Y'));
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'ServiceToPrecision')
BEGIN
    ALTER TABLE [dbo].[PreviousRABServiceInfo]
    ADD [ServiceToPrecision] CHAR(1) NULL
        CONSTRAINT [CK_PreviousRABServiceInfo_ServiceToPrecision] CHECK ([ServiceToPrecision] IN ('D','M','Y'));
END
GO

-- Backfill existing rows as full-date precision so reports keep rendering the same until edited.
UPDATE [dbo].[PreviousRABServiceInfo]
SET [ServiceFromPrecision] = 'D'
WHERE [ServiceFrom] IS NOT NULL AND [ServiceFromPrecision] IS NULL;

UPDATE [dbo].[PreviousRABServiceInfo]
SET [ServiceToPrecision] = 'D'
WHERE [ServiceTo] IS NOT NULL AND [ServiceToPrecision] IS NULL;
GO
