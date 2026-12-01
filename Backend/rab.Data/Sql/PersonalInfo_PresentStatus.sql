-- Add PresentStatus column to PersonalInfo (stores PresentStatusType value: OnDuty, RegularPostingOut, RTUOnDisciplineIssue, Deceased, Absent, Arrested)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PersonalInfo') AND name = 'PresentStatus')
BEGIN
    ALTER TABLE [dbo].[PersonalInfo]
    ADD [PresentStatus] NVARCHAR(100) NULL;
END
GO
