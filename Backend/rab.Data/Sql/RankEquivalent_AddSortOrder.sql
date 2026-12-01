-- Add SortOrder (Seniority) column to RankEquivalent, same as Mother Organization Rank Setup.
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[RankEquivalent]') AND name = N'SortOrder'
)
BEGIN
    ALTER TABLE [dbo].[RankEquivalent]
    ADD [SortOrder] INT NULL;
END
GO
