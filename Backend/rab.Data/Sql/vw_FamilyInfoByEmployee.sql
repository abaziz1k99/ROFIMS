-- View: Family Information by Employee
-- Exposes family members for each employee with Ser, Name, Relation, Date of Birth, Occupation, Mobile No.
-- Query by EmployeeID: SELECT * FROM vw_FamilyInfoByEmployee WHERE EmployeeID = @empId
-- Relation and Occupation are decoded from CommonCode (Relationship, Occupation).

CREATE OR ALTER VIEW [dbo].[vw_FamilyInfoByEmployee] AS
SELECT
    f.[EmployeeId]                              AS EmployeeID,
    f.[FMID]                                    AS Ser,
    f.[NameEN]                                  AS Name,
    f.[NameBN]                                  AS NameBN,
    f.[Relation]                                 AS RelationId,
    cc_relation.[CodeValueEN]                   AS Relation,
    cc_relation.[CodeValueBN]                   AS RelationBN,
    f.[DOB]                                     AS DateOfBirth,
    f.[Occupation]                              AS OccupationId,
    cc_occupation.[CodeValueEN]                 AS Occupation,
    cc_occupation.[CodeValueBN]                 AS OccupationBN,
    f.[MobileNo]
FROM [dbo].[FamilyInfo] f
LEFT JOIN [dbo].[CommonCode] cc_relation
    ON cc_relation.[CodeId] = f.[Relation]
   AND cc_relation.[CodeType] = N'Relationship'
LEFT JOIN [dbo].[CommonCode] cc_occupation
    ON cc_occupation.[CodeId] = f.[Occupation]
   AND cc_occupation.[CodeType] = N'Occupation';

GO
