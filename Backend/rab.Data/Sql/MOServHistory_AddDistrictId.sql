-- Add DistrictId column to MOServHistory (service-history district from CommonCode District type).
-- Replaces the free-text LocationName as the primary location field on the entry form.
-- District dropdown shows English (Bangla) e.g. Dhaka (ঢাকা). LocationName is retained for
-- legacy rows and the profile view (vw_MOServHistoryByEmployee).
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[MOServHistory]') AND name = N'DistrictId'
)
BEGIN
    ALTER TABLE [dbo].[MOServHistory]
    ADD [DistrictId] INT NULL;
END
GO
