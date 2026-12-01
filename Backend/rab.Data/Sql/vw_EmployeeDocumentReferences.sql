-- View: Employee Document References
-- Aggregates FilesReferences JSON from all employee-related tables into one row per file.
-- JSON format: [{"FileId":2,"fileName":"Abdul_Aziz_CV.pdf"}]
-- Files are stored under FileStorage:FilePath (e.g. C:\RFiles); download via FileInformation/Download/{id}.
-- Query by EmployeeID: SELECT * FROM vw_EmployeeDocumentReferences WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_EmployeeDocumentReferences]
AS
SELECT p.[EmployeeID], N'PersonalInfo' AS SourceTable, j.[FileId], j.[fileName]
FROM [dbo].[PersonalInfo] p
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(p.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE p.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(p.[FilesReferences])) <> N'' AND LTRIM(RTRIM(p.[FilesReferences])) <> N'[]'

UNION ALL
SELECT e.[EmployeeID], N'EmployeeInfo', j.[FileId], j.[fileName]
FROM [dbo].[EmployeeInfo] e
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(e.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE e.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(e.[FilesReferences])) <> N'' AND LTRIM(RTRIM(e.[FilesReferences])) <> N'[]'

UNION ALL
SELECT pr.[EmployeeID], N'PreviousRABServiceInfo', j.[FileId], j.[fileName]
FROM [dbo].[PreviousRABServiceInfo] pr
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(pr.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE pr.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(pr.[FilesReferences])) <> N'' AND LTRIM(RTRIM(pr.[FilesReferences])) <> N'[]'

UNION ALL
SELECT p.[EmployeeID], N'PromotionInfo', j.[FileId], j.[fileName]
FROM [dbo].[PromotionInfo] p
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(p.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE p.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(p.[FilesReferences])) <> N'' AND LTRIM(RTRIM(p.[FilesReferences])) <> N'[]'

UNION ALL
SELECT r.[EmployeeId] AS EmployeeID, N'RankConfirmationInfo', j.[FileId], j.[fileName]
FROM [dbo].[RankConfirmationInfo] r
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(r.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE r.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(r.[FilesReferences])) <> N'' AND LTRIM(RTRIM(r.[FilesReferences])) <> N'[]'

UNION ALL
SELECT b.[EmployeeId] AS EmployeeID, N'BankAccInfo', j.[FileId], j.[fileName]
FROM [dbo].[BankAccInfo] b
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(b.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE b.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(b.[FilesReferences])) <> N'' AND LTRIM(RTRIM(b.[FilesReferences])) <> N'[]'

UNION ALL
SELECT c.[EmployeeId] AS EmployeeID, N'CourseInfo', j.[FileId], j.[fileName]
FROM [dbo].[CourseInfo] c
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(c.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE c.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(c.[FilesReferences])) <> N'' AND LTRIM(RTRIM(c.[FilesReferences])) <> N'[]'

UNION ALL
SELECT d.[EmployeeId] AS EmployeeID, N'DisciplineInfo', j.[FileId], j.[fileName]
FROM [dbo].[DisciplineInfo] d
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(d.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE d.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(d.[FilesReferences])) <> N'' AND LTRIM(RTRIM(d.[FilesReferences])) <> N'[]'

UNION ALL
SELECT e.[EmployeeId] AS EmployeeID, N'EducationInfo', j.[FileId], j.[fileName]
FROM [dbo].[EducationInfo] e
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(e.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE e.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(e.[FilesReferences])) <> N'' AND LTRIM(RTRIM(e.[FilesReferences])) <> N'[]'

UNION ALL
SELECT f.[EmployeeId] AS EmployeeID, N'ForeignVisitInfo', j.[FileId], j.[fileName]
FROM [dbo].[ForeignVisitInfo] f
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(f.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE f.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(f.[FilesReferences])) <> N'' AND LTRIM(RTRIM(f.[FilesReferences])) <> N'[]'

UNION ALL
SELECT m.[EmployeeId] AS EmployeeID, N'MedicalInfo', j.[FileId], j.[fileName]
FROM [dbo].[MedicalInfo] m
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(m.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE m.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(m.[FilesReferences])) <> N'' AND LTRIM(RTRIM(m.[FilesReferences])) <> N'[]'

UNION ALL
SELECT mo.[EmployeeID], N'MOServHistory', j.[FileId], j.[fileName]
FROM [dbo].[MOServHistory] mo
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(mo.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE mo.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(mo.[FilesReferences])) <> N'' AND LTRIM(RTRIM(mo.[FilesReferences])) <> N'[]'

UNION ALL
SELECT n.[EmployeeID], N'NomineeInfo', j.[FileId], j.[fileName]
FROM [dbo].[NomineeInfo] n
CROSS APPLY OPENJSON(NULLIF(LTRIM(RTRIM(n.[FilesReferences])), N'')) WITH (FileId int '$.FileId', fileName nvarchar(500) '$.fileName') j
WHERE n.[FilesReferences] IS NOT NULL AND LTRIM(RTRIM(n.[FilesReferences])) <> N'' AND LTRIM(RTRIM(n.[FilesReferences])) <> N'[]';

GO
