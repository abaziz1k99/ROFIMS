/* =============================================================================
   ROFIMS — RTU office order approval marks members as RTU
   -----------------------------------------------------------------------------
   EmployeeInfo gets:
     IsRTU            BIT NOT NULL DEFAULT 0 — set to 1 when an office order whose
                      subject category is 'RTU' is approved. Never cleared.
     RTUDate          DATE NULL — approval date of that office order.
     RTUOfficeOrderId INT NULL  — GeneralNotesheetOfficeOrder.Id that marked it.

   Existing members get IsRTU = 0 through the default constraint.

   HOW TO RUN (local and client server alike)
     SSMS : open this file, select the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -f 65001 -i Deploy_Employee_IsRTU.sql
            (-U <user> -P <password> instead of -E for SQL authentication)

   Safe to re-run: every column / constraint / index is added only when missing.
   No existing data is modified.

   AFTER RUNNING: also run rab.Data/Sql/vw_MemberAllRemarks.sql (it reads the new
   columns for the "RTU (subject, date)" report remark), then deploy the new API build
   and restart the API.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/2: EmployeeInfo RTU columns ---';
GO

IF COL_LENGTH('dbo.EmployeeInfo', 'IsRTU') IS NULL
BEGIN
    ALTER TABLE dbo.EmployeeInfo ADD IsRTU BIT NOT NULL
        CONSTRAINT DF_EmployeeInfo_IsRTU DEFAULT (0);
    PRINT 'IsRTU added';
END
ELSE
    PRINT 'IsRTU already exists — skipped';

IF COL_LENGTH('dbo.EmployeeInfo', 'RTUDate') IS NULL
BEGIN
    ALTER TABLE dbo.EmployeeInfo ADD RTUDate DATE NULL;
    PRINT 'RTUDate added';
END
ELSE
    PRINT 'RTUDate already exists — skipped';

IF COL_LENGTH('dbo.EmployeeInfo', 'RTUOfficeOrderId') IS NULL
BEGIN
    ALTER TABLE dbo.EmployeeInfo ADD RTUOfficeOrderId INT NULL;
    PRINT 'RTUOfficeOrderId added';
END
ELSE
    PRINT 'RTUOfficeOrderId already exists — skipped';
GO

PRINT '--- Step 2/2: FK to GeneralNotesheetOfficeOrder ---';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_EmployeeInfo_RTUOfficeOrder')
BEGIN
    ALTER TABLE dbo.EmployeeInfo
        ADD CONSTRAINT FK_EmployeeInfo_RTUOfficeOrder
        FOREIGN KEY (RTUOfficeOrderId) REFERENCES dbo.GeneralNotesheetOfficeOrder (Id);
    PRINT 'FK_EmployeeInfo_RTUOfficeOrder added';
END
ELSE
    PRINT 'FK_EmployeeInfo_RTUOfficeOrder already exists — skipped';
GO

PRINT '--- Done ---';
GO
