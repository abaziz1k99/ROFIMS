-- =============================================================================
-- Supporting indexes for usp_GetEmployeeNoteSheetProcessingList
-- -----------------------------------------------------------------------------
-- These cover the employee-filter and note-sheet-join columns that are NOT
-- indexed today (FKs do not create indexes in SQL Server). Without them the SP
-- scans the full NoteSheetInfo / NoteSheetReferenceEmployee / ExBdLeaveApplication
-- tables on every call. INCLUDE columns make each lookup a covering seek.
-- Safe / idempotent: each is guarded by an existence check.
-- =============================================================================

-- 1) NoteSheetInfo by DraftPostingMasterId (New + Inter posting branches)
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_NoteSheetInfo_DraftPostingMasterId'
                 AND object_id = OBJECT_ID('dbo.NoteSheetInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_NoteSheetInfo_DraftPostingMasterId]
        ON [dbo].[NoteSheetInfo] ([DraftPostingMasterId], [NoteSheetType], [IsDeleted])
        INCLUDE ([NoteSheetNo], [NoteSheetDate], [Subject], [CurrentStatus],
                 [FinalApprovalStatus], [FinalApprovalApprovedDate], [CreatedDate])
        WHERE [DraftPostingMasterId] IS NOT NULL;
    PRINT 'Created IX_NoteSheetInfo_DraftPostingMasterId';
END
GO

-- 2) NoteSheetInfo by ExBdLeaveApplicationId (Ex-BD Leave branch)
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_NoteSheetInfo_ExBdLeaveApplicationId'
                 AND object_id = OBJECT_ID('dbo.NoteSheetInfo'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_NoteSheetInfo_ExBdLeaveApplicationId]
        ON [dbo].[NoteSheetInfo] ([ExBdLeaveApplicationId], [IsDeleted])
        INCLUDE ([NoteSheetNo], [NoteSheetDate], [Subject], [CurrentStatus],
                 [FinalApprovalStatus], [FinalApprovalApprovedDate], [CreatedDate])
        WHERE [ExBdLeaveApplicationId] IS NOT NULL;
    PRINT 'Created IX_NoteSheetInfo_ExBdLeaveApplicationId';
END
GO

-- 3) NoteSheetReferenceEmployee by EmployeeId (General branch)
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_NoteSheetRefEmp_Employee'
                 AND object_id = OBJECT_ID('dbo.NoteSheetReferenceEmployee'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_NoteSheetRefEmp_Employee]
        ON [dbo].[NoteSheetReferenceEmployee] ([EmployeeId])
        INCLUDE ([NoteSheetId]);
    PRINT 'Created IX_NoteSheetRefEmp_Employee';
END
GO

-- 4) ExBdLeaveApplication by ApplicantEmployeeId (Ex-BD Leave branch)
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_ExBdLeaveApplication_Applicant'
                 AND object_id = OBJECT_ID('dbo.ExBdLeaveApplication'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ExBdLeaveApplication_Applicant]
        ON [dbo].[ExBdLeaveApplication] ([ApplicantEmployeeId], [IsDeleted])
        INCLUDE ([ExBdLeaveApplicationId]);
    PRINT 'Created IX_ExBdLeaveApplication_Applicant';
END
GO
