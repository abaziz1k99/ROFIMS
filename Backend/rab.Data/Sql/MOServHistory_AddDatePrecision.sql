-- Add partial-date precision columns to MOServHistory.
-- Precision values:
--   'D' = full date (day + month + year)   — ServiceFrom / ServiceTo stored as YYYY-MM-DD
--   'M' = month + year only (day unknown)  — stored as YYYY-MM-01
--   'Y' = year only (day + month unknown)  — stored as YYYY-01-01
-- NULL precision on existing rows = unknown legacy; backfilled to 'D' below so reports
-- continue to render the same until a user edits the row.

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MOServHistory') AND name = 'ServiceFromPrecision')
BEGIN
    ALTER TABLE [dbo].[MOServHistory]
    ADD [ServiceFromPrecision] CHAR(1) NULL
        CONSTRAINT [CK_MOServHistory_ServiceFromPrecision] CHECK ([ServiceFromPrecision] IN ('D','M','Y'));
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MOServHistory') AND name = 'ServiceToPrecision')
BEGIN
    ALTER TABLE [dbo].[MOServHistory]
    ADD [ServiceToPrecision] CHAR(1) NULL
        CONSTRAINT [CK_MOServHistory_ServiceToPrecision] CHECK ([ServiceToPrecision] IN ('D','M','Y'));
END
GO

-- Backfill existing rows as full-date precision so reports keep rendering the same until edited.
UPDATE [dbo].[MOServHistory]
SET [ServiceFromPrecision] = 'D'
WHERE [ServiceFrom] IS NOT NULL AND [ServiceFromPrecision] IS NULL;

UPDATE [dbo].[MOServHistory]
SET [ServiceToPrecision] = 'D'
WHERE [ServiceTo] IS NOT NULL AND [ServiceToPrecision] IS NULL;
GO

-- Refresh the view so the precision columns are exposed to API consumers.
CREATE OR ALTER VIEW [dbo].[vw_MOServHistoryByEmployee] AS
SELECT
    m.[EmployeeID]                                 AS EmployeeID,
    m.[ServHisID]                                  AS Ser,
    m.[OrgId]                                      AS OrgId,
    mo.[OrgNameEN]                                 AS OrganizationName,
    m.[OrgUnitId]                                  AS OrgUnitId,
    m.[LocationName]                               AS LocationName,
    m.[ServiceFrom]                                AS ServiceFrom,
    m.[ServiceTo]                                  AS ServiceTo,
    m.[ServiceFromPrecision]                       AS ServiceFromPrecision,
    m.[ServiceToPrecision]                         AS ServiceToPrecision,
    m.[Auth]                                       AS Auth,
    m.[Appointment]                                AS AppointmentId,
    cc_app.[CodeValueEN]                           AS Appointment,
    cc_app.[CodeValueBN]                           AS AppointmentBN,
    m.[Remarks]                                    AS Remarks
FROM [dbo].[MOServHistory] m
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = m.[OrgId]
LEFT JOIN [dbo].[CommonCode] cc_app
    ON cc_app.[CodeId] = m.[Appointment]
   AND cc_app.[CodeType] = N'AppointmentCategory';
GO
