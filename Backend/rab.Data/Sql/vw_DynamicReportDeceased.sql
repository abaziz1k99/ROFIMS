-- View: Dynamic Report Deceased — Per-Deceased-Member
-- Deceased-cardinality counterpart to vw_DynamicReportEmployeeBase. Built
-- ON TOP of that view so it inherits every employee/service/personal column
-- (and their bilingual side-joins) for free, then:
--   1. INNER JOINs the member's active 'Deceased' PresentStatusInfo row, so
--      the view ITSELF is the "only deceased members" filter — no runtime
--      criterion needed (mirrors how vw_ReportDeceased bakes the filter in).
--   2. Adds the three deceased-specific columns the Death Member report needs:
--        DateOfDeath     = PresentStatusInfo.Dated of the active Deceased row.
--        DeceasedReason  = PresentStatusInfo.DeceasedReason of the same row.
--        LastUnit/BN     = most recent PreviousRABServiceInfo's RAB Unit
--                          (regardless of IsCurrentlyActive — a deceased
--                          member's placement is usually closed out, so we
--                          can't rely on IsCurrentlyActive = 1).
--
-- Cardinality: ONE ROW PER DECEASED MEMBER. vw_DynamicReportEmployeeBase is
-- already one-row-per-employee (no address fan-out), and the deceased
-- present-status subquery is de-duplicated with ROW_NUMBER, so the INNER JOIN
-- preserves that cardinality.
--
-- NOTE: vw_DynamicReportEmployeeBase carries ALL employees (its
-- vw_ServingMemberFilter base has no status WHERE clause — "serving" there
-- means "exposes the filter fields", not a status filter), so deceased
-- members are present in it and the INNER JOIN below resolves correctly.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportDeceased] AS
SELECT
    b.*,
    ps.[Dated]                  AS DateOfDeath,
    ps.[DeceasedReason]         AS DeceasedReason,
    last_unit.[RABUnit]         AS LastUnit,
    last_unit.[RABUnitBN]       AS LastUnitBN
FROM [dbo].[vw_DynamicReportEmployeeBase] b

-- Latest 'Deceased' present status row per employee (one expected, but guard
-- with ROW_NUMBER so a stray duplicate can't fan the row out).
INNER JOIN (
    SELECT
        p.[EmployeeID], p.[Dated], p.[DeceasedReason],
        ROW_NUMBER() OVER (PARTITION BY p.[EmployeeID] ORDER BY p.[PresentStatusID] DESC) AS rn
    FROM [dbo].[PresentStatusInfo] p
    WHERE p.[PresentStatusType] = N'Deceased'
) ps ON ps.[EmployeeID] = b.[EmployeeID] AND ps.[rn] = 1

-- Most recent PreviousRABServiceInfo for the Last Bn/Wg display.
OUTER APPLY (
    SELECT TOP (1) cu.[CodeValueEN] AS RABUnit, cu.[CodeValueBN] AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
       AND (cu.[CodeType] = N'RABUNIT' OR cu.[CodeType] = N'RabUnit')
    WHERE p.[EmployeeID] = b.[EmployeeID]
    ORDER BY p.[PreviousRABServiceID] DESC
) last_unit;
GO
