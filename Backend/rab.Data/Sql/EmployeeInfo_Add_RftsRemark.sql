-- Add RftsRemark column to EmployeeInfo (nullable nvarchar)
--
-- Free-text reason captured when a member is marked "Not Applicable" for RAB
-- Orientation Training on /emp-rfts-course-ref. Paired with IsRFTSComplted = 2
-- (see RftsStatus); NULL for every other status.
--
-- Idempotent: safe to re-run.

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'EmployeeInfo' AND COLUMN_NAME = 'RftsRemark'
)
BEGIN
    ALTER TABLE dbo.EmployeeInfo ADD RftsRemark NVARCHAR(500) NULL;
    PRINT 'Added RftsRemark column as NVARCHAR(500) NULL';
END
