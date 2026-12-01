-- Add IsRFTSComplted column to EmployeeInfo (nullable bit)

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'EmployeeInfo' AND COLUMN_NAME = 'IsRFTSComplted'
)
BEGIN
    ALTER TABLE EmployeeInfo ADD IsRFTSComplted BIT NULL;
    PRINT 'Added IsRFTSComplted column as BIT NULL';
END
