-- View: Education Info by Employee (Educational History)
-- Exposes education records per employee: Duration (From/To), School/College/University,
-- Name of Exam/Degree, Subjects/Departments, Result, Passing Year, Remarks.
-- Query by EmployeeID: SELECT * FROM vw_EducationInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_EducationInfoByEmployee] AS
SELECT
    e.[EmployeeId]                               AS EmployeeID,
    e.[EducationId]                              AS Ser,
    e.[DateFrom]                                 AS DurationFrom,
    e.[DateTo]                                   AS DurationTo,
    e.[InstituteName]                            AS InstituteNameId,
    cc_institute.[CodeValueEN]                   AS SchoolCollegeUniversity,
    cc_institute.[CodeValueBN]                  AS SchoolCollegeUniversityBN,
    e.[InstituteType]                            AS InstituteTypeId,
    cc_insttype.[CodeValueEN]                     AS InstituteType,
    cc_insttype.[CodeValueBN]                    AS InstituteTypeBN,
    e.[ExamName]                                 AS ExamDegreeId,
    cc_exam.[CodeValueEN]                        AS NameOfExamDegree,
    cc_exam.[CodeValueBN]                        AS NameOfExamDegreeBN,
    e.[DepartmentName]                           AS DepartmentId,
    cc_dept.[CodeValueEN]                        AS SubjectsDepartments,
    cc_dept.[CodeValueBN]                        AS SubjectsDepartmentsBN,
    e.[SubjectName]                              AS SubjectId,
    cc_subject.[CodeValueEN]                     AS Subject,
    cc_subject.[CodeValueBN]                     AS SubjectBN,
    e.[Grade]                                    AS ResultId,
    cc_grade.[CodeValueEN]                       AS Result,
    cc_grade.[CodeValueBN]                       AS ResultBN,
    e.[GradePoint]                               AS GradePoint,
    e.[PassingYear]                              AS PassingYear,
    e.[Remarks]
FROM [dbo].[EducationInfo] e
LEFT JOIN [dbo].[CommonCode] cc_institute
    ON cc_institute.[CodeId] = e.[InstituteName]
   AND cc_institute.[CodeType] = N'EducationInstitution'
LEFT JOIN [dbo].[CommonCode] cc_insttype
    ON cc_insttype.[CodeId] = e.[InstituteType]
   AND cc_insttype.[CodeType] = N'EducationInstitutionType'
LEFT JOIN [dbo].[CommonCode] cc_exam
    ON cc_exam.[CodeId] = e.[ExamName]
   AND cc_exam.[CodeType] = N'EducationQualification'
LEFT JOIN [dbo].[CommonCode] cc_dept
    ON cc_dept.[CodeId] = e.[DepartmentName]
   AND cc_dept.[CodeType] = N'EducationalDepartment'
LEFT JOIN [dbo].[CommonCode] cc_subject
    ON cc_subject.[CodeId] = e.[SubjectName]
   AND cc_subject.[CodeType] = N'EducationSubject'
LEFT JOIN [dbo].[CommonCode] cc_grade
    ON cc_grade.[CodeId] = e.[Grade]
   AND cc_grade.[CodeType] = N'EducationResult';

GO
