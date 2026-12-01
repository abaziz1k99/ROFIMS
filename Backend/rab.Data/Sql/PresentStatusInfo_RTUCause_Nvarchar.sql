-- Convert PresentStatusInfo.RTUCause to NVARCHAR(450).
-- The RTU cause now stores the movement-reason dropdown text, which may be Bangla
-- (Unicode). The column was created as VARCHAR, which corrupts non-Latin text.
-- varchar -> nvarchar is a safe widening conversion, so the data is preserved.
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'PresentStatusInfo'
      AND COLUMN_NAME = 'RTUCause'
      AND DATA_TYPE IN ('varchar', 'char', 'text')
)
BEGIN
    ALTER TABLE [dbo].[PresentStatusInfo]
    ALTER COLUMN [RTUCause] NVARCHAR(450) NULL;
    PRINT 'PresentStatusInfo.RTUCause converted to NVARCHAR(450)';
END
GO
