-- Add DestinationCountries column to ForeignVisitInfo
-- Stores multiple destination country IDs as JSON array, e.g. [10, 20]

IF COL_LENGTH('dbo.ForeignVisitInfo', 'DestinationCountries') IS NULL
BEGIN
    ALTER TABLE [dbo].[ForeignVisitInfo]
    ADD [DestinationCountries] NVARCHAR(MAX) NULL;
END
GO
