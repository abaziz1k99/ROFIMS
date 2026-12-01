-- Add DistrictId column to MotherOrg (Organization Unit district from CommonCode District type).
-- District dropdown shows English (Bangla) e.g. Dhaka (ঢাকা).
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[MotherOrg]') AND name = N'DistrictId'
)
BEGIN
    ALTER TABLE [dbo].[MotherOrg]
    ADD [DistrictId] INT NULL;
END
GO
