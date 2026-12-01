using Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Repositories;

public class ExBdLeaveNoteSheetBodyDataQuery : IExBdLeaveNoteSheetBodyDataQuery
{
    private readonly Entity _db;

    public ExBdLeaveNoteSheetBodyDataQuery(Entity db)
    {
        _db = db;
    }

    public async Task<ExBdLeaveNoteSheetBodyData> GetByApplicationIdAsync(int exBdLeaveApplicationId, CancellationToken cancellationToken = default)
    {
        // The SQL projection below bypasses EF query filters; check its owner first.
        if (!await _db.ExBdLeaveApplication.AsNoTracking().AnyAsync(a => a.ExBdLeaveApplicationId == exBdLeaveApplicationId, cancellationToken))
            return null;
        var sql = @"
SELECT
    app.ExBdLeaveApplicationId,
    app.ApplicantEmployeeId,
    e.FullNameEN                  AS EmpNameEN,
    ISNULL(e.FullNameBN, e.FullNameEN) AS EmpNameBN,
    e.RABID,
    e.ServiceId,
    px.CodeValueEN                AS PrefixEN,
    px.CodeValueBN                AS PrefixBN,

    -- Full unit hierarchy EN (leaf → root, comma-separated, NULLs skipped)
    CONCAT_WS(', ',
        ccSubSection.CodeValueEN,
        ccSection.CodeValueEN,
        ccSubBranch.CodeValueEN,
        ccBranch.CodeValueEN,
        ccWing.CodeValueEN,
        ccUnit.CodeValueEN
    ) AS PlacementEN,

    -- Full unit hierarchy BN (leaf → root, comma-separated, NULLs skipped)
    CONCAT_WS(', ',
        ISNULL(ccSubSection.CodeValueBN, ccSubSection.CodeValueEN),
        ISNULL(ccSection.CodeValueBN, ccSection.CodeValueEN),
        ISNULL(ccSubBranch.CodeValueBN, ccSubBranch.CodeValueEN),
        ISNULL(ccBranch.CodeValueBN, ccBranch.CodeValueEN),
        ISNULL(ccWing.CodeValueBN, ccWing.CodeValueEN),
        ISNULL(ccUnit.CodeValueBN, ccUnit.CodeValueEN)
    ) AS PlacementBN,

    -- Corps title suffix (e.g. Arty) -- EmployeeInfo.Branch holds the Corps CommonCode id
    cc_corps.CodeValueEN                       AS CorpsEN,
    ISNULL(cc_corps.CodeValueBN, cc_corps.CodeValueEN) AS CorpsBN,

    -- Special qualifications title suffix (e.g. psc) -- comma-separated CommonCode ids
    ISNULL(sq.QualNamesEN, '')                 AS SpecialQualificationsEN,
    ISNULL(sq.QualNamesBN, '')                 AS SpecialQualificationsBN,

    ISNULL(vt.CodeValueEN, '')    AS VisitTypeNameEN,
    ISNULL(vt.CodeValueBN, vt.CodeValueEN) AS VisitTypeNameBN,

    ISNULL(dc.CountriesDisplayEN, '')   AS CountriesDisplayEN,
    ISNULL(dcBN.CountriesDisplayBN, '') AS CountriesDisplayBN,

    ISNULL(fm.FamilyMembersDisplayEN, '')   AS FamilyMembersDisplayEN,
    ISNULL(fmBN.FamilyMembersDisplayBN, '') AS FamilyMembersDisplayBN,

    app.FromDate,
    app.ToDate,
    app.TotalDays

FROM dbo.ExBdLeaveApplication app
LEFT JOIN dbo.EmployeeInfo e ON e.EmployeeID = app.ApplicantEmployeeId
LEFT JOIN dbo.CommonCode px ON px.CodeId = e.[Prefix] AND px.CodeType = 'Prefix'
-- Corps (EmployeeInfo.Branch → CommonCode 'Corps')
LEFT JOIN dbo.CommonCode cc_corps ON cc_corps.CodeId = e.[Branch] AND cc_corps.CodeType = 'Corps'
-- Visit type
LEFT JOIN dbo.CommonCode vt ON vt.CodeId = app.VisitTypeId AND vt.CodeType = 'VisitType'
-- Active RAB posting → full hierarchy
LEFT JOIN dbo.PreviousRABServiceInfo p ON p.EmployeeID = app.ApplicantEmployeeId AND p.IsCurrentlyActive = 1
LEFT JOIN dbo.CommonCode ccUnit       ON ccUnit.CodeId       = p.RABUnitCodeId      AND ccUnit.CodeType      = 'RABUnit'
LEFT JOIN dbo.CommonCode ccWing       ON ccWing.CodeId       = p.RABWingCodeId      AND ccWing.CodeType      = 'RABWing'
LEFT JOIN dbo.CommonCode ccBranch     ON ccBranch.CodeId     = p.RABBranchCodeId    AND ccBranch.CodeType    = 'RABBranch'
LEFT JOIN dbo.CommonCode ccSubBranch  ON ccSubBranch.CodeId  = p.RABSubBranchCodeId AND ccSubBranch.CodeType = 'RABSubBranch'
LEFT JOIN dbo.CommonCode ccSection    ON ccSection.CodeId    = p.RABSectionCodeId   AND ccSection.CodeType   = 'RABSection'
LEFT JOIN dbo.CommonCode ccSubSection ON ccSubSection.CodeId = p.RABSubSectionCodeId AND ccSubSection.CodeType = 'RABSubSection'
-- Countries EN
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueEN, ', ') AS CountriesDisplayEN
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dc
-- Countries BN
OUTER APPLY (
    SELECT STRING_AGG(ISNULL(cc.CodeValueBN, cc.CodeValueEN), ', ') AS CountriesDisplayBN
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) dcBN
-- Family members EN
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueEN, rel.CodeValueBN), '-', fi.NameEN),
        ', '
    ) AS FamilyMembersDisplayEN
    FROM OPENJSON(app.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int) AND fi.EmployeeId = app.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fm
-- Family members BN
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueBN, rel.CodeValueEN), '-', ISNULL(fi.NameBN, fi.NameEN)),
        ', '
    ) AS FamilyMembersDisplayBN
    FROM OPENJSON(app.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int) AND fi.EmployeeId = app.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) fmBN
-- Special qualifications (comma-separated CommonCode ids → names)
OUTER APPLY (
    SELECT
        STRING_AGG(cc_sq.CodeValueEN, ', ') AS QualNamesEN,
        STRING_AGG(COALESCE(cc_sq.CodeValueBN, cc_sq.CodeValueEN), ', ') AS QualNamesBN
    FROM STRING_SPLIT(CAST(ISNULL(e.SpecialQualifications, '') AS NVARCHAR(MAX)), ',') AS s
    INNER JOIN dbo.CommonCode cc_sq ON cc_sq.CodeId = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) AND cc_sq.CodeType = 'SpecialQualification'
    WHERE LTRIM(RTRIM(s.value)) <> ''
) sq
WHERE app.ExBdLeaveApplicationId = @AppId
";

        var param = new SqlParameter("@AppId", exBdLeaveApplicationId);
        return await _db.Database
            .SqlQueryRaw<ExBdLeaveNoteSheetBodyData>(sql, param)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
