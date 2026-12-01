-- ============================================================================
-- DELETE ALL EMPLOYEE-RELATED DATA
--   Wipes EmployeeInfo and every table that hangs off it (personal, education,
--   training, postings, leave, notesheets, movement, permanent posting, etc.).
--   Deletes child -> parent so FK constraints are respected.
--   Each table is guarded by an existence check (skips if not present).
--   Runs in a single transaction: all-or-nothing.
--
-- ⚠ DESTRUCTIVE & IRREVERSIBLE. Take a backup first. Reference/CommonCode and
--   identity (AspNetUsers) tables are NOT touched — only the link from identity
--   to employee (IdentityUserMapping) is removed.
-- ============================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;   -- any error rolls the whole thing back

BEGIN TRY
BEGIN TRAN;

DECLARE @t TABLE (Ord int IDENTITY(1,1), Name sysname);

-- Listed in safe deletion order (children first, EmployeeInfo last).
INSERT INTO @t (Name) VALUES
    -- Leave application workflow
    (N'LeaveApplicationReturnHistory'),
    (N'LeaveApplicationAttachment'),
    (N'LeaveApplicationRecommender'),
    (N'LeaveApplicationDetail'),
    (N'LeaveApplication'),
    (N'ExBdLeaveClearance'),
    (N'ExBdLeaveApplication'),
    -- Posting / movement workflow
    (N'PostingMemberRemovalHistory'),
    (N'PostingReceive'),
    (N'DraftPostingNoteSheetMember'),
    (N'DraftPostingListMember'),
    (N'DraftPostingDetail'),
    (N'DraftPostingMaster'),
    (N'DraftInterPostingDetail'),
    (N'DraftInterPostingMaster'),
    (N'DraftCourseListMember'),
    (N'PostingOrderDetail'),
    (N'PostingOrderMaster'),
    (N'MovementEmployee'),
    (N'MovementInfo'),
    -- Notesheet / approval workflow
    (N'GeneralNotesheetOfficeOrder'),
    (N'NoteSheetReferenceEmployee'),
    (N'NoteSheetBackHistory'),
    (N'NoteSheetApproveInfo'),
    (N'NoteSheetInfo'),
    -- Permanent posting
    (N'PermanentPostingMORecordLog'),
    (N'PermanentPostingMORecord'),
    (N'PermanentPostingNewJoinee'),
    (N'PermanentPostingJoineeDetailLog'),
    (N'PermanentPostingJoineeDetail'),
    (N'PermPostingMotherOrg'),
    -- Identity link
    (N'IdentityUserMapping'),
    -- Employee detail / service history
    (N'AdditionalRemarksInfo'),
    (N'CalendarEventInfo'),
    (N'FaceSearchHistory'),
    (N'LeaveInfo'),
    (N'PresentStatusInfo'),
    (N'DisciplineInfo'),
    (N'PromotionInfo'),
    (N'RankConfirmationInfo'),
    (N'MOServHistory'),
    (N'PreviousRABServiceInfo'),
    (N'MedicalInfo'),
    (N'RftsTraining'),
    (N'CourseInfo'),
    (N'EducationInfo'),
    (N'NomineeInfo'),
    (N'ForeignVisitFamilyInfo'),
    (N'ForeignVisitInfo'),
    (N'FamilyInfo'),
    (N'BankAccInfo'),
    (N'AddressInfo'),
    -- Core
    (N'PersonalInfo'),
    (N'EmployeeInfo');

DECLARE @i int = 1, @max int = (SELECT MAX(Ord) FROM @t);
DECLARE @name sysname, @sql nvarchar(400), @rows int, @total int = 0;

WHILE @i <= @max
BEGIN
    SELECT @name = Name FROM @t WHERE Ord = @i;
    IF OBJECT_ID(N'dbo.' + @name, N'U') IS NOT NULL
    BEGIN
        SET @sql = N'DELETE FROM dbo.' + QUOTENAME(@name) + N';';
        EXEC sp_executesql @sql;
        SET @rows = @@ROWCOUNT;
        SET @total += @rows;
        PRINT RIGHT('  ' + CAST(@rows AS varchar(10)), 10) + '  rows  <- ' + @name;
    END
    ELSE
        PRINT '    (skipped, not found)  <- ' + @name;
    SET @i += 1;
END

COMMIT TRAN;
PRINT '------------------------------------------------------------';
PRINT 'All employee-related data deleted. Total rows removed: ' + CAST(@total AS varchar(20));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT 'ERROR - rolled back. Nothing was deleted.';
    THROW;
END CATCH;
