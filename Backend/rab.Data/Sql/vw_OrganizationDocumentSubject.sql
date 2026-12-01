SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_OrganizationDocumentSubject AS
WITH Members AS (
    SELECT CAST('NoteSheetInfo' AS NVARCHAR(80)) AS DocumentType, NoteSheetId AS DocumentId, EmployeeId FROM dbo.NoteSheetReferenceEmployee
    UNION ALL SELECT 'NoteSheetInfo', NoteSheetId, ApplicantEmployeeId FROM dbo.ExBdLeaveApplication WHERE NoteSheetId IS NOT NULL
    UNION ALL SELECT 'NoteSheetInfo', n.NoteSheetId, d.EmployeeId FROM dbo.NoteSheetInfo n
        JOIN dbo.DraftPostingDetail d ON d.DraftPostingMasterId = n.DraftPostingMasterId WHERE n.NoteSheetType = 'NewPosting'
    UNION ALL SELECT 'NoteSheetInfo', n.NoteSheetId, d.EmployeeId FROM dbo.NoteSheetInfo n
        JOIN dbo.DraftInterPostingDetail d ON d.DraftInterPostingMasterId = n.DraftPostingMasterId WHERE n.NoteSheetType = 'InterPosting'
    UNION ALL SELECT 'NoteSheetInfo', n.NoteSheetId, l.ApplicantEmployeeId FROM dbo.NoteSheetInfo n
        JOIN dbo.ExBdLeaveApplication l ON l.ExBdLeaveApplicationId = n.ExBdLeaveApplicationId
    UNION ALL SELECT 'MovementInfo', MovementId, EmployeeId FROM dbo.MovementEmployee
    UNION ALL SELECT 'LeaveApplication', LeaveApplicationId, ApplicantEmployeeId FROM dbo.LeaveApplication
    UNION ALL SELECT 'ExBdLeaveApplication', ExBdLeaveApplicationId, ApplicantEmployeeId FROM dbo.ExBdLeaveApplication
    UNION ALL SELECT 'PostingOrderMaster', PostingOrderMasterId, EmployeeId FROM dbo.PostingOrderDetail
    UNION ALL SELECT 'DraftPostingMaster', DraftPostingMasterId, EmployeeId FROM dbo.DraftPostingDetail
    UNION ALL SELECT 'DraftInterPostingMaster', DraftInterPostingMasterId, EmployeeId FROM dbo.DraftInterPostingDetail
    UNION ALL SELECT 'DraftPostingList', DraftPostingListId, EmployeeId FROM dbo.DraftPostingListMember
    UNION ALL SELECT 'DraftPostingNoteSheet', DraftPostingNoteSheetId, EmployeeId FROM dbo.DraftPostingNoteSheetMember
    UNION ALL SELECT 'GeneralNotesheetOfficeOrder', OfficeOrderId, EmployeeId FROM dbo.GeneralNotesheetOfficeOrderMember
    UNION ALL SELECT 'GeneralNotesheetOfficeOrder', o.Id, m.EmployeeId FROM dbo.GeneralNotesheetOfficeOrder o
        JOIN dbo.NoteSheetReferenceEmployee m ON m.NoteSheetId = o.NoteSheetId
)
SELECT DocumentType, DocumentId, EmployeeId AS SubjectEmployeeId FROM Members
UNION ALL
SELECT 'FileInformation', FileId, EmployeeID FROM dbo.vw_EmployeeDocumentReferences
UNION ALL
SELECT 'FileInformation', a.FileId, l.ApplicantEmployeeId FROM dbo.LeaveApplicationAttachment a
    JOIN dbo.LeaveApplication l ON l.LeaveApplicationId = a.LeaveApplicationId
UNION ALL
SELECT 'FileInformation', COALESCE(j.LowerId, j.UpperId), m.EmployeeId
FROM Members m JOIN dbo.NoteSheetInfo n ON m.DocumentType = 'NoteSheetInfo' AND n.NoteSheetId = m.DocumentId
CROSS APPLY OPENJSON(CASE WHEN ISJSON(n.FilesReferences) = 1 THEN n.FilesReferences ELSE '[]' END)
    WITH (LowerId INT '$.fileId', UpperId INT '$.FileId') j
WHERE COALESCE(j.LowerId, j.UpperId) IS NOT NULL;
GO
