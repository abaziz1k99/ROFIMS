-- View: Dynamic Search Office Management
-- Consolidates NoteSheets, Posting Orders, Leave Applications,
-- Draft Postings, and Draft Inter-Postings into a single flat view
-- with a RecordType discriminator for the dynamic search feature.
CREATE OR ALTER VIEW [dbo].[vw_DynamicSearchOffice] AS

-- NoteSheets
SELECT
    N'NoteSheet'                AS RecordType,
    ns.[NoteSheetId]            AS RecordId,
    ns.[NoteSheetNo]            AS ReferenceNo,
    ns.[NoteSheetDate]          AS RecordDate,
    ns.[NoteSheetType]          AS RecordSubType,
    ns.[Subject],
    ns.[CurrentStatus]          AS [Status],
    ns.[EmployeeId],
    e_ns.[ServiceId],
    e_ns.[RABID],
    e_ns.[FullNameEN]           AS EmployeeName,
    ns.[UnitId],
    cc_unit.[CodeValueEN]       AS UnitName,
    ns.[InitiatorId]            AS CreatedByEmployeeId,
    e_init.[FullNameEN]         AS CreatedByName,
    ns.[CreatedDate]
FROM [dbo].[NoteSheetInfo] ns
LEFT JOIN [dbo].[EmployeeInfo] e_ns    ON e_ns.[EmployeeID]  = ns.[EmployeeId]
LEFT JOIN [dbo].[EmployeeInfo] e_init  ON e_init.[EmployeeID] = ns.[InitiatorId]
LEFT JOIN [dbo].[CommonCode] cc_unit   ON cc_unit.[CodeId]    = ns.[UnitId]
WHERE ns.[IsDeleted] = 0

UNION ALL

-- Posting Orders
SELECT
    N'PostingOrder'             AS RecordType,
    po.[Id]                     AS RecordId,
    po.[PostingOrderNo]         AS ReferenceNo,
    po.[PostingOrderDate]       AS RecordDate,
    po.[PostingType]            AS RecordSubType,
    po.[Subject],
    po.[Status],
    NULL                        AS EmployeeId,
    NULL                        AS ServiceId,
    NULL                        AS RABID,
    NULL                        AS EmployeeName,
    NULL                        AS UnitId,
    NULL                        AS UnitName,
    NULL                        AS CreatedByEmployeeId,
    NULL                        AS CreatedByName,
    po.[CreatedDate]
FROM [dbo].[PostingOrderMaster] po
WHERE po.[IsDeleted] = 0

UNION ALL

-- Leave Applications
SELECT
    N'LeaveApplication'         AS RecordType,
    la.[LeaveApplicationId]     AS RecordId,
    CAST(la.[LeaveApplicationId] AS NVARCHAR(200)) AS ReferenceNo,
    la.[FromDate]               AS RecordDate,
    cc_lt.[CodeValueEN]         AS RecordSubType,
    la.[Remarks]                AS [Subject],
    CASE la.[LeaveApplicationStatusId]
        WHEN 1 THEN N'Draft'
        WHEN 2 THEN N'PendingApproval'
        WHEN 3 THEN N'Approved'
        WHEN 4 THEN N'Declined'
    END                         AS [Status],
    la.[ApplicantEmployeeId]    AS EmployeeId,
    e_la.[ServiceId],
    e_la.[RABID],
    e_la.[FullNameEN]           AS EmployeeName,
    NULL                        AS UnitId,
    NULL                        AS UnitName,
    la.[AppliedByEmployeeId]    AS CreatedByEmployeeId,
    e_applied.[FullNameEN]      AS CreatedByName,
    la.[CreatedDate]
FROM [dbo].[LeaveApplication] la
LEFT JOIN [dbo].[EmployeeInfo] e_la      ON e_la.[EmployeeID]      = la.[ApplicantEmployeeId]
LEFT JOIN [dbo].[EmployeeInfo] e_applied ON e_applied.[EmployeeID] = la.[AppliedByEmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_lt       ON cc_lt.[CodeId]         = la.[LeaveTypeId]

UNION ALL

-- Draft New Postings
SELECT
    N'DraftPosting'             AS RecordType,
    dp.[Id]                     AS RecordId,
    dp.[DraftPostingNo]         AS ReferenceNo,
    dp.[DraftPostingDate]       AS RecordDate,
    N'New'                      AS RecordSubType,
    NULL                        AS [Subject],
    dp.[DraftPostingStatus]     AS [Status],
    NULL                        AS EmployeeId,
    NULL                        AS ServiceId,
    NULL                        AS RABID,
    NULL                        AS EmployeeName,
    NULL                        AS UnitId,
    NULL                        AS UnitName,
    NULL                        AS CreatedByEmployeeId,
    NULL                        AS CreatedByName,
    dp.[CreatedDate]
FROM [dbo].[DraftPostingMaster] dp

UNION ALL

-- Draft Inter-Postings
SELECT
    N'DraftInterPosting'        AS RecordType,
    dip.[Id]                    AS RecordId,
    dip.[DraftInterPostingNo]   AS ReferenceNo,
    dip.[DraftInterPostingDate] AS RecordDate,
    N'Inter'                    AS RecordSubType,
    NULL                        AS [Subject],
    dip.[DraftInterPostingStatus] AS [Status],
    NULL                        AS EmployeeId,
    NULL                        AS ServiceId,
    NULL                        AS RABID,
    NULL                        AS EmployeeName,
    NULL                        AS UnitId,
    NULL                        AS UnitName,
    NULL                        AS CreatedByEmployeeId,
    NULL                        AS CreatedByName,
    dip.[CreatedDate]
FROM [dbo].[DraftInterPostingMaster] dip;
GO
