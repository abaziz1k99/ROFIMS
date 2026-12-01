-- View: vw_ExBdLeaveApplicationProgress
-- Shows ExBD Leave applications for a given employee with full progress tracking:
-- Application → NoteSheet (Draft → Initiator → Recommender → FinalApproval) → Office Order → Office Order Approved

IF OBJECT_ID('dbo.vw_ExBdLeaveApplicationProgress', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ExBdLeaveApplicationProgress;
GO

CREATE VIEW dbo.vw_ExBdLeaveApplicationProgress
AS
SELECT
    a.ExBdLeaveApplicationId,
    a.ApplicationDate,
    a.ApplicantEmployeeId,
    a.VisitTypeId,
    vt.CodeValueEN          AS VisitTypeName,
    vt.CodeValueBN          AS VisitTypeNameBN,
    a.DestinationCountriesJson,
    dc.CountriesDisplay,
    dcBN.CountriesDisplayBN,
    a.FromDate,
    a.ToDate,
    a.TotalDays,
    a.FamilyMembersJson,
    fm.FamilyMembersDisplay,
    fmBN.FamilyMembersDisplayBN,
    a.ApplicationStatus,
    a.AvailStatus,
    -- NoteSheet info
    COALESCE(a.NoteSheetId, ns.NoteSheetId) AS NoteSheetId,
    ns.NoteSheetNo,
    ns.CurrentStatus        AS NoteSheetCurrentStatus,
    ns.InitiatorStatus      AS NsInitiatorStatus,
    ns.FinalApprovalStatus  AS NsFinalApprovalStatus,
    -- Office Order info
    oo.Id                   AS OfficeOrderId,
    oo.LetterNo             AS OfficeOrderLetterNo,
    oo.[Status]             AS OfficeOrderStatus,
    oo.ApprovalStatus       AS OfficeOrderApprovalStatus,
    -- Computed progress status
    CASE
        WHEN oo.ApprovalStatus = 'approve'                         THEN 'OfficeOrderApproved'
        WHEN oo.Id IS NOT NULL AND oo.[Status] = 'Draft'           THEN 'OfficeOrderGenerated'
        WHEN ns.FinalApprovalStatus = 'approve'                    THEN 'NoteSheetApproved'
        WHEN ns.CurrentStatus = 'final_approval'                   THEN 'FinalApprovalPending'
        WHEN ns.CurrentStatus = 'recommender'                      THEN 'UnderRecommendation'
        WHEN ns.CurrentStatus = 'initiator'                        THEN 'Submitted'
        WHEN ns.CurrentStatus = 'draft'                            THEN 'NoteSheetDraft'
        WHEN ns.CurrentStatus = 'cancel'                           THEN 'Cancelled'
        ELSE                                                            'ApplicationReceived'
    END                     AS ProgressStatus,
    a.IsDeleted
FROM dbo.ExBdLeaveApplication a
LEFT JOIN dbo.NoteSheetInfo ns
    ON ns.ExBdLeaveApplicationId = a.ExBdLeaveApplicationId
LEFT JOIN dbo.ExBdLeaveOfficeOrder oo
    ON oo.NoteSheetId = ns.NoteSheetId AND oo.IsDeleted = 0
LEFT JOIN dbo.CommonCode vt
    ON vt.CodeId = a.VisitTypeId AND vt.CodeType = 'VisitType'
-- Resolve countries (EN)
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueEN, ', ') AS CountriesDisplay
    FROM OPENJSON(a.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dc
-- Resolve countries (BN)
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueBN, ', ') AS CountriesDisplayBN
    FROM OPENJSON(a.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dcBN
-- Resolve family members (EN)
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueEN, ''), ' - ', fi.NameEN),
        ', '
    ) AS FamilyMembersDisplay
    FROM OPENJSON(a.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = a.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fm
-- Resolve family members (BN)
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueBN, ''), ' - ', ISNULL(fi.NameBN, fi.NameEN)),
        ', '
    ) AS FamilyMembersDisplayBN
    FROM OPENJSON(a.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = a.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fmBN;
GO
