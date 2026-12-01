-- ============================================================================
-- Add MotherOrgTransferredUnitID to PresentStatusInfo:
--   MotherOrgTransferredUnitID INT NULL  -- MotherOrg.OrgId (a child unit row)
--                                           the employee is being transferred to,
--                                           used only for RegularPostingOut.
-- The existing TransferredUnitID column (CommonCode FK, RAB unit) is kept and
-- continues to be used for RTUOnDisciplineIssue.
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'MotherOrgTransferredUnitID' AND Object_ID = Object_ID(N'dbo.PresentStatusInfo')
)
BEGIN
    ALTER TABLE dbo.PresentStatusInfo
        ADD MotherOrgTransferredUnitID INT NULL;
END
GO

PRINT '✓ PresentStatusInfo.MotherOrgTransferredUnitID column ready';
GO
