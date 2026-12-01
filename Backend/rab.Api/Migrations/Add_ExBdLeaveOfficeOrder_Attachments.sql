-- Migration: add [Attachments] to ExBdLeaveOfficeOrder and expose it in vw_ExBdLeaveOfficeOrderDetails.
-- [Attachments] holds a JSON array of { text } — the "সংযুক্ত" list, rendered above the অনুলিপি (Onulipi).
-- Idempotent: safe to run on an existing database.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.ExBdLeaveOfficeOrder') AND name = 'Attachments'
)
BEGIN
    ALTER TABLE [dbo].[ExBdLeaveOfficeOrder] ADD [Attachments] NVARCHAR(MAX) NULL;
END
GO

-- Recreate the details view so it surfaces the new column.
IF OBJECT_ID('dbo.vw_ExBdLeaveOfficeOrderDetails', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ExBdLeaveOfficeOrderDetails;
GO

CREATE VIEW dbo.vw_ExBdLeaveOfficeOrderDetails
AS
SELECT
    oo.[Id],
    oo.[LetterNo],
    oo.[LetterDate],
    oo.[NoteSheetId],
    ns.[NoteSheetNo],
    oo.[Subject],
    oo.[AddressTo],
    oo.[ReferenceNo],
    oo.[Body],
    oo.[Onulipi],
    oo.[Attachments],
    oo.[TextType],
    oo.[FilesReferences],
    oo.[Status],
    oo.[Remarks],
    oo.[CreatedBy],
    oo.[CreatedDate],
    oo.[LastUpdatedBy],
    oo.[Lastupdate],
    oo.[IsDeleted],
    -- Approval fields
    oo.[ApprovalEmployeeId],
    oo.[ApprovalStatus],
    oo.[ApprovalNote],
    oo.[CancelReason],
    oo.[ApprovalDate],
    -- NoteSheet content
    ns.[MainText] AS NsMainText,
    ns.[Note] AS NsNote,
    ns.[ParagraphText] AS NsParagraphText,
    -- ── Application Info (from ExBdLeaveApplication via NoteSheet) ──
    appEmp.[FullNameEN] AS AppEmployeeName,
    appEmp.[FullNameBN] AS AppEmployeeNameBN,
    appEmp.[RABID] AS AppEmployeeRabId,
    appEmp.[ServiceId] AS AppEmployeeServiceId,
    appRk.[CodeValueEN] AS AppEmployeeRank,
    appRk.[CodeValueBN] AS AppEmployeeRankBN,
    appVt.[CodeValueEN] AS AppVisitTypeName,
    appVt.[CodeValueBN] AS AppVisitTypeNameBN,
    app.[FromDate] AS AppFromDate,
    app.[ToDate] AS AppToDate,
    app.[TotalDays] AS AppTotalDays,
    appDc.[CountriesDisplay] AS AppCountriesDisplay,
    appDcBN.[CountriesDisplayBN] AS AppCountriesDisplayBN,
    appFm.[FamilyMembersDisplay] AS AppFamilyMembersDisplay,
    -- Applicant RAB Unit
    appUnit.[RABUnit] AS AppEmployeeRabUnit,
    appUnit.[RABUnitBN] AS AppEmployeeRabUnitBN,
    -- Approval person details — frozen snapshot (captured at sign time) wins;
    -- live employee record is the fallback for rows approved before snapshots existed.
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameEN'),        emp.[FullNameEN])      AS ApprovalEmployeeName,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameBN'),        emp.[FullNameBN])      AS ApprovalEmployeeNameBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankEN'),        cc_rank.[CodeValueEN]) AS ApprovalEmployeeRank,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankBN'),        cc_rank.[CodeValueBN]) AS ApprovalEmployeeRankBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentEN'), cc_appt.[CodeValueEN]) AS ApprovalEmployeeAppointment,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentBN'), cc_appt.[CodeValueBN]) AS ApprovalEmployeeAppointmentBN,
    psh.[RABUnit] AS ApprovalEmployeeRabUnit,
    psh.[RABUnitBN] AS ApprovalEmployeeRabUnitBN,
    pi_appr.[Email] AS ApprovalEmployeeEmail
FROM [dbo].[ExBdLeaveOfficeOrder] oo
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = oo.[NoteSheetId]
-- ── ExBdLeaveApplication + related lookups ──
LEFT JOIN [dbo].[ExBdLeaveApplication] app
    ON app.[ExBdLeaveApplicationId] = ns.[ExBdLeaveApplicationId]
LEFT JOIN [dbo].[EmployeeInfo] appEmp
    ON appEmp.[EmployeeID] = app.[ApplicantEmployeeId]
LEFT JOIN [dbo].[CommonCode] appRk
    ON appRk.[CodeId] = appEmp.[Rank] AND appRk.[CodeType] = N'Rank'
LEFT JOIN [dbo].[CommonCode] appVt
    ON appVt.[CodeId] = app.[VisitTypeId] AND appVt.[CodeType] = N'VisitType'
-- Resolve destination countries (EN)
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueEN, ', ') AS CountriesDisplay
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) appDc
-- Resolve destination countries (BN)
OUTER APPLY (
    SELECT STRING_AGG(cc.CodeValueBN, ', ') AS CountriesDisplayBN
    FROM OPENJSON(app.DestinationCountriesJson) j
    INNER JOIN dbo.CommonCode cc ON cc.CodeId = CAST(j.[value] AS int) AND cc.CodeType = 'Country'
) appDcBN
-- Resolve family members
OUTER APPLY (
    SELECT STRING_AGG(
        CONCAT(ISNULL(rel.CodeValueEN, ''), ' - ', fi.NameEN),
        ', '
    ) AS FamilyMembersDisplay
    FROM OPENJSON(app.FamilyMembersJson) j
    INNER JOIN dbo.FamilyInfo fi ON fi.FMID = CAST(j.[value] AS int)
                                 AND fi.EmployeeId = app.ApplicantEmployeeId
    LEFT  JOIN dbo.CommonCode rel ON rel.CodeId = fi.[Relation] AND rel.CodeType = 'Relationship'
) appFm
-- ── Applicant's current RAB unit ──
OUTER APPLY (
    SELECT TOP (1)
        cu.[CodeValueEN] AS RABUnit,
        cu.[CodeValueBN] AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
        AND cu.[CodeType] = N'RABUNIT'
    WHERE p.[EmployeeID] = app.[ApplicantEmployeeId]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) appUnit
-- ── Approval person details ──
LEFT JOIN [dbo].[EmployeeInfo] emp
    ON emp.[EmployeeID] = oo.[ApprovalEmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = emp.[Rank]
    AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_appt
    ON cc_appt.[CodeId] = emp.[Appointment]
    AND cc_appt.[CodeType] = N'AppointmentCategory'
OUTER APPLY (
    SELECT TOP (1)
        cu.[CodeValueEN] AS RABUnit,
        cu.[CodeValueBN] AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
        AND cu.[CodeType] = N'RABUNIT'
    WHERE p.[EmployeeID] = emp.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh
LEFT JOIN [dbo].[PersonalInfo] pi_appr
    ON pi_appr.[EmployeeID] = oo.[ApprovalEmployeeId];
GO
