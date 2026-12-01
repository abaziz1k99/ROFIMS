-- Add PostOutStatusType column to MovementInfo.
-- For Permanent movements to a Mother Unit only: stores which present-status the
-- posted-out members receive when the deferred status job fires
-- (RegularPostingOut or RTUOnDisciplineIssue). Null = legacy default RegularPostingOut.
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MovementInfo') AND name = 'PostOutStatusType')
BEGIN
    ALTER TABLE [dbo].[MovementInfo]
    ADD [PostOutStatusType] NVARCHAR(100) NULL;
END
GO
