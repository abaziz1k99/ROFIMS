-- View: Dynamic Report Present-Status — Per-Member (latest status)
-- Backs the overall "Employee Present-Status Report" where the user picks a
-- present-status type (On Duty / Regular Posting Out / RTU on Discipline Issue /
-- Deceased / Absent / Arrested). Built ON TOP of vw_DynamicReportEmployeeBase so
-- it inherits every employee/service/personal column for free, then INNER JOINs
-- each member's LATEST PresentStatusInfo row (most recent PresentStatusID) and
-- exposes the status type, status date, a consolidated detail/reason, and the
-- member's last RAB unit (for deceased / posted-out members).
--
-- The status-type filter is applied at runtime (RunPresentStatusAsync) so the
-- single view backs every status selection plus an "All Statuses" mode.
--
-- Status selection: an employee has exactly ONE active status at a time
-- (IsActive = 1) — the system deactivates every prior row whenever a new one
-- becomes active (see InsertPresentStatusInfoHandler / PresentStatusActivationJob).
-- This view MUST key off IsActive, NOT "latest by PresentStatusID": a deferred
-- RegularPostingOut row is saved IsActive=0 with the HIGHEST id while it waits
-- for its future activation date, so picking max id would surface a not-yet-
-- active future status and hide the member's real current one.
--
-- Cardinality: ONE ROW PER MEMBER (base is per-employee; the status subquery is
-- de-duplicated with ROW_NUMBER, so the INNER JOIN preserves it).
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportPresentStatus] AS
SELECT
    b.*,
    ps.[PresentStatusType]      AS PresentStatusType,
    ps.[Dated]                  AS PresentStatusDate,
    -- Consolidated reason/detail, whichever the status populated.
    COALESCE(ps.[RTUCause], ps.[AbsentReport], ps.[DeceasedReason],
             ps.[IncidentDetails], ps.[InquiryReport]) AS PresentStatusDetails,

    -- ── Status-type-specific columns (each status populates its own set) ──
    -- Regular Posting Out / RTU: release & reduce dates, destination units.
    ps.[DateOfRelease]          AS DateOfRelease,
    ps.[ReduceFromRABStrength]  AS ReduceFromRABStrength,
    -- RTU destination is now a mother-org unit (MotherOrgTransferredUnitID); legacy
    -- rows that used the RAB-unit FK (TransferredUnitID) still resolve via cc_tu.
    CASE WHEN ps.[PresentStatusType] = 'RTUOnDisciplineIssue'
         THEN COALESCE(mo_tu.[OrgNameEN], cc_tu.[CodeValueEN])
         ELSE cc_tu.[CodeValueEN] END  AS TransferredUnit,          -- RTU destination
    CASE WHEN ps.[PresentStatusType] = 'RTUOnDisciplineIssue'
         THEN COALESCE(mo_tu.[OrgNameBN], cc_tu.[CodeValueBN])
         ELSE cc_tu.[CodeValueBN] END  AS TransferredUnitBN,
    CASE WHEN ps.[PresentStatusType] = 'RegularPostingOut'
         THEN mo_tu.[OrgNameEN] ELSE NULL END  AS MotherOrgTransferredUnit, -- RPO destination (mother-org unit)
    CASE WHEN ps.[PresentStatusType] = 'RegularPostingOut'
         THEN mo_tu.[OrgNameBN] ELSE NULL END  AS MotherOrgTransferredUnitBN,
    -- RTU on Discipline Issue.
    ps.[RTUCause]               AS RTUCause,
    -- Deceased.
    ps.[DeceasedReason]         AS DeceasedReason,
    ps.[DeceasedPlace]          AS DeceasedPlace,
    -- Absent.
    cc_abs.[CodeValueEN]        AS AbsentType,
    cc_abs.[CodeValueBN]        AS AbsentTypeBN,
    ps.[AbsentReport]           AS AbsentReport,
    -- Arrested / general inquiry.
    ps.[IncidentDetails]        AS IncidentDetails,
    ps.[InquiryReport]          AS InquiryReport,

    last_unit.[RABUnit]         AS LastUnit,
    last_unit.[RABUnitBN]       AS LastUnitBN
FROM [dbo].[vw_DynamicReportEmployeeBase] b

-- Active present-status row per employee. Filter to IsActive = 1 (the single
-- current status); ROW_NUMBER is a defensive tiebreaker only, so a stray
-- duplicate-active row can't multiply the member's row count.
INNER JOIN (
    SELECT
        p.[EmployeeID], p.[PresentStatusType], p.[Dated],
        p.[RTUCause], p.[AbsentReport], p.[DeceasedReason], p.[DeceasedPlace],
        p.[IncidentDetails], p.[InquiryReport],
        p.[DateOfRelease], p.[ReduceFromRABStrength],
        p.[TransferredUnitID], p.[MotherOrgTransferredUnitID], p.[AbsentTypeID],
        ROW_NUMBER() OVER (PARTITION BY p.[EmployeeID] ORDER BY p.[PresentStatusID] DESC) AS rn
    FROM [dbo].[PresentStatusInfo] p
    WHERE p.[IsActive] = 1
) ps ON ps.[EmployeeID] = b.[EmployeeID] AND ps.[rn] = 1
LEFT JOIN [dbo].[CommonCode] cc_tu
    ON cc_tu.[CodeId] = ps.[TransferredUnitID]
   AND (cc_tu.[CodeType] = N'RABUNIT' OR cc_tu.[CodeType] = N'RabUnit')
LEFT JOIN [dbo].[MotherOrg] mo_tu
    ON mo_tu.[OrgId] = ps.[MotherOrgTransferredUnitID]
LEFT JOIN [dbo].[CommonCode] cc_abs
    ON cc_abs.[CodeId] = ps.[AbsentTypeID]
   AND cc_abs.[CodeType] = N'AbsentType'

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
