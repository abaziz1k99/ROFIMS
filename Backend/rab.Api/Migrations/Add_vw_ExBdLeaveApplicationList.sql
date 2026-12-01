-- View: vw_ExBdLeaveApplicationList
-- Joins ExBdLeaveApplication with EmployeeInfo, CommonCode (Rank, VisitType),
-- PreviousRABServiceInfo (IsCurrentlyActive=1) for org placement,
-- FamilyInfo (via OPENJSON on FamilyMembersJson [fmid1, fmid2, ...]) for family member names,
-- CommonCode (via OPENJSON on DestinationCountriesJson [countryId1, countryId2, ...]) for country names.

IF OBJECT_ID('dbo.vw_ExBdLeaveApplicationList', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ExBdLeaveApplicationList;
GO

CREATE VIEW dbo.vw_ExBdLeaveApplicationList
AS
SELECT
    a.ExBdLeaveApplicationId,
    a.ApplicationDate,
    a.ApplicantEmployeeId,
    e.ServiceId                              AS ApplicantServiceId,
    e.RABID,
    px.CodeValueEN                          AS ApplicantPrefix,
    e.FullNameEN                            AS ApplicantName,
    rk.CodeValueEN                          AS ApplicantRank,
    -- Org placement: SubSection, Section, SubBranch, Branch, Wing, Unit (reverse, NULLs skipped)
    CONCAT_WS(', ',
        ccSubSection.CodeValueEN,
        ccSection.CodeValueEN,
        ccSubBranch.CodeValueEN,
        ccBranch.CodeValueEN,
        ccWing.CodeValueEN,
        ccUnit.CodeValueEN
    )                                       AS ApplicantPlacement,
    a.VisitTypeId,
    vt.CodeValueEN                          AS VisitTypeName,
    a.DestinationCountriesJson,
    dc.DestinationCountriesDisplay,
    a.FromDate,
    a.ToDate,
    a.TotalDays,
    a.FamilyMembersJson,
    fm.FamilyMembersDisplay,
    a.FilesReferencesJson,
    a.ApplicationStatus,
    COALESCE(a.NoteSheetId, ns.NoteSheetId) AS NoteSheetId,
    a.Remarks,
    a.IsDeleted,
    a.CreatedDate
FROM dbo.ExBdLeaveApplication a
LEFT  JOIN dbo.NoteSheetInfo ns ON ns.ExBdLeaveApplicationId = a.ExBdLeaveApplicationId
INNER JOIN dbo.EmployeeInfo e           ON e.EmployeeID = a.ApplicantEmployeeId
LEFT  JOIN dbo.CommonCode   px          ON px.CodeId    = e.[Prefix]            AND px.CodeType = 'Prefix'
LEFT  JOIN dbo.CommonCode   rk          ON rk.CodeId    = e.[Rank]              AND rk.CodeType = 'Rank'
LEFT  JOIN dbo.CommonCode   vt          ON vt.CodeId    = a.VisitTypeId         AND vt.CodeType = 'VisitType'
-- Active RAB posting (latest active row)
LEFT  JOIN dbo.PreviousRABServiceInfo p ON p.EmployeeID = a.ApplicantEmployeeId AND p.IsCurrentlyActive = 1
LEFT  JOIN dbo.CommonCode ccUnit        ON ccUnit.CodeId       = p.RABUnitCodeId       AND ccUnit.CodeType       = 'RABUnit'
LEFT  JOIN dbo.CommonCode ccWing        ON ccWing.CodeId       = p.RABWingCodeId       AND ccWing.CodeType       = 'RABWing'
LEFT  JOIN dbo.CommonCode ccBranch      ON ccBranch.CodeId     = p.RABBranchCodeId     AND ccBranch.CodeType     = 'RABBranch'
LEFT  JOIN dbo.CommonCode ccSubBranch   ON ccSubBranch.CodeId  = p.RABSubBranchCodeId  AND ccSubBranch.CodeType  = 'RABSubBranch'
LEFT  JOIN dbo.CommonCode ccSection     ON ccSection.CodeId    = p.RABSectionCodeId    AND ccSection.CodeType    = 'RABSection'
LEFT  JOIN dbo.CommonCode ccSubSection  ON ccSubSection.CodeId = p.RABSubSectionCodeId AND ccSubSection.CodeType = 'RABSubSection'
-- Resolve country IDs to names
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueEN, ', ') AS DestinationCountriesDisplay
    FROM OPENJSON(a.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dc
-- Resolve family member FMIDs to names with relation
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueEN, ''), ' - ', fi.NameEN),
        ', '
    ) AS FamilyMembersDisplay
    FROM OPENJSON(a.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = a.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fm;
GO
