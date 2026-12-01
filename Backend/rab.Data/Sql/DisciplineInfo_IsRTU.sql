-- Add IsRTU column to DisciplineInfo (Level will be RTU for Discipline issue)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DisciplineInfo') AND name = 'IsRTU')
BEGIN
    ALTER TABLE [dbo].[DisciplineInfo]
    ADD [IsRTU] BIT NOT NULL CONSTRAINT [DF_DisciplineInfo_IsRTU] DEFAULT ((0));
END
GO
