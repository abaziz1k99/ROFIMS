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
