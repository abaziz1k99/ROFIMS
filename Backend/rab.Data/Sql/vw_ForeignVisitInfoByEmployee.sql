-- View: Foreign Visit (official) History by Employee
-- Exposes foreign visit records per employee: Ser, Name of Country, Duration (From, To), Reason for Visiting, Related Documents.
-- Query by EmployeeID: SELECT * FROM vw_ForeignVisitInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_ForeignVisitInfoByEmployee] AS
SELECT
    f.[EmployeeId]                               AS EmployeeID,
    f.[ForeignVisitId]                           AS Ser,
    f.[DestinationCountryId]                     AS CountryId,
    -- Show multiple countries if DestinationCountries JSON exists, else fallback to single country
    CASE
        WHEN f.[DestinationCountries] IS NOT NULL AND f.[DestinationCountries] <> '[]'
        THEN (
            SELECT STRING_AGG(cc2.[CodeValueEN], ', ')
            FROM OPENJSON(f.[DestinationCountries]) j
            INNER JOIN [dbo].[CommonCode] cc2
                ON cc2.[CodeId] = CAST(j.[value] AS INT)
               AND cc2.[CodeType] = N'Country'
        )
        ELSE cc_country.[CodeValueEN]
    END                                          AS NameOfCountry,
    CASE
        WHEN f.[DestinationCountries] IS NOT NULL AND f.[DestinationCountries] <> '[]'
        THEN (
            SELECT STRING_AGG(cc2.[CodeValueBN], ', ')
            FROM OPENJSON(f.[DestinationCountries]) j
            INNER JOIN [dbo].[CommonCode] cc2
                ON cc2.[CodeId] = CAST(j.[value] AS INT)
               AND cc2.[CodeType] = N'Country'
        )
        ELSE cc_country.[CodeValueBN]
    END                                          AS NameOfCountryBN,
    f.[FromDate]                                 AS DurationFrom,
    f.[ToDate]                                   AS DurationTo,
    f.[SubjectId]                                AS ReasonForVisitingId,
    cc_subject.[CodeValueEN]                     AS ReasonForVisiting,
    cc_subject.[CodeValueBN]                     AS ReasonForVisitingBN,
    CASE
        WHEN f.[FilesReferences] IS NULL OR f.[FilesReferences] = '' OR f.[FilesReferences] = '[]'
        THEN NULL
        ELSE f.[FilesReferences]
    END                                          AS RelatedDocuments,
    f.[VisitId]                                  AS VisitId,
    cc_visitType.[CodeValueEN]                   AS VisitType,
    cc_visitType.[CodeValueBN]                   AS VisitTypeBN
FROM [dbo].[ForeignVisitInfo] f
LEFT JOIN [dbo].[CommonCode] cc_country
    ON cc_country.[CodeId] = f.[DestinationCountryId]
   AND cc_country.[CodeType] = N'Country'
LEFT JOIN [dbo].[CommonCode] cc_subject
    ON cc_subject.[CodeId] = f.[SubjectId]
   AND cc_subject.[CodeType] = N'SubjectType'
LEFT JOIN [dbo].[CommonCode] cc_visitType
    ON cc_visitType.[CodeId] = f.[VisitId]
   AND cc_visitType.[CodeType] = N'VisitType';

GO
