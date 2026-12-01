-- Organization Scope: combined deployment script
-- Run against the intended ROFIMS database in SSMS or sqlcmd.
-- Requires the existing ROFIMS workflow tables and vw_EmployeeDocumentReferences.
-- Apply before deploying the Organization Scope API changes.
-- Existing users retain All organizations; this script does not seed access grants.
-- GO batch separators must be supported by the execution tool.

-- 1. Source: IdentityUserOrganizationAccess.sql
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.IdentityUserOrganizationAccess', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IdentityUserOrganizationAccess (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IdentityUserOrganizationAccess PRIMARY KEY,
        IdentityUserId NVARCHAR(450) NOT NULL,
        OrganizationId INT NOT NULL,
        InsertBy NVARCHAR(100) NULL,
        UpdateBy NVARCHAR(100) NULL,
        DateAdded DATETIMEOFFSET NOT NULL,
        DateUpdate DATETIMEOFFSET NOT NULL,
        CONSTRAINT FK_IUOA_User FOREIGN KEY (IdentityUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT FK_IUOA_Organization FOREIGN KEY (OrganizationId) REFERENCES dbo.MotherOrg(OrgId),
        CONSTRAINT UX_IUOA_User_Organization UNIQUE (IdentityUserId, OrganizationId)
    );
END;
GO

-- 2. Source: vw_OrganizationDocumentSubject.sql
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

-- 3. Source: sp_ReportPresentStatusByMotherOrg.sql
/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_ReportPresentStatusByMotherOrg
    Desc:   Monthly pivot: every (Month × MotherOrg) combination guaranteed
            via CROSS JOIN of generated month series × top-level mother orgs.
            When no employees match, EmpCount = 0.
            Params: @FromDate, @ToDate define the month range;
                    @PostingStatus and @PresentStatusType are optional filters.
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE dbo.sp_ReportPresentStatusByMotherOrg
    @FromDate       DATE,
    @ToDate         DATE,
    @PostingStatus  NVARCHAR(200)  = NULL,
    @PresentStatusType NVARCHAR(200) = NULL,
    @OrganizationIds NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    /* ── 1. Generate month series from @FromDate to @ToDate ──────────── */
    ;WITH MonthSeries AS (
        SELECT DATEFROMPARTS(YEAR(@FromDate), MONTH(@FromDate), 1) AS MonthStart
        UNION ALL
        SELECT DATEADD(MONTH, 1, MonthStart)
        FROM   MonthSeries
        WHERE  DATEADD(MONTH, 1, MonthStart) <= DATEFROMPARTS(YEAR(@ToDate), MONTH(@ToDate), 1)
    )

    /* ── 2. CROSS JOIN months × all top-level mother orgs ────────────── */
    SELECT
        ms.MonthStart,
        MONTH(ms.MonthStart)              AS MonthNumber,
        YEAR(ms.MonthStart)               AS DatedYear,
        mo.OrgId                          AS MotherOrgId,
        mo.OrgNameEN                      AS MotherOrgNameEN,
        mo.OrgNameBN                      AS MotherOrgNameBN,
        ISNULL(mo.SortOrder, 0)           AS MotherOrgSortOrder,
        ISNULL(agg.EmpCount, 0)           AS EmpCount

    FROM MonthSeries ms

    CROSS JOIN
        (SELECT OrgId, OrgNameEN, OrgNameBN, SortOrder
         FROM   dbo.MotherOrg
         WHERE ParentOrg IS NULL
           AND (@OrganizationIds IS NULL OR OrgId IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT(@OrganizationIds, ',')))) mo

    LEFT JOIN
        /* Actual employee counts grouped by month × resolved top-level org */
        (SELECT
             DATEFROMPARTS(YEAR(ps.Dated), MONTH(ps.Dated), 1) AS MonthStart,
             COALESCE(mo_parent.OrgId, mo_unit.OrgId)          AS TopOrgId,
             COUNT(*)                                           AS EmpCount
         FROM dbo.PresentStatusInfo  ps
         INNER JOIN dbo.EmployeeInfo e         ON e.EmployeeID  = ps.EmployeeID
         LEFT  JOIN dbo.MotherOrg    mo_unit   ON mo_unit.OrgId = e.LastMotherUnit
         LEFT  JOIN dbo.MotherOrg    mo_parent ON mo_unit.ParentOrg IS NOT NULL
                                               AND mo_parent.OrgId = mo_unit.ParentOrg
         WHERE ps.IsActive = 1
           AND (@OrganizationIds IS NULL OR COALESCE(mo_parent.OrgId, mo_unit.OrgId)
                IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT(@OrganizationIds, ',')))
           AND ps.Dated >= @FromDate
           AND ps.Dated <= @ToDate
           AND (@PostingStatus IS NULL
                OR e.PostingStatus = @PostingStatus
                OR (@PostingStatus = 'Supernumerary'
                    AND e.PostingStatus IN ('Supernumerary', 'Pending', 'PendingForJoining')))
           AND (@PresentStatusType IS NULL OR ps.PresentStatusType = @PresentStatusType)
         GROUP BY DATEFROMPARTS(YEAR(ps.Dated), MONTH(ps.Dated), 1),
                  COALESCE(mo_parent.OrgId, mo_unit.OrgId)
        ) agg ON agg.MonthStart = ms.MonthStart
             AND agg.TopOrgId   = mo.OrgId

    ORDER BY ms.MonthStart, mo.SortOrder

    OPTION (MAXRECURSION 120);  -- supports up to 10 years of months
END;
GO

-- 4. Source: sp_ReportPresentStatusUnitWise.sql
/*  ─────────────────────────────────────────────────────────────────────────
    Stored Procedure: sp_ReportPresentStatusUnitWise
    Desc:   Monthly pivot: every (Row × Month) combination guaranteed
            via CROSS JOIN of generated month series × the row set.
            When no employees match, EmpCount = 0.
            Rows depend on @RabUnitId:
              @RabUnitId IS NULL  -> Battalions (CommonCode, CodeType='RabUnit'),
                                     counts bucketed by employee's RABUnitCodeId.
              @RabUnitId provided  -> that unit's Wings (CommonCode CodeType='RabWing'
                                     where ParentCodeId = @RabUnitId), counts limited to
                                     members of that battalion and bucketed by RABWingCodeId.
            PresentStatusType filter via @PresentStatusType param (NULL = all).
            Employee's current unit/wing from PreviousRABServiceInfo (IsCurrentlyActive=1).
    ───────────────────────────────────────────────────────────────────────── */

CREATE OR ALTER PROCEDURE dbo.sp_ReportPresentStatusUnitWise
    @FromDate            DATE,
    @ToDate              DATE,
    @PostingStatus       NVARCHAR(200)  = NULL,
    @PresentStatusType   NVARCHAR(200)  = NULL,
    @RabUnitId           INT            = NULL,
    @OrganizationIds     NVARCHAR(MAX)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    /* ── 1. Generate month series from @FromDate to @ToDate ──────────── */
    ;WITH MonthSeries AS (
        SELECT DATEFROMPARTS(YEAR(@FromDate), MONTH(@FromDate), 1) AS MonthStart
        UNION ALL
        SELECT DATEADD(MONTH, 1, MonthStart)
        FROM   MonthSeries
        WHERE  DATEADD(MONTH, 1, MonthStart) <= DATEFROMPARTS(YEAR(@ToDate), MONTH(@ToDate), 1)
    )

    /* ── 2. All display units: Wings + Battalions from CommonCode ────── */
    , AllUnits AS (
        -- Default (no unit selected): list battalions (RabUnit) only — no wings.
        SELECT CodeId        AS UnitId,
               CodeValueEN   AS UnitNameEN,
               CodeValueBN   AS UnitNameBN,
               ISNULL(SortOrder, 0)  AS UnitSortOrder,
               N'Unit'       AS UnitType
        FROM   dbo.CommonCode
        WHERE  CodeType = N'RabUnit' AND Status = 1
          AND  @RabUnitId IS NULL

        UNION ALL

        -- A specific unit is selected: list that unit's wings (RabWing children).
        SELECT CodeId,
               CodeValueEN,
               CodeValueBN,
               ISNULL(SortOrder, 0),
               N'Wing'
        FROM   dbo.CommonCode
        WHERE  CodeType = N'RabWing' AND Status = 1
          AND  @RabUnitId IS NOT NULL
          AND  ParentCodeId = @RabUnitId
    )

    /* ── 3. Actual RTU employee counts grouped by display unit × month ─ */
    , Counts AS (
        SELECT
            DATEFROMPARTS(YEAR(ps.Dated), MONTH(ps.Dated), 1) AS MonthStart,
            -- Default: bucket by battalion. Unit selected: bucket by wing.
            CASE WHEN @RabUnitId IS NULL THEN prs.RABUnitCodeId ELSE prs.RABWingCodeId END AS DisplayUnitId,
            COUNT(*)                                           AS EmpCount
        FROM dbo.PresentStatusInfo ps
        INNER JOIN dbo.EmployeeInfo e ON e.EmployeeID = ps.EmployeeID
        OUTER APPLY (
            SELECT TOP 1 RABUnitCodeId, RABWingCodeId
            FROM   dbo.PreviousRABServiceInfo
            WHERE  EmployeeID = e.EmployeeID
              AND  IsCurrentlyActive = 1
            ORDER BY PreviousRABServiceID DESC
        ) prs
        WHERE ps.IsActive = 1
          AND (@OrganizationIds IS NULL OR EXISTS (
              SELECT 1 FROM dbo.MotherOrg mo WHERE mo.OrgId = e.LastMotherUnit
              AND COALESCE(mo.ParentOrg, mo.OrgId) IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT(@OrganizationIds, ','))))
          AND (@PresentStatusType IS NULL OR ps.PresentStatusType = @PresentStatusType)
          AND ps.Dated >= @FromDate
          AND ps.Dated <= @ToDate
          AND (@PostingStatus IS NULL
               OR e.PostingStatus = @PostingStatus
               OR (@PostingStatus = N'Supernumerary'
                   AND e.PostingStatus IN (N'Supernumerary', N'Pending', N'PendingForJoining')))
          AND (@RabUnitId IS NULL OR prs.RABUnitCodeId = @RabUnitId)
        GROUP BY DATEFROMPARTS(YEAR(ps.Dated), MONTH(ps.Dated), 1),
                 CASE WHEN @RabUnitId IS NULL THEN prs.RABUnitCodeId ELSE prs.RABWingCodeId END
    )

    /* ── 4. CROSS JOIN + LEFT JOIN for complete grid ─────────────────── */
    SELECT
        ms.MonthStart,
        MONTH(ms.MonthStart)              AS MonthNumber,
        YEAR(ms.MonthStart)               AS DatedYear,
        au.UnitId,
        au.UnitNameEN,
        au.UnitNameBN,
        au.UnitSortOrder,
        au.UnitType,
        ISNULL(c.EmpCount, 0)            AS EmpCount

    FROM MonthSeries ms

    CROSS JOIN AllUnits au

    LEFT JOIN Counts c
        ON c.MonthStart     = ms.MonthStart
       AND c.DisplayUnitId  = au.UnitId

    ORDER BY au.UnitSortOrder, au.UnitId, ms.MonthStart

    OPTION (MAXRECURSION 120);  -- supports up to 10 years of months
END;
GO

