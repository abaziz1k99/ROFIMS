-- Add columns for the BackFromArrested present-status type.
-- ArrestedPresentStatusID: which Arrested row this "back" relates to (no FK constraint).
-- BackFromArrestedReason: reason for release / return.
-- BackFromArrestedDate: actual release / return date.
-- CourtOrderReference: court order or case reference number.

IF COL_LENGTH('dbo.PresentStatusInfo', 'ArrestedPresentStatusID') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [ArrestedPresentStatusID] INT NULL;
GO

IF COL_LENGTH('dbo.PresentStatusInfo', 'BackFromArrestedReason') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [BackFromArrestedReason] NVARCHAR(450) NULL;
GO

IF COL_LENGTH('dbo.PresentStatusInfo', 'BackFromArrestedDate') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [BackFromArrestedDate] DATE NULL;
GO

IF COL_LENGTH('dbo.PresentStatusInfo', 'CourtOrderReference') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [CourtOrderReference] NVARCHAR(450) NULL;
GO

-- BackFromAbsent columns
IF COL_LENGTH('dbo.PresentStatusInfo', 'AbsentPresentStatusID') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [AbsentPresentStatusID] INT NULL;
GO

IF COL_LENGTH('dbo.PresentStatusInfo', 'BackFromAbsentReason') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [BackFromAbsentReason] NVARCHAR(450) NULL;
GO

IF COL_LENGTH('dbo.PresentStatusInfo', 'BackFromAbsentDate') IS NULL
    ALTER TABLE [dbo].[PresentStatusInfo] ADD [BackFromAbsentDate] DATE NULL;
GO
