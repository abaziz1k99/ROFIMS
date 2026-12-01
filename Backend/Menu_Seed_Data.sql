-- ============================================================
-- Menu Seed Data - Generated from app.menu.ts
-- ============================================================
-- MenuType: 0=Header/Group, 1=AngularRoute, 2=ExternalLink, 3=Action
-- IconType: 'pi' (PrimeNG icons)
-- Parent menus: Id 1-14, Child menus: Id 15+
-- ============================================================

SET IDENTITY_INSERT dbo.Menu ON;

-- ============================================================
-- PARENT MENUS (MenuType = 0, Header/Group)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (1,  N'Home',                              N'হোম',                    NULL, N'pi-fw pi-th-large',          'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  1, 1, 1, NULL, 'system', 'system')
,(2,  N'Data Entry (New & Re-Joining)',      N'ডাটা এন্ট্রি (নতুন ও পুনঃযোগদান)', NULL, N'pi-fw pi-user-plus',  'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  2, 1, 1, NULL, 'system', 'system')
,(3,  N'Data Entry (Personal & Service)',    N'ডাটা এন্ট্রি (ব্যক্তিগত ও সার্ভিস)', NULL, N'pi-fw pi-users', 'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  3, 1, 1, NULL, 'system', 'system')
,(4,  N'Permanent Posting',                 N'স্থায়ী পোস্টিং',         NULL, N'pi-fw pi-send',              'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  4, 1, 1, NULL, 'system', 'system')
,(5,  N'Organization Setup',                N'সংগঠন সেটআপ',            NULL, N'pi-fw pi-user-plus',         'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  5, 1, 1, NULL, 'system', 'system')
,(6,  N'Pending Task & Upcoming Event',     N'মুলতুবি কাজ ও আসন্ন ইভেন্ট', NULL, N'pi-fw pi-users',        'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  6, 1, 1, NULL, 'system', 'system')
,(7,  N'Message/Chat',                      N'মেসেজ/চ্যাট',             NULL, N'pi-fw pi-users',             'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  7, 1, 1, NULL, 'system', 'system')
,(8,  N'Basic Setup',                       N'বেসিক সেটআপ',             NULL, N'pi-fw pi-cog',               'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  8, 1, 1, NULL, 'system', 'system')
,(9,  N'NoteSheet',                         N'নোটশীট',                  NULL, N'pi-fw pi-file-edit',         'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL,  9, 1, 1, NULL, 'system', 'system')
,(10, N'Leave Application',                 N'ছুটির আবেদন',             NULL, N'pi-fw pi-calendar-minus',    'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL, 10, 1, 1, NULL, 'system', 'system')
,(11, N'New Posting Order',                  N'নতুন পোস্টিং আদেশ',             NULL, N'pi-fw pi-send',        'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL, 11, 1, 1, NULL, 'system', 'system')
,(12, N'Files Management',                  N'ফাইল ব্যবস্থাপনা',        NULL, N'pi-fw pi-folder',            'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL, 12, 1, 1, NULL, 'system', 'system')
,(13, N'User Manage',                       N'ব্যবহারকারী ব্যবস্থাপনা', NULL, N'pi-fw pi-users',             'pi', NULL, 0, NULL, 0, NULL, 0, NULL, NULL, NULL, 13, 1, 1, NULL, 'system', 'system')
,(14, N'System Administration',             N'সিস্টেম প্রশাসন',         NULL, N'pi-fw pi-sliders-h',         'pi', NULL, 0, NULL, 0, NULL, NULL, NULL, 14, 1, 1, NULL, 'system', 'system')
-- NOTE: "Inter-Posting Order" parent menu is created by Menu_Restructure_PostingMenus.sql (auto-generated Id)
;

-- ============================================================
-- CHILD MENUS under "Home" (ParentMenuId = 1)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (15, N'Dashboard', N'ড্যাশবোর্ড', 1, N'pi-fw pi-home', 'pi', NULL, 1, N'/dashboard', 1, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Data Entry (New & Re-Joining)" (ParentMenuId = 2)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (16, N'New Joining & Re-Joining',   N'নতুন যোগদান ও পুনঃযোগদান', 2, N'pi-fw pi-user-plus', 'pi', NULL, 1, N'/emp-basic-info',     0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(17, N'Allocation of RAB ID',       N'র‍্যাব আইডি বরাদ্দ',         2, N'pi-fw pi-id-card',   'pi', NULL, 1, N'/rab-id-allocation',  0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system')
,(18, N'Supernumerary List',         N'অতিরিক্ত তালিকা',           2, N'pi-fw pi-list',      'pi', NULL, 1, N'/supernumerary-list', 0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Data Entry (Personal & Service)" (ParentMenuId = 3)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (19, N'Personal & Service (All Tabs)', N'ব্যক্তিগত ও সার্ভিস (সকল ট্যাব)', 3, N'pi-fw pi-th-large',            'pi', NULL, 1, N'/emp-personal-service-info', 0, NULL, 0, NULL, NULL, NULL,  1, 1, 1, NULL, 'system', 'system')
,(20, N'Personal Info',                 N'ব্যক্তিগত তথ্য',                    3, N'pi-fw pi-user',                'pi', NULL, 1, N'/emp-personal-info',         0, NULL, 0, NULL, NULL, NULL,  2, 1, 1, NULL, 'system', 'system')
,(21, N'Address Info',                  N'ঠিকানা তথ্য',                        3, N'pi-fw pi-map-marker',          'pi', NULL, 1, N'/emp-address-info',          0, NULL, 0, NULL, NULL, NULL,  3, 1, 1, NULL, 'system', 'system')
,(22, N'Family Info',                   N'পরিবার তথ্য',                        3, N'pi-fw pi-users',               'pi', NULL, 1, N'/emp-family-info',           0, NULL, 0, NULL, NULL, NULL,  4, 1, 1, NULL, 'system', 'system')
,(23, N'Nominee Info',                  N'মনোনীত তথ্য',                        3, N'pi-fw pi-user-plus',           'pi', NULL, 1, N'/emp-nominee-info',          0, NULL, 0, NULL, NULL, NULL,  5, 1, 1, NULL, 'system', 'system')
,(24, N'Previous RAB Service',          N'পূর্ববর্তী র‍্যাব সার্ভিস',          3, N'pi-fw pi-history',             'pi', NULL, 1, N'/emp-previous-rab-service',  0, NULL, 0, NULL, NULL, NULL,  6, 1, 1, NULL, 'system', 'system')
,(25, N'Service History (Mother Org)',   N'সার্ভিস ইতিহাস (মাতৃ সংস্থা)',      3, N'pi-fw pi-clock',               'pi', NULL, 1, N'/emp-service-history',       0, NULL, 0, NULL, NULL, NULL,  7, 1, 1, NULL, 'system', 'system')
,(26, N'Promotion Info',                N'পদোন্নতি তথ্য',                      3, N'pi-fw pi-arrow-up',            'pi', NULL, 1, N'/emp-promotion-info',        0, NULL, 0, NULL, NULL, NULL,  8, 1, 1, NULL, 'system', 'system')
,(27, N'Rank Confirmation',             N'পদমর্যাদা নিশ্চিতকরণ',               3, N'pi-fw pi-check-circle',        'pi', NULL, 1, N'/emp-rank-confirmation',     0, NULL, 0, NULL, NULL, NULL,  9, 1, 1, NULL, 'system', 'system')
,(28, N'Education Info',                N'শিক্ষা তথ্য',                        3, N'pi-fw pi-book',                'pi', NULL, 1, N'/emp-education-info',        0, NULL, 0, NULL, NULL, NULL, 10, 1, 1, NULL, 'system', 'system')
,(29, N'Course Info',                   N'কোর্স তথ্য',                         3, N'pi-fw pi-graduation-cap',      'pi', NULL, 1, N'/emp-course-info',           0, NULL, 0, NULL, NULL, NULL, 11, 1, 1, NULL, 'system', 'system')
,(30, N'Discipline Info',               N'শৃঙ্খলা তথ্য',                       3, N'pi-fw pi-exclamation-triangle', 'pi', NULL, 1, N'/emp-discipline-info',       0, NULL, 0, NULL, NULL, NULL, 12, 1, 1, NULL, 'system', 'system')
,(31, N'Bank Account',                  N'ব্যাংক হিসাব',                       3, N'pi-fw pi-wallet',              'pi', NULL, 1, N'/emp-bank-account',          0, NULL, 0, NULL, NULL, NULL, 13, 1, 1, NULL, 'system', 'system')
,(32, N'Foreign Visit',                 N'বিদেশ সফর',                          3, N'pi-fw pi-globe',               'pi', NULL, 1, N'/emp-foreign-visit',         0, NULL, 0, NULL, NULL, NULL, 14, 1, 1, NULL, 'system', 'system')
,(33, N'Leave Info',                    N'ছুটি তথ্য',                          3, N'pi-fw pi-calendar-minus',      'pi', NULL, 1, N'/emp-leave-info',            0, NULL, 0, NULL, NULL, NULL, 15, 1, 1, NULL, 'system', 'system')
,(34, N'Medical Category',              N'মেডিকেল ক্যাটাগরি',                  3, N'pi-fw pi-heart',               'pi', NULL, 1, N'/emp-medical-category',      0, NULL, 0, NULL, NULL, NULL, 16, 1, 1, NULL, 'system', 'system')
,(35, N'Additional Remarks',            N'অতিরিক্ত মন্তব্য',                   3, N'pi-fw pi-comment',             'pi', NULL, 1, N'/emp-additional-remarks',    0, NULL, 0, NULL, NULL, NULL, 17, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Permanent Posting" (ParentMenuId = 4)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (36, N'Perm Posting (Mother Org)', N'স্থায়ী পোস্টিং (মাতৃ সংস্থা)', 4, N'pi-fw pi-building',    'pi', NULL, 1, N'/emp-perm-posting-mother-org', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(37, N'Present Status',            N'বর্তমান অবস্থা',                 4, N'pi-fw pi-info-circle', 'pi', NULL, 1, N'/emp-present-status',          0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Organization Setup" (ParentMenuId = 5)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (38, N'Presently Serving Members', N'বর্তমানে কর্মরত সদস্য', 5, N'pi-fw pi-users',      'pi', NULL, 1, N'/presently-serving-members', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(39, N'Ex-Members',                N'প্রাক্তন সদস্য',         5, N'pi-fw pi-user-minus', 'pi', NULL, 1, N'/ex-members',                0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Pending Task & Upcoming Event" (ParentMenuId = 6)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (40, N'Task & Event List',               N'কাজ ও ইভেন্ট তালিকা',          6, N'pi-fw pi-list',     'pi', NULL, 1, N'/task-event-list', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(41, N'Pending Task & Upcoming Event',   N'মুলতুবি কাজ ও আসন্ন ইভেন্ট',   6, N'pi-fw pi-calendar', 'pi', NULL, 1, N'/calendar',        0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Message/Chat" (ParentMenuId = 7)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (42, N'Chat', N'চ্যাট', 7, N'pi-fw pi-comments', 'pi', NULL, 1, N'/chat', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Basic Setup" (ParentMenuId = 8)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (43, N'Mother Organization',           N'মাতৃ সংস্থা',                8, N'pi-fw pi-map',                  'pi', NULL, 1, N'/basic-setup/mother-org',                            0, NULL, 0, NULL, NULL, NULL,  1, 1, 1, NULL, 'system', 'system')
,(44, N'Organization Unit',             N'সংস্থা ইউনিট',               8, N'pi-fw pi-map',                  'pi', NULL, 1, N'/basic-setup/organization-unit',                      0, NULL, 0, NULL, NULL, NULL,  2, 1, 1, NULL, 'system', 'system')
,(45, N'Mother Org Rank',               N'মাতৃ সংস্থা পদমর্যাদা',      8, N'pi-fw pi-map',                  'pi', NULL, 1, N'/basic-setup/mother-org-rank',                        0, NULL, 0, NULL, NULL, NULL,  3, 1, 1, NULL, 'system', 'system')
,(47, N'Vacancy Distribution (RAB)',    N'শূন্যতা বিতরণ (র‍্যাব)',      8, N'pi-fw pi-share-alt',            'pi', NULL, 1, N'/basic-setup/mother-org-rank-vacancy-distribution',   0, NULL, 0, NULL, NULL, NULL,  5, 1, 1, NULL, 'system', 'system')
,(48, N'Distribution Summary (by Org)', N'বিতরণ সারসংক্ষেপ (সংস্থা)',  8, N'pi-fw pi-table',                'pi', NULL, 1, N'/basic-setup/vacancy-distribution-summary',           0, NULL, 0, NULL, NULL, NULL,  6, 1, 1, NULL, 'system', 'system')
,(49, N'Equivalent Name',               N'সমতুল্য নাম',                8, N'pi-fw pi-clone',                'pi', NULL, 1, N'/basic-setup/equivalent-name',                        0, NULL, 0, NULL, NULL, NULL,  7, 1, 1, NULL, 'system', 'system')
,(50, N'Corps',                          N'কোর',                        8, N'pi-fw pi-sign-out',             'pi', NULL, 1, N'/basic-setup/corps',                                  0, NULL, 0, NULL, NULL, NULL,  8, 1, 1, NULL, 'system', 'system')
,(51, N'Trade',                          N'ট্রেড',                      8, N'pi-fw pi-sign-out',             'pi', NULL, 1, N'/basic-setup/trade',                                  0, NULL, 0, NULL, NULL, NULL,  9, 1, 1, NULL, 'system', 'system')
,(52, N'Batch',                          N'ব্যাচ',                      8, N'pi-fw pi-sign-out',             'pi', NULL, 1, N'/basic-setup/batch',                                  0, NULL, 0, NULL, NULL, NULL, 10, 1, 1, NULL, 'system', 'system')
,(53, N'Employee Status Type',           N'কর্মচারী অবস্থার ধরন',       8, N'pi-fw pi-info-circle',          'pi', NULL, 1, N'/basic-setup/employee-status-type',                   0, NULL, 0, NULL, NULL, NULL, 11, 1, 1, NULL, 'system', 'system')
,(54, N'Employee Type',                  N'কর্মচারী ধরন',               8, N'pi-fw pi-user-edit',            'pi', NULL, 1, N'/basic-setup/employee-type',                          0, NULL, 0, NULL, NULL, NULL, 12, 1, 1, NULL, 'system', 'system')
,(55, N'Officer Type',                   N'অফিসার ধরন',                 8, N'pi-fw pi-user-edit',            'pi', NULL, 1, N'/basic-setup/officer-type',                           0, NULL, 0, NULL, NULL, NULL, 13, 1, 1, NULL, 'system', 'system')
,(56, N'Appointment Category',           N'নিয়োগ বিভাগ',                8, N'pi-fw pi-sitemap',              'pi', NULL, 1, N'/basic-setup/appointment-category',                   0, NULL, 0, NULL, NULL, NULL, 14, 1, 1, NULL, 'system', 'system')
,(57, N'RAB ID',                         N'র‍্যাব আইডি',                 8, N'pi-fw pi-id-card',              'pi', NULL, 1, N'/basic-setup/rab-id-serial',                          0, NULL, 0, NULL, NULL, NULL, 15, 1, 1, NULL, 'system', 'system')
,(58, N'RAB Structure',                  N'র‍্যাব কাঠামো',               8, N'pi-fw pi-sitemap',              'pi', NULL, 1, N'/basic-setup/rab-structure',                          0, NULL, 0, NULL, NULL, NULL, 16, 1, 1, NULL, 'system', 'system')
,(59, N'RAB Unit',                       N'র‍্যাব ইউনিট',                8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/rab-unit',                               0, NULL, 0, NULL, NULL, NULL, 17, 1, 1, NULL, 'system', 'system')
,(60, N'RAB Wing',                       N'র‍্যাব উইং',                  8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/rab-wing',                               0, NULL, 0, NULL, NULL, NULL, 18, 1, 1, NULL, 'system', 'system')
,(61, N'RAB Branch',                     N'র‍্যাব শাখা',                 8, N'pi-fw pi-clone',                'pi', NULL, 1, N'/basic-setup/rab-branch',                             0, NULL, 0, NULL, NULL, NULL, 19, 1, 1, NULL, 'system', 'system')
,(62, N'Country',                        N'দেশ',                        8, N'pi-fw pi-globe',                'pi', NULL, 1, N'/basic-setup/country',                                0, NULL, 0, NULL, NULL, NULL, 20, 1, 1, NULL, 'system', 'system')
,(63, N'Division',                       N'বিভাগ',                      8, N'pi-fw pi-map',                  'pi', NULL, 1, N'/basic-setup/division',                               0, NULL, 0, NULL, NULL, NULL, 21, 1, 1, NULL, 'system', 'system')
,(64, N'District',                       N'জেলা',                       8, N'pi-fw pi-map-marker',           'pi', NULL, 1, N'/basic-setup/district',                               0, NULL, 0, NULL, NULL, NULL, 22, 1, 1, NULL, 'system', 'system')
,(65, N'Upazila',                        N'উপজেলা',                     8, N'pi-fw pi-compass',              'pi', NULL, 1, N'/basic-setup/upazila',                                0, NULL, 0, NULL, NULL, NULL, 23, 1, 1, NULL, 'system', 'system')
,(66, N'Post Office',                    N'ডাকঘর',                      8, N'pi-fw pi-compass',              'pi', NULL, 1, N'/basic-setup/post-office',                            0, NULL, 0, NULL, NULL, NULL, 24, 1, 1, NULL, 'system', 'system')
,(67, N'Blood Group',                    N'রক্তের গ্রুপ',               8, N'pi-fw pi-heart',                'pi', NULL, 1, N'/basic-setup/blood-group',                            0, NULL, 0, NULL, NULL, NULL, 25, 1, 1, NULL, 'system', 'system')
,(68, N'Relationship',                   N'সম্পর্ক',                    8, N'pi-fw pi-users',                'pi', NULL, 1, N'/basic-setup/relationship',                           0, NULL, 0, NULL, NULL, NULL, 26, 1, 1, NULL, 'system', 'system')
,(69, N'Marital Status',                 N'বৈবাহিক অবস্থা',             8, N'pi-fw pi-user',                 'pi', NULL, 1, N'/basic-setup/marital-status',                         0, NULL, 0, NULL, NULL, NULL, 27, 1, 1, NULL, 'system', 'system')
,(70, N'Gender',                         N'লিঙ্গ',                      8, N'pi-fw pi-venus-mars',           'pi', NULL, 1, N'/basic-setup/gender',                                 0, NULL, 0, NULL, NULL, NULL, 28, 1, 1, NULL, 'system', 'system')
,(71, N'Prefix',                         N'উপাধি',                      8, N'pi-fw pi-user',                 'pi', NULL, 1, N'/basic-setup/prefix',                                 0, NULL, 0, NULL, NULL, NULL, 29, 1, 1, NULL, 'system', 'system')
,(72, N'Religion',                       N'ধর্ম',                       8, N'pi-fw pi-moon',                 'pi', NULL, 1, N'/basic-setup/religion',                               0, NULL, 0, NULL, NULL, NULL, 30, 1, 1, NULL, 'system', 'system')
,(73, N'Occupation',                     N'পেশা',                       8, N'pi-fw pi-briefcase',            'pi', NULL, 1, N'/basic-setup/occupation',                             0, NULL, 0, NULL, NULL, NULL, 31, 1, 1, NULL, 'system', 'system')
,(74, N'Education Qualification',        N'শিক্ষাগত যোগ্যতা',           8, N'pi-fw pi-book',                 'pi', NULL, 1, N'/basic-setup/education-qualification',                0, NULL, 0, NULL, NULL, NULL, 32, 1, 1, NULL, 'system', 'system')
,(75, N'Education Institution Type',     N'শিক্ষা প্রতিষ্ঠানের ধরন',    8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/education-institution-type',             0, NULL, 0, NULL, NULL, NULL, 33, 1, 1, NULL, 'system', 'system')
,(76, N'Education Institution',          N'শিক্ষা প্রতিষ্ঠান',          8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/education-institution',                  0, NULL, 0, NULL, NULL, NULL, 34, 1, 1, NULL, 'system', 'system')
,(77, N'Educational Department',         N'শিক্ষা বিভাগ',               8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/educational-department',                 0, NULL, 0, NULL, NULL, NULL, 35, 1, 1, NULL, 'system', 'system')
,(78, N'Educational Subject',            N'শিক্ষা বিষয়',               8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/education-subject',                      0, NULL, 0, NULL, NULL, NULL, 36, 1, 1, NULL, 'system', 'system')
,(79, N'Education Result',               N'শিক্ষা ফলাফল',               8, N'pi-fw pi-check-square',         'pi', NULL, 1, N'/basic-setup/education-result',                       0, NULL, 0, NULL, NULL, NULL, 37, 1, 1, NULL, 'system', 'system')
,(80, N'Course Type',                    N'কোর্সের ধরন',                8, N'pi-fw pi-list',                 'pi', NULL, 1, N'/basic-setup/course-type',                            0, NULL, 0, NULL, NULL, NULL, 38, 1, 1, NULL, 'system', 'system')
,(81, N'Course Name',                    N'কোর্সের নাম',                8, N'pi-fw pi-list',                 'pi', NULL, 1, N'/basic-setup/course-name',                            0, NULL, 0, NULL, NULL, NULL, 39, 1, 1, NULL, 'system', 'system')
,(82, N'Course Grade',                   N'কোর্স গ্রেড',                8, N'pi-fw pi-star',                 'pi', NULL, 1, N'/basic-setup/course-grade',                           0, NULL, 0, NULL, NULL, NULL, 40, 1, 1, NULL, 'system', 'system')
,(83, N'Gallantry Awards / Decoration',  N'বীরত্ব পুরস্কার / সজ্জা',    8, N'pi-fw pi-star',                 'pi', NULL, 1, N'/basic-setup/decoration',                             0, NULL, 0, NULL, NULL, NULL, 41, 1, 1, NULL, 'system', 'system')
,(84, N'Professional Qualification',     N'পেশাদার যোগ্যতা',            8, N'pi-fw pi-star',                 'pi', NULL, 1, N'/basic-setup/professional-qualification',              0, NULL, 0, NULL, NULL, NULL, 42, 1, 1, NULL, 'system', 'system')
,(85, N'Personal Qualification',         N'ব্যক্তিগত যোগ্যতা',          8, N'pi-fw pi-id-card',              'pi', NULL, 1, N'/basic-setup/personal-qualification',                 0, NULL, 0, NULL, NULL, NULL, 43, 1, 1, NULL, 'system', 'system')
,(86, N'Visit Type',                     N'ভিজিটের ধরন',                8, N'pi-fw pi-calendar',             'pi', NULL, 1, N'/basic-setup/visit-type',                             0, NULL, 0, NULL, NULL, NULL, 44, 1, 1, NULL, 'system', 'system')
,(87, N'Punishment Type',                N'শাস্তির ধরন',                8, N'pi-fw pi-ban',                  'pi', NULL, 1, N'/basic-setup/punishment-type',                        0, NULL, 0, NULL, NULL, NULL, 45, 1, 1, NULL, 'system', 'system')
,(88, N'Offence Type',                   N'অপরাধের ধরন',                8, N'pi-fw pi-exclamation-triangle',  'pi', NULL, 1, N'/basic-setup/offence-type',                          0, NULL, 0, NULL, NULL, NULL, 46, 1, 1, NULL, 'system', 'system')
,(89, N'Brief Statement of Offence',     N'অপরাধের সংক্ষিপ্ত বিবরণী',   8, N'pi-fw pi-file-edit',            'pi', NULL, 1, N'/basic-setup/brief-statement-of-offence',             0, NULL, 0, NULL, NULL, NULL, 47, 1, 1, NULL, 'system', 'system')
,(90, N'Leave Type',                     N'ছুটির ধরন',                  8, N'pi-fw pi-sign-out',             'pi', NULL, 1, N'/basic-setup/leave-type',                             0, NULL, 0, NULL, NULL, NULL, 48, 1, 1, NULL, 'system', 'system')
,(91, N'Medical Category Type',          N'মেডিকেল ক্যাটাগরি ধরন',      8, N'pi-fw pi-heart',                'pi', NULL, 1, N'/basic-setup/medical-category-type',                  0, NULL, 0, NULL, NULL, NULL, 49, 1, 1, NULL, 'system', 'system')
,(92, N'Visit Subject Type',             N'ভিজিট বিষয়ের ধরন',           8, N'pi-fw pi-list',                 'pi', NULL, 1, N'/basic-setup/subject-type',                           0, NULL, 0, NULL, NULL, NULL, 50, 1, 1, NULL, 'system', 'system')
,(93, N'Bank',                           N'ব্যাংক',                     8, N'pi-fw pi-wallet',               'pi', NULL, 1, N'/basic-setup/bank',                                   0, NULL, 0, NULL, NULL, NULL, 51, 1, 1, NULL, 'system', 'system')
,(94, N'Bank Branch',                    N'ব্যাংক শাখা',                8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/bank-branch',                            0, NULL, 0, NULL, NULL, NULL, 52, 1, 1, NULL, 'system', 'system')
,(95, N'Absent Type',                    N'অনুপস্থিতির ধরন',            8, N'pi-fw pi-ban',                  'pi', NULL, 1, N'/basic-setup/absent-type',                            0, NULL, 0, NULL, NULL, NULL, 53, 1, 1, NULL, 'system', 'system')
,(96, N'Training Institution',           N'প্রশিক্ষণ প্রতিষ্ঠান',       8, N'pi-fw pi-building',             'pi', NULL, 1, N'/basic-setup/training-institution',                   0, NULL, 0, NULL, NULL, NULL, 54, 1, 1, NULL, 'system', 'system')
,(97, N'Notesheet Template',             N'নোটশীট টেমপ্লেট',            8, N'pi-fw pi-file-edit',            'pi', NULL, 1, N'/basic-setup/notesheet-template',                     0, NULL, 0, NULL, NULL, NULL, 55, 1, 1, NULL, 'system', 'system')
,(3126, N'NoteSheet Approver Config',    N'নোটশীট অনুমোদনকারী কনফিগারেশন', 8, N'pi-fw pi-users',             'pi', NULL, 1, N'/basic-setup/notesheet-approver-config',              0, NULL, 0, NULL, NULL, NULL, 56, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "NoteSheet" (ParentMenuId = 9)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (98,  N'Generate NoteSheet',        N'নোটশীট তৈরি',               9, N'pi-fw pi-plus',          'pi', NULL, 1, N'/notesheet-generate',       0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(99,  N'Note-Sheet for Ex-BD Leave', N'প্রাক্তন বিডি ছুটি নোটশীট', 9, N'pi-fw pi-send',          'pi', NULL, 1, N'/notesheet-ex-bd-leave',    0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system')
,(100, N'Draft Note-Sheet List',      N'খসড়া নোটশীট তালিকা',       9, N'pi-fw pi-file-edit',     'pi', NULL, 1, N'/notesheet-list/draft',     0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system')
,(101, N'Pending for Approval',       N'অনুমোদনের অপেক্ষায়',        9, N'pi-fw pi-clock',         'pi', NULL, 1, N'/notesheet-list/pending',   0, NULL, 0, NULL, NULL, NULL, 4, 1, 1, NULL, 'system', 'system')
,(102, N'Approved Note-Sheet List',   N'অনুমোদিত নোটশীট তালিকা',    9, N'pi-fw pi-check-circle',  'pi', NULL, 1, N'/notesheet-list/approved',  0, NULL, 0, NULL, NULL, NULL, 5, 1, 1, NULL, 'system', 'system')
,(103, N'Declined Note-Sheet List',   N'প্রত্যাখ্যাত নোটশীট তালিকা', 9, N'pi-fw pi-times-circle', 'pi', NULL, 1, N'/notesheet-list/declined',  0, NULL, 0, NULL, NULL, NULL, 6, 1, 1, NULL, 'system', 'system')
,(104, N'All Note-Sheet',             N'সকল নোটশীট',                9, N'pi-fw pi-list',          'pi', NULL, 1, N'/notesheet-list/all',       0, NULL, 0, NULL, NULL, NULL, 7, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Leave Application" (ParentMenuId = 10)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (105, N'Apply for Leave',          N'ছুটির জন্য আবেদন',       10, N'pi-fw pi-plus', 'pi', NULL, 1, N'/leave-application/apply', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(106, N'Leave Application List',   N'ছুটির আবেদন তালিকা',     10, N'pi-fw pi-list', 'pi', NULL, 1, N'/leave-application/list',  0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "New Posting Order" (ParentMenuId = 11)
-- Actual DB IDs: 107, 108, 109, 110, 1126
-- New notesheet list items are created by Menu_Restructure_PostingMenus.sql (auto-generated Ids)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (107,  N'Create Draft New Posting List',     N'খসড়া নতুন পোস্টিং তালিকা তৈরি',  11, N'pi-fw pi-list',          'pi', NULL, 1, N'/supernumerary-list',                    0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(109,  N'Add Draft New Posting',             N'খসড়া নতুন পোস্টিং যোগ করুন',      11, N'pi-fw pi-file-edit',     'pi', NULL, 1, N'/posting/add-draft-new-posting',         0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system')
,(110,  N'Generate New Posting Note-Sheet',   N'নতুন পোস্টিং নোটশীট তৈরি',         11, N'pi-fw pi-plus',          'pi', NULL, 1, N'/posting/notesheet-generate',            0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system')
,(108,  N'Draft Posting Order Notesheet',     N'খসড়া পোস্টিং আদেশ নোটশীট',        11, N'pi-fw pi-file-edit',     'pi', NULL, 1, N'/notesheet-list/draft-new-posting',      0, NULL, 0, NULL, NULL, NULL, 4, 1, 1, NULL, 'system', 'system')
-- NOTE: Pending/Approved/Declined/All Note-Sheet menus (SortOrder 5-8) are auto-generated by migration
,(1126, N'Posting Order Receive',             N'পোস্টিং আদেশ গ্রহণ',                11, N'pi pi-check-circle',     'pi', NULL, 1, N'/posting/posting-order-receive',         0, NULL, 0, NULL, NULL, NULL, 9, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "Inter-Posting Order" (auto-generated ParentMenuId)
-- Actual DB IDs: 111, 2126
-- New notesheet list items are created by Menu_Restructure_PostingMenus.sql (auto-generated Ids)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (2126, N'Create Draft Inter-Posting List',   N'খসড়া আন্তঃপোস্টিং তালিকা তৈরি',   11, N'pi-fw pi-file-edit',     'pi', NULL, 1, N'/posting/add-draft-inter-posting',             0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(111,  N'Generate Inter-Posting Note-Sheet', N'আন্তঃপোস্টিং নোটশীট তৈরি',         11, N'pi-fw pi-arrows-h',      'pi', NULL, 1, N'/posting/inter-posting-notesheet-generate',   0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system');
-- NOTE: Draft/Pending/Approved/Declined/All Note-Sheet menus (SortOrder 3-7) are auto-generated by migration

-- ============================================================
-- CHILD MENUS under "Files Management" (ParentMenuId = 12)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (112, N'Search Documents', N'ডকুমেন্ট অনুসন্ধান', 12, N'pi-fw pi-search', 'pi', NULL, 1, N'/pdf-vault/search',    0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(113, N'Upload PDF',       N'পিডিএফ আপলোড',       12, N'pi-fw pi-upload', 'pi', NULL, 1, N'/pdf-vault/upload',    0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system')
,(114, N'All Documents',    N'সকল ডকুমেন্ট',        12, N'pi-fw pi-list',   'pi', NULL, 1, N'/pdf-vault/documents', 0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system')
,(115, N'Upload Image',     N'ছবি আপলোড',           12, N'pi-fw pi-image',  'pi', NULL, 1, N'/image-vault/upload',  0, NULL, 0, NULL, NULL, NULL, 4, 1, 1, NULL, 'system', 'system')
,(116, N'Find Image',       N'ছবি খুঁজুন',           12, N'pi-fw pi-search', 'pi', NULL, 1, N'/image-vault/find',    0, NULL, 0, NULL, NULL, NULL, 5, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "User Manage" (ParentMenuId = 13)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (117, N'Create User',              N'ব্যবহারকারী তৈরি',                 13, N'pi-fw pi-user-plus', 'pi', NULL, 1, N'/identity/user-create',           0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system')
,(118, N'Roles',                    N'ভূমিকা',                           13, N'pi-fw pi-list',      'pi', NULL, 1, N'/identity/roles',                 0, NULL, 0, NULL, NULL, NULL, 2, 1, 1, NULL, 'system', 'system')
,(119, N'User-Employee Mapping',    N'ব্যবহারকারী-কর্মচারী ম্যাপিং',     13, N'pi-fw pi-id-card',   'pi', NULL, 1, N'/identity/user-employee-mapping', 0, NULL, 0, NULL, NULL, NULL, 3, 1, 1, NULL, 'system', 'system');

-- ============================================================
-- CHILD MENUS under "System Administration" (ParentMenuId = 14)
-- ============================================================
INSERT INTO dbo.Menu (Id, MenuNameEn, MenuNameBangla, ParentMenuId, IconName, IconType, CssClass, MenuType, RouterName, ExactMatch, RouterOutlet, IsExternal, Url, Target, RouteParamsJson, SortOrder, IsVisible, IsActive, PermissionKey, CreatedBy, LastUpdatedBy)
VALUES
 (120, N'Menu Management', N'মেনু ব্যবস্থাপনা', 14, N'pi-fw pi-bars', 'pi', NULL, 1, N'/menu-management', 0, NULL, 0, NULL, NULL, NULL, 1, 1, 1, NULL, 'system', 'system');

SET IDENTITY_INSERT dbo.Menu OFF;

-- ============================================================
-- Verify: Total count should be 132 (includes all posting menus)
-- ============================================================
SELECT COUNT(*) AS TotalMenus FROM dbo.Menu;
SELECT ParentMenuId, COUNT(*) AS Children FROM dbo.Menu WHERE ParentMenuId IS NOT NULL GROUP BY ParentMenuId ORDER BY ParentMenuId;
