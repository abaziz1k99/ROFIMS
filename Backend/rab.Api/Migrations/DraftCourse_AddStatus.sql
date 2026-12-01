-- Adds the approval-stage Status column to DraftCourseList.
-- Stage flow: 'Draft' -> 'PendingFinalApproval' -> (completed = row deleted, RftsTraining created).
-- Execute against the same database used by ROFIMS. Safe to run more than once.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('DraftCourseList') AND name = 'Status'
)
BEGIN
    ALTER TABLE DraftCourseList ADD Status NVARCHAR(30) NOT NULL
        CONSTRAINT DF_DraftCourseList_Status DEFAULT 'Draft';
END
