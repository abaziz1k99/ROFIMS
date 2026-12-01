-- Add nullable SortOrder column to MotherOrg (Organization Setup), bound to Seniority in UI.
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[MotherOrg]') AND name = N'SortOrder'
)
BEGIN
    ALTER TABLE [dbo].[MotherOrg]
    ADD [SortOrder] INT NULL;
END
GO
