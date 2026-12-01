-- Change Auth column from VARCHAR(50) to NVARCHAR(250) to support Bengali/Unicode text

ALTER TABLE [dbo].[ForeignVisitInfo]
ALTER COLUMN [Auth] NVARCHAR(250) NULL;
GO
