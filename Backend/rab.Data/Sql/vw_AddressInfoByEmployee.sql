-- View: Address Information by Employee
-- Exposes address records per employee with display names from CommonCode where applicable.
-- Query by EmployeeID: SELECT * FROM vw_AddressInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_AddressInfoByEmployee] AS
SELECT
    a.[EmployeeID]                                 AS EmployeeID,
    a.[AddressId]                                  AS Ser,
    a.[LocationType]                               AS LocationType,
    a.[LocationCode]                               AS LocationCode,
    a.[PostCode]                                   AS PostCode,
    a.[AddressAreaEN]                              AS AddressAreaEN,
    a.[AddressAreaBN]                              AS AddressAreaBN,
    a.[DivisionType]                               AS DivisionTypeId,
    cc_div.[CodeValueEN]                           AS Division,
    cc_div.[CodeValueBN]                           AS DivisionBN,
    a.[DistrictType]                               AS DistrictTypeId,
    cc_dist.[CodeValueEN]                          AS District,
    cc_dist.[CodeValueBN]                          AS DistrictBN,
    a.[ThanaType]                                   AS ThanTypeId,
    cc_thana.[CodeValueEN]                         AS Thana,
    cc_thana.[CodeValueBN]                         AS ThanaBN,
    a.[PostOfficeType]                             AS PostOfficeTypeId,
    cc_po.[CodeValueEN]                            AS PostOffice,
    cc_po.[CodeValueBN]                            AS PostOfficeBN,
    a.[HouseRoad]                                  AS HouseRoad,
    a.[Active]                                     AS Active
FROM [dbo].[AddressInfo] a
LEFT JOIN [dbo].[CommonCode] cc_div
    ON cc_div.[CodeId] = a.[DivisionType]
   AND cc_div.[CodeType] = N'Division'
LEFT JOIN [dbo].[CommonCode] cc_dist
    ON cc_dist.[CodeId] = a.[DistrictType]
   AND cc_dist.[CodeType] = N'District'
LEFT JOIN [dbo].[CommonCode] cc_thana
    ON cc_thana.[CodeId] = a.[ThanaType]
   AND cc_thana.[CodeType] IN (N'Thana', N'Upazila')
LEFT JOIN [dbo].[CommonCode] cc_po
    ON cc_po.[CodeId] = a.[PostOfficeType]
   AND cc_po.[CodeType] = N'PostOffice';

GO
