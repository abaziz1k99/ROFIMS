-- View: Course Information by Employee
-- Exposes course records per employee with display names from CommonCode and TrainingInstitute.
-- Query by EmployeeID: SELECT * FROM vw_CourseInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_CourseInfoByEmployee] AS
SELECT
    c.[EmployeeId]                                 AS EmployeeID,
    c.[CourseId]                                   AS Ser,
    c.[CourseType]                                 AS CourseTypeId,
    cc_type.[CodeValueEN]                          AS CourseType,
    cc_type.[CodeValueBN]                          AS CourseTypeBN,
    c.[CourseName]                                 AS CourseNameId,
    cc_name.[CodeValueEN]                          AS CourseName,
    cc_name.[CodeValueBN]                          AS CourseNameBN,
    c.[TrainingInstitueName]                       AS TrainingInstituteId,
    ti.[TrainingInstituteNameEN]                   AS TrainingInstituteName,
    ti.[TrainingInstituteNameBN]                   AS TrainingInstituteNameBN,
    c.[Country]                                    AS CountryId,
    cc_country.[CodeValueEN]                       AS Country,
    cc_country.[CodeValueBN]                       AS CountryBN,
    c.[Address]                                    AS Address,
    c.[DateFrom]                                   AS DateFrom,
    c.[DateTo]                                     AS DateTo,
    c.[Result]                                     AS Result,
    c.[Auth]                                       AS Auth,
    c.[Remarks]                                    AS Remarks
FROM [dbo].[CourseInfo] c
LEFT JOIN [dbo].[CommonCode] cc_type
    ON cc_type.[CodeId] = c.[CourseType]
   AND cc_type.[CodeType] = N'CourseType'
LEFT JOIN [dbo].[CommonCode] cc_name
    ON cc_name.[CodeId] = c.[CourseName]
   AND cc_name.[CodeType] = N'CourseName'
LEFT JOIN [dbo].[TrainingInstitute] ti
    ON ti.[TrainingInstituteId] = c.[TrainingInstitueName]
LEFT JOIN [dbo].[CommonCode] cc_country
    ON cc_country.[CodeId] = c.[Country]
   AND cc_country.[CodeType] = N'Country';

GO
