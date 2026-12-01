-- Add IncludeDateInNumber flag to NoteSheetNumberConfig
-- When 1, generated NoteSheetNo includes year-month (Prefix-YYYY-MM-Number)
-- When 0, generated NoteSheetNo is just Prefix-Number

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.NoteSheetNumberConfig')
      AND name = N'IncludeDateInNumber'
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetNumberConfig]
    ADD [IncludeDateInNumber] BIT NOT NULL CONSTRAINT DF_NoteSheetNumberConfig_IncludeDateInNumber DEFAULT 0;
END
GO
