-- ============================================================================
-- ROFIMS — Complete Menu PermissionKey Setup
-- Populates Menu.PermissionKey + inserts missing menu entries
-- PermissionKey must match [RequirePermission("key")] on each controller
-- Run this ONCE. After running, users must log out and log back in.
-- ============================================================================

BEGIN TRANSACTION;

-- ============================================================================
-- 1. UPDATE PermissionKey for all existing menus
-- ============================================================================

-- EMPLOYEE FEATURE pages
UPDATE Menu SET PermissionKey = 'EmployeeInfo' WHERE Id IN (16, 17, 18, 19, 38, 39, 107, 123, 124, 2138, 2148, 2157, 2158);
-- 16=/emp-basic-info, 17=/rab-id-allocation, 18=/supernumerary-list,
-- 19=/emp-personal-service-info (compound page, tab 0=BasicInfo),
-- 38=/presently-serving-members, 39=/ex-members, 107=/supernumerary-list(dup),
-- 123=/employee-reports, 124=/employee-signature-upload,
-- 2138=/presently-serving-members/organogram, 2148=/organogram,
-- 2157=/report-family-occupation, 2158=/report-address-location

UPDATE Menu SET PermissionKey = 'PersonalInfo'          WHERE Id = 20;   -- /emp-personal-info
UPDATE Menu SET PermissionKey = 'AddressInfo'           WHERE Id = 21;   -- /emp-address-info
UPDATE Menu SET PermissionKey = 'FamilyInfo'            WHERE Id = 22;   -- /emp-family-info
UPDATE Menu SET PermissionKey = 'NomineeInfo'           WHERE Id = 23;   -- /emp-nominee-info
UPDATE Menu SET PermissionKey = 'PreviousRABServiceInfo' WHERE Id = 24;  -- /emp-previous-rab-service
UPDATE Menu SET PermissionKey = 'MOServHistory'         WHERE Id = 25;   -- /emp-service-history
UPDATE Menu SET PermissionKey = 'PromotionInfo'         WHERE Id = 26;   -- /emp-promotion-info
UPDATE Menu SET PermissionKey = 'RankConfirmationInfo'  WHERE Id = 27;   -- /emp-rank-confirmation
UPDATE Menu SET PermissionKey = 'EducationInfo'         WHERE Id = 28;   -- /emp-education-info
UPDATE Menu SET PermissionKey = 'CourseInfo'            WHERE Id = 29;   -- /emp-course-info
UPDATE Menu SET PermissionKey = 'DisciplineInfo'        WHERE Id = 30;   -- /emp-discipline-info
UPDATE Menu SET PermissionKey = 'BankAccInfo'           WHERE Id = 31;   -- /emp-bank-account
UPDATE Menu SET PermissionKey = 'ForeignVisitInfo'      WHERE Id = 32;   -- /emp-foreign-visit
UPDATE Menu SET PermissionKey = 'LeaveInfo'             WHERE Id = 33;   -- /emp-leave-info
UPDATE Menu SET PermissionKey = 'MedicalInfo'           WHERE Id = 34;   -- /emp-medical-category
UPDATE Menu SET PermissionKey = 'AdditionalRemarksInfo' WHERE Id = 35;   -- /emp-additional-remarks
UPDATE Menu SET PermissionKey = 'PresentStatusInfo'     WHERE Id = 37;   -- /emp-present-status
UPDATE Menu SET PermissionKey = 'DraftCourse'           WHERE Id = 2139; -- /emp-send-to-course

-- POSTING pages
UPDATE Menu SET PermissionKey = 'PermanentPostingMORecord' WHERE Id = 36; -- /posting/permanent-posting-mo-record
UPDATE Menu SET PermissionKey = 'Posting' WHERE Id IN (109, 110, 111, 1126, 2126, 2142, 2143, 2153, 2154);
-- 109=/posting/add-draft-new-posting, 110=/posting/notesheet-generate,
-- 111=/posting/inter-posting-notesheet-generate, 1126=/posting/posting-order-receive,
-- 2126=/posting/add-draft-inter-posting, 2142=/posting/posting-order-generate,
-- 2143=/posting/posting-order-list, 2153=/posting/pending-posting-joining,
-- 2154=/posting/pending-inter-posting-joining

-- NOTESHEET pages
UPDATE Menu SET PermissionKey = 'NoteSheetInfo' WHERE Id IN (98, 99, 100, 101, 102, 103, 104, 2128, 2129, 2130, 2131, 2132, 2133, 2134, 2135, 2136, 2137);

-- LEAVE APPLICATION pages
UPDATE Menu SET PermissionKey = 'LeaveApplication' WHERE Id IN (105, 106);

-- BASIC SETUP — own controllers
UPDATE Menu SET PermissionKey = 'MotherOrg'                         WHERE Id = 43;   -- /basic-setup/mother-org
UPDATE Menu SET PermissionKey = 'Bank'                              WHERE Id = 93;   -- /basic-setup/bank
UPDATE Menu SET PermissionKey = 'BankBranch'                        WHERE Id = 94;   -- /basic-setup/bank-branch
UPDATE Menu SET PermissionKey = 'RabIdSerial'                       WHERE Id = 57;   -- /basic-setup/rab-id-serial
UPDATE Menu SET PermissionKey = 'RankEquivalent'                    WHERE Id = 125;  -- /basic-setup/rank-equivalent
UPDATE Menu SET PermissionKey = 'TrainingInstitute'                 WHERE Id = 96;   -- /basic-setup/training-institution
UPDATE Menu SET PermissionKey = 'NoteSheetTemplate'                 WHERE Id = 97;   -- /basic-setup/notesheet-template
UPDATE Menu SET PermissionKey = 'NoteSheetNumberConfig'             WHERE Id = 1124; -- /basic-setup/notesheet-number-config
UPDATE Menu SET PermissionKey = 'NoteSheetApproverConfig'           WHERE Id = 2140; -- /basic-setup/notesheet-approver-config
UPDATE Menu SET PermissionKey = 'PostingOrderNumberConfig'          WHERE Id = 2141; -- /basic-setup/posting-order-number-config
UPDATE Menu SET PermissionKey = 'MotherOrgRankVacancyDistribution'  WHERE Id IN (47, 48); -- vacancy-distribution + summary
UPDATE Menu SET PermissionKey = 'RABUnitAOR'                        WHERE Id = 1125; -- /basic-setup/rab-unit-aor

-- BASIC SETUP — CommonCodeController (all remaining basic-setup pages)
UPDATE Menu SET PermissionKey = 'CommonCode' WHERE Id IN (
    44, 45, 46, 49, 50, 51, 52, 53, 54, 55, 56, 58, 59, 60, 61, 62,
    63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78,
    79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 95, 800, 2159
);

-- CALENDAR & CHAT
UPDATE Menu SET PermissionKey = 'CalendarEventInfo' WHERE Id IN (40, 41); -- task-event-list, calendar
UPDATE Menu SET PermissionKey = 'Chat'              WHERE Id = 42;        -- /chat

-- STATISTICS
UPDATE Menu SET PermissionKey = 'Statistics' WHERE Id IN (2145, 2146, 2147, 2149, 2150, 2151, 2152);

-- IDENTITY / ADMIN
UPDATE Menu SET PermissionKey = 'IdentityUserMapping'  WHERE Id IN (117, 118, 119); -- user-create, roles, user-employee-mapping
UPDATE Menu SET PermissionKey = 'Menu'                 WHERE Id = 120;              -- /menu-management
UPDATE Menu SET PermissionKey = 'RoleMenuPermission'   WHERE Id = 121;              -- /identity/role-menu-permission
UPDATE Menu SET PermissionKey = 'DynamicSearch'        WHERE Id = 2156;             -- /dynamic-search

-- LOGIN AUDIT
UPDATE Menu SET PermissionKey = 'LoginAudit' WHERE Id IN (2160, 2161);

-- ============================================================================
-- 2. INSERT missing menu entries
-- ============================================================================

SET IDENTITY_INSERT Menu ON;

-- Change Password (under User Manage, ParentMenuId = 13)
INSERT INTO Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
VALUES (2162, 'Change Password', N'পাসওয়ার্ড পরিবর্তন', 13, 'pi-key', 'pi', NULL, 1, '/change-password', 0, NULL, 0, NULL, '_self', NULL, 5, 1, 1, 'IdentityUserMapping', 'Admin', SYSDATETIMEOFFSET(), 'Admin', SYSDATETIMEOFFSET());

-- My Login Audit (under System Administration, ParentMenuId = 14)
INSERT INTO Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
VALUES (2163, 'My Login Audit', N'আমার লগইন অডিট', 14, 'pi-history', 'pi', NULL, 1, '/identity/my-login-audit', 0, NULL, 0, NULL, '_self', NULL, 4, 1, 1, 'LoginAudit', 'Admin', SYSDATETIMEOFFSET(), 'Admin', SYSDATETIMEOFFSET());

-- Confidential Remarks (under Data Entry Personal & Service, ParentMenuId = 3)
INSERT INTO Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
VALUES (2164, 'Confidential Remarks', N'গোপনীয় মন্তব্য', 3, 'pi-lock', 'pi', NULL, 1, '/emp-confidential-remarks', 0, NULL, 0, NULL, '_self', NULL, 18, 1, 1, 'AdditionalRemarksInfo', 'Admin', SYSDATETIMEOFFSET(), 'Admin', SYSDATETIMEOFFSET());

SET IDENTITY_INSERT Menu OFF;

-- ============================================================================
-- 3. VERIFY: show all leaf menus and their PermissionKey
-- ============================================================================
SELECT Id, MenuNameEn, RouterName, PermissionKey
FROM Menu
WHERE RouterName IS NOT NULL
ORDER BY PermissionKey, Id;

COMMIT TRANSACTION;
