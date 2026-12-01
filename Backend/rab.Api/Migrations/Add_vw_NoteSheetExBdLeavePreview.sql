-- View: vw_NoteSheetExBdLeavePreview
-- Combines NoteSheetInfo + ExBdLeaveApplication + Employee data for the ExBD Leave notesheet preview.
-- Provides all data needed in a single query instead of multiple API calls.

IF OBJECT_ID('dbo.vw_NoteSheetExBdLeavePreview', 'V') IS NOT NULL
    DROP VIEW dbo.vw_NoteSheetExBdLeavePreview;
GO

CREATE VIEW dbo.vw_NoteSheetExBdLeavePreview
AS
SELECT
    -- ── NoteSheetInfo ──────────────────────────────────────────────
    ns.NoteSheetId,
    ns.NoteSheetType,
    ns.NoteSheetNo,
    ns.NoteSheetDate,
    ns.ReferenceNumber,
    ns.Subject,
    ns.MainText,
    ns.Note,
    ns.ParagraphText,
    ns.TextType,
    ns.FilesReferences,
    ns.IsSecret,
    ns.NoteSheetOperationType,
    ns.EmployeeId,
    ns.PreparedByEmployeeId,
    ns.UnitId,
    ns.WingBattalionId,
    ns.BranchId,
    ns.SubBranchId,
    ns.SectionId,
    ns.SubSectionId,
    ns.ExBdLeaveSubjectId,
    ns.ExBdLeaveApplicationId,
    ns.InitiatorId,
    ns.InitiatorStatus,
    ns.InitiatorApproveRemark,
    ns.InitiatorCancelRemark,
    ns.InitiatorApprovedDate,
    ns.RecommendersJson,
    ns.FinalApprovalId,
    ns.FinalApprovalStatus,
    ns.FinalApprovalRemark,
    ns.FinalApprovalCancelRemark,
    ns.FinalApprovalApprovedDate,
    ns.CurrentStatus,
    ns.IsCurrentlyBacked,
    ns.LastBackRemark,
    ns.CreatedBy,
    ns.CreatedDate,
    ns.IsDeleted,

    -- ── ExBdLeaveApplication ──────────────────────────────────────
    app.ApplicationDate           AS AppApplicationDate,
    app.ApplicantEmployeeId       AS AppApplicantEmployeeId,
    app.VisitTypeId               AS AppVisitTypeId,
    vt.CodeValueEN                AS AppVisitTypeName,
    vt.CodeValueBN                AS AppVisitTypeNameBN,
    app.DestinationCountriesJson  AS AppDestinationCountriesJson,
    app.FromDate                  AS AppFromDate,
    app.ToDate                    AS AppToDate,
    app.TotalDays                 AS AppTotalDays,
    app.FamilyMembersJson         AS AppFamilyMembersJson,
    app.FilesReferencesJson       AS AppFilesReferencesJson,
    app.ApplicationStatus         AS AppApplicationStatus,

    -- Resolved country names (comma-separated)
    dc.CountriesDisplay           AS AppCountriesDisplay,
    dcBN.CountriesDisplayBN       AS AppCountriesDisplayBN,

    -- Resolved family members (relation-name format, comma-separated)
    fm.FamilyMembersDisplay       AS AppFamilyMembersDisplay,
    fmBN.FamilyMembersDisplayBN   AS AppFamilyMembersDisplayBN,

    -- ── Employee Info (applicant) ─────────────────────────────────
    e.ServiceId                   AS EmpServiceId,
    e.RABID                       AS EmpRABID,
    e.FullNameEN                  AS EmpNameEN,
    e.FullNameBN                  AS EmpNameBN,
    px.CodeValueEN                AS EmpPrefix,
    px.CodeValueBN                AS EmpPrefixBN,
    rk.CodeValueEN                AS EmpRank,
    rk.CodeValueBN                AS EmpRankBN,

    -- RAB Unit from active posting
    ccUnit.CodeValueEN            AS EmpRABUnit,
    ccUnit.CodeValueBN            AS EmpRABUnitBN,
    ccWing.CodeValueEN            AS EmpWingName,
    ccWing.CodeValueBN            AS EmpWingNameBN

FROM dbo.NoteSheetInfo ns
INNER JOIN dbo.ExBdLeaveApplication app ON app.ExBdLeaveApplicationId = ns.ExBdLeaveApplicationId
LEFT JOIN dbo.EmployeeInfo e           ON e.EmployeeID = ns.EmployeeId
LEFT JOIN dbo.CommonCode px            ON px.CodeId = e.[Prefix]     AND px.CodeType = 'Prefix'
LEFT JOIN dbo.CommonCode rk            ON rk.CodeId = e.[Rank]       AND rk.CodeType = 'Rank'
-- Visit type name
LEFT JOIN dbo.CommonCode vt            ON vt.CodeId = app.VisitTypeId AND vt.CodeType = 'VisitType'
-- Active RAB posting
LEFT JOIN dbo.PreviousRABServiceInfo p ON p.EmployeeID = ns.EmployeeId AND p.IsCurrentlyActive = 1
LEFT JOIN dbo.CommonCode ccUnit        ON ccUnit.CodeId = p.RABUnitCodeId   AND ccUnit.CodeType = 'RABUnit'
LEFT JOIN dbo.CommonCode ccWing        ON ccWing.CodeId = p.RABWingCodeId   AND ccWing.CodeType = 'RABWing'
-- Resolve destination countries (EN) — JSON is a simple array: [1, 2, 3]
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueEN, ', ') AS CountriesDisplay
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dc
-- Resolve destination countries (BN)
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueBN, ', ') AS CountriesDisplayBN
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dcBN
-- Resolve family members (EN): relation-name
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueEN, rel.CodeValueBN), '-', fi.NameEN),
        ', '
    ) AS FamilyMembersDisplay
    FROM OPENJSON(app.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = app.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fm
-- Resolve family members (BN): relation-name
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueBN, rel.CodeValueEN), '-', ISNULL(fi.NameBN, fi.NameEN)),
        ', '
    ) AS FamilyMembersDisplayBN
    FROM OPENJSON(app.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = app.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fmBN
WHERE ns.NoteSheetType = 'ExBDLeave';
GO
