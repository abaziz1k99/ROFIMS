-- Add InterPostingRemark column to EmployeeInfo
-- Stores the remark entered when sending an employee from Presently Serving Members to inter posting.
-- Separate from SendingRemark which is used for the new-posting flow.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[EmployeeInfo]') AND name = 'InterPostingRemark'
)
BEGIN
    ALTER TABLE [dbo].[EmployeeInfo]
    ADD [InterPostingRemark] NVARCHAR(500) NULL;
    PRINT 'EmployeeInfo.InterPostingRemark column added.';
END
ELSE
BEGIN
    PRINT 'EmployeeInfo.InterPostingRemark already exists — no change needed.';
END
GO
