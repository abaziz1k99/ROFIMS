-- Fix Signature column: change from nvarchar(max) to varbinary(MAX)

-- Step 1: Drop the existing column (it has string data that can't convert)
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'EmployeeInfo' AND COLUMN_NAME = 'Signature'
    AND DATA_TYPE IN ('nvarchar', 'varchar', 'nchar', 'char', 'text', 'ntext')
)
BEGIN
    ALTER TABLE EmployeeInfo DROP COLUMN Signature;
    PRINT 'Dropped old Signature column (was nvarchar)';
END

-- Step 2: Add it back as varbinary(MAX)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'EmployeeInfo' AND COLUMN_NAME = 'Signature'
)
BEGIN
    ALTER TABLE EmployeeInfo ADD Signature VARBINARY(MAX) NULL;
    PRINT 'Added Signature column as VARBINARY(MAX)';
END
