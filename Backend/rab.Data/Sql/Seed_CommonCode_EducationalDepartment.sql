-- ============================================================================
-- Seed Educational Departments into dbo.CommonCode
--   CodeType = 'EducationalDepartment'  (CodeValueEN / CodeValueBN / Status)
-- Flat list (no parent). EN + BN names only.
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- Source: University of Dhaka department list + common engineering departments.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

BEGIN TRY
BEGIN TRAN;

DECLARE @Dept TABLE (SortOrder int IDENTITY(1,1), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Dept (NameEN, NameBN) VALUES
    -- Faculty of Arts
    (N'Department of Bangla',                                          N'বাংলা বিভাগ'),
    (N'Department of English',                                         N'ইংরেজি বিভাগ'),
    (N'Department of History',                                         N'ইতিহাস বিভাগ'),
    (N'Department of Islamic History and Culture',                    N'ইসলামের ইতিহাস ও সংস্কৃতি বিভাগ'),
    (N'Department of Philosophy',                                      N'দর্শন বিভাগ'),
    (N'Department of Information Science and Library Management',      N'তথ্যবিজ্ঞান ও গ্রন্থাগার ব্যবস্থাপনা বিভাগ'),
    (N'Department of Arabic',                                          N'আরবি বিভাগ'),
    (N'Department of Islamic Studies',                                N'ইসলামিক স্টাডিজ বিভাগ'),
    (N'Department of Sanskrit',                                        N'সংস্কৃত বিভাগ'),
    (N'Department of Pali and Buddhist Studies',                      N'পালি এবং বৌদ্ধ অধ্যয়ন বিভাগ'),
    (N'Department of Persian Language and Literature',                N'ফারসি ভাষা ও সাহিত্য বিভাগ'),
    (N'Department of Urdu',                                            N'উর্দু বিভাগ'),
    (N'Department of Linguistics',                                     N'ভাষাবিজ্ঞান বিভাগ'),
    (N'Department of Theatre and Performance Studies',                N'থিয়েটার এন্ড পারফরম্যান্স স্টাডিজ বিভাগ'),
    (N'Department of Music',                                           N'সংগীত বিভাগ'),
    (N'Department of World Religions and Culture',                    N'বিশ্বধর্ম ও সংস্কৃতি বিভাগ'),
    -- Faculty of Science
    (N'Department of Physics',                                         N'পদার্থবিজ্ঞান বিভাগ'),
    (N'Department of Mathematics',                                     N'গণিত বিভাগ'),
    (N'Department of Chemistry',                                       N'রসায়ন বিভাগ'),
    (N'Department of Statistics',                                      N'পরিসংখ্যান বিভাগ'),
    (N'Department of Theoretical Physics',                            N'তাত্ত্বিক পদার্থবিজ্ঞান বিভাগ'),
    (N'Department of Biomedical Physics and Technology',              N'বায়োমেডিকাল ফিজিক্স ও প্রযুক্তি বিভাগ'),
    (N'Department of Applied Mathematics',                            N'ফলিত গণিত বিভাগ'),
    -- Faculty of Law
    (N'Department of Law',                                             N'আইন বিভাগ'),
    -- Faculty of Business Studies
    (N'Department of Accounting',                                      N'হিসাববিজ্ঞান বিভাগ'),
    (N'Department of Management',                                      N'ব্যবস্থাপনা বিভাগ'),
    (N'Department of Marketing',                                       N'মার্কেটিং বিভাগ'),
    (N'Department of Finance',                                         N'ফিন্যান্স বিভাগ'),
    (N'Department of Banking and Insurance',                          N'ব্যাংকিং ও বীমা বিভাগ'),
    (N'Department of Management Information Systems',                 N'ম্যানেজমেন্ট ইনফরমেশন সিস্টেমস বিভাগ'),
    (N'Department of International Business',                          N'আন্তর্জাতিক ব্যবসায় বিভাগ'),
    (N'Department of Organization Strategy and Leadership',           N'সাংগঠনিক কৌশল ও নেতৃত্ব বিভাগ'),
    (N'Department of Tourism and Hospitality Management',             N'পর্যটন ও আতিথেয়তা ব্যবস্থাপনা বিভাগ'),
    -- Faculty of Social Sciences
    (N'Department of Economics',                                       N'অর্থনীতি বিভাগ'),
    (N'Department of Political Science',                               N'রাষ্ট্রবিজ্ঞান বিভাগ'),
    (N'Department of Sociology',                                       N'সমাজবিজ্ঞান বিভাগ'),
    (N'Department of Public Administration',                          N'লোক প্রশাসন বিভাগ'),
    (N'Department of Anthropology',                                    N'নৃবিজ্ঞান বিভাগ'),
    (N'Department of Mass Communication and Journalism',              N'গণযোগাযোগ ও সাংবাদিকতা বিভাগ'),
    (N'Department of International Relations',                         N'আন্তর্জাতিক সম্পর্ক বিভাগ'),
    (N'Department of Psychology',                                      N'মনোবিজ্ঞান বিভাগ'),
    (N'Department of Population Sciences',                            N'পপুলেশন সায়েন্সেস বিভাগ'),
    (N'Department of Development Studies',                            N'উন্নয়ন অধ্যয়ন বিভাগ'),
    (N'Department of Women and Gender Studies',                       N'উইমেন এন্ড জেন্ডার স্টাডিজ বিভাগ'),
    (N'Department of Criminology',                                     N'অপরাধবিজ্ঞান বিভাগ'),
    (N'Department of Peace and Conflict Studies',                     N'শান্তি ও সংঘর্ষ অধ্যয়ন বিভাগ'),
    (N'Department of Japanese Studies',                               N'জাপানিজ স্টাডিজ বিভাগ'),
    -- Faculty of Biological Sciences
    (N'Department of Botany',                                          N'উদ্ভিদবিজ্ঞান বিভাগ'),
    (N'Department of Zoology',                                         N'প্রাণিবিজ্ঞান বিভাগ'),
    (N'Department of Biochemistry and Molecular Biology',             N'প্রাণরসায়ন ও অণুপ্রাণবিজ্ঞান বিভাগ'),
    (N'Department of Microbiology',                                    N'অণুজীববিজ্ঞান বিভাগ'),
    (N'Department of Genetic Engineering and Biotechnology',          N'জেনেটিক ইঞ্জিনিয়ারিং ও বায়োটেকনোলজি বিভাগ'),
    (N'Department of Fisheries',                                       N'মৎস্যবিজ্ঞান বিভাগ'),
    -- Faculty of Pharmacy
    (N'Department of Pharmacy',                                        N'ফার্মেসি বিভাগ'),
    (N'Department of Pharmaceutical Chemistry',                       N'ফার্মাসিউটিক্যাল কেমিস্ট্রি বিভাগ'),
    (N'Department of Pharmaceutical Technology',                      N'ফার্মাসিউটিক্যাল টেকনোলজি বিভাগ'),
    (N'Department of Clinical Pharmacy and Pharmacology',             N'ক্লিনিক্যাল ফার্মেসি ও ফার্মাকোলজি বিভাগ'),
    -- Faculty of Earth and Environmental Sciences
    (N'Department of Geography and Environment',                      N'ভূগোল ও পরিবেশ বিভাগ'),
    (N'Department of Geology',                                         N'ভূতত্ত্ব বিভাগ'),
    (N'Department of Oceanography',                                    N'সমুদ্রবিজ্ঞান বিভাগ'),
    (N'Department of Soil, Water and Environment',                    N'মৃত্তিকা, পানি ও পরিবেশ বিভাগ'),
    (N'Department of Disaster Science and Climate Resilience',        N'দুর্যোগ বিজ্ঞান ও জলবায়ু সহনশীলতা বিভাগ'),
    (N'Department of Meteorology',                                     N'আবহবিজ্ঞান বিভাগ'),
    -- Faculty of Engineering and Technology
    (N'Department of Computer Science and Engineering',               N'কম্পিউটার বিজ্ঞান ও প্রকৌশল বিভাগ'),
    (N'Department of Electrical and Electronic Engineering',          N'তড়িৎ ও ইলেকট্রনিক প্রকৌশল বিভাগ'),
    (N'Department of Applied Chemistry and Chemical Engineering',     N'ফলিত রসায়ন ও কেমিকৌশল বিভাগ'),
    (N'Department of Nuclear Engineering',                            N'পরমাণু প্রকৌশল বিভাগ'),
    (N'Department of Robotics and Mechatronics Engineering',          N'রোবোটিক্স ও মেকাট্রনিক্স ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Theoretical and Computational Chemistry',        N'তাত্ত্বিক ও কম্পিউটেশনাল রসায়ন বিভাগ'),
    -- Faculty of Fine Art
    (N'Department of Drawing and Painting',                           N'চিত্রকলা বিভাগ'),
    (N'Department of Printmaking',                                     N'ছাপচিত্র বিভাগ'),
    (N'Department of Sculpture',                                       N'ভাস্কর্য বিভাগ'),
    (N'Department of Ceramic',                                         N'সেরামিক বিভাগ'),
    (N'Department of Craft',                                           N'কারুশিল্প বিভাগ'),
    (N'Department of Graphic Design',                                  N'গ্রাফিক ডিজাইন বিভাগ'),
    (N'Department of Art History',                                     N'শিল্পকলার ইতিহাস বিভাগ'),
    (N'Department of Oriental Art',                                    N'প্রাচ্যকলা বিভাগ'),
    -- Faculty of Education
    (N'Department of Educational and Counselling Psychology',         N'শিক্ষা ও কাউন্সেলিং মনোবিজ্ঞান বিভাগ'),
    (N'Department of Printing and Publication Studies',               N'মুদ্রণ ও প্রকাশনা অধ্যয়ন বিভাগ'),
    (N'Department of Television, Film and Photography',               N'টেলিভিশন, চলচ্চিত্র ও আলোকচিত্র বিভাগ'),
    (N'Department of Dance',                                           N'নৃত্যকলা বিভাগ'),
    -- Faculty of Medicine
    (N'Department of Clinical Psychology',                            N'ক্লিনিক্যাল সাইকোলজি বিভাগ'),
    (N'Department of Communication Disorders',                        N'কমিউনিকেশন ডিসঅর্ডার বিভাগ'),
    (N'Department of Public Health',                                   N'জনস্বাস্থ্য বিভাগ'),
    -- Common engineering departments (Bangladesh universities)
    (N'Department of Civil Engineering',                              N'পুরকৌশল বিভাগ'),
    (N'Department of Structural Engineering',                         N'স্ট্রাকচারাল ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Water Resources Engineering',                    N'পানি সম্পদ প্রকৌশল বিভাগ'),
    (N'Department of Urban and Regional Planning',                    N'নগর ও অঞ্চল পরিকল্পনা বিভাগ'),
    (N'Department of Architecture',                                    N'স্থাপত্য বিভাগ'),
    (N'Department of Electronics and Communication Engineering',      N'ইলেকট্রনিক্স ও যোগাযোগ প্রকৌশল বিভাগ'),
    (N'Department of Electronics and Telecommunication Engineering',  N'ইলেকট্রনিক্স ও টেলিযোগাযোগ প্রকৌশল বিভাগ'),
    (N'Department of Biomedical Engineering',                         N'বায়োমেডিকাল ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Mechanical Engineering',                         N'যন্ত্রকৌশল বিভাগ'),
    (N'Department of Industrial and Production Engineering',          N'শিল্প ও উৎপাদন প্রকৌশল বিভাগ'),
    (N'Department of Aeronautical Engineering',                       N'বিমানচালনা প্রকৌশল বিভাগ'),
    (N'Department of Automobile Engineering',                         N'অটোমোবাইল ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Naval Architecture and Marine Engineering',      N'নৌ-স্থাপত্য ও সামুদ্রিক প্রকৌশল বিভাগ'),
    (N'Department of Information Technology',                         N'তথ্য প্রযুক্তি বিভাগ'),
    (N'Department of Software Engineering',                           N'সফটওয়্যার ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Chemical Engineering',                           N'রসায়ন প্রকৌশল বিভাগ'),
    (N'Department of Materials and Metallurgical Engineering',        N'পদার্থ ও ধাতুকৌশল বিভাগ'),
    (N'Department of Petroleum and Mining Engineering',               N'পেট্রোলিয়াম ও খনিকৌশল বিভাগ'),
    (N'Department of Environmental Engineering',                      N'পরিবেশ প্রকৌশল বিভাগ'),
    (N'Department of Textile Engineering',                            N'বস্ত্র প্রকৌশল বিভাগ'),
    (N'Department of Fashion and Apparel Engineering',               N'ফ্যাশন ও পোশাক প্রকৌশল বিভাগ'),
    (N'Department of Jute and Fibre Engineering',                     N'পাট ও আঁশ প্রকৌশল বিভাগ'),
    (N'Department of Agricultural Engineering',                       N'কৃষি প্রকৌশল বিভাগ'),
    (N'Department of Food Processing and Engineering',                N'খাদ্য প্রক্রিয়াকরণ ও প্রকৌশল বিভাগ'),
    (N'Department of Power Engineering',                              N'শক্তি প্রকৌশল বিভাগ'),
    (N'Department of Renewable Energy Engineering',                   N'নবায়নযোগ্য শক্তি প্রকৌশল বিভাগ'),
    (N'Department of Glass and Ceramic Engineering',                  N'গ্লাস ও সেরামিক প্রকৌশল বিভাগ'),
    (N'Department of Leather Engineering and Technology',             N'চামড়া প্রকৌশল ও প্রযুক্তি বিভাগ'),
    (N'Department of Mechatronics Engineering',                       N'মেকাট্রনিক্স ইঞ্জিনিয়ারিং বিভাগ'),
    (N'Department of Robotics and Automation Engineering',            N'রোবোটিক্স ও অটোমেশন প্রকৌশল বিভাগ');

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationalDepartment', c.NameEN, MAX(c.NameBN), 1, MIN(c.SortOrder), @User, @Now, @User, @Now
FROM @Dept c
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode e
    WHERE e.CodeType = 'EducationalDepartment' AND e.CodeValueEN = c.NameEN
)
GROUP BY c.NameEN;

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'EducationalDepartment');
PRINT 'EducationalDepartment seed completed. Rows now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
