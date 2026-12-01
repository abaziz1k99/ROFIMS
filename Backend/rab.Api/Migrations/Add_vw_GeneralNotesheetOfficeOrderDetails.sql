-- View: vw_GeneralNotesheetOfficeOrderDetails
-- Joins GeneralNotesheetOfficeOrder with NoteSheetInfo (paragraph data)
-- and base tables (EmployeeInfo, CommonCode, PreviousRABServiceInfo) for approval person details.

IF OBJECT_ID('dbo.vw_GeneralNotesheetOfficeOrderDetails', 'V') IS NOT NULL
    DROP VIEW dbo.vw_GeneralNotesheetOfficeOrderDetails;
GO

CREATE VIEW dbo.vw_GeneralNotesheetOfficeOrderDetails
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
    -- Office order without a note sheet: its own note-sheet style inputs
    oo.[NoteSheetSubjectId],
    oo.[EmployeeTypeIds],
    oo.[ShowMembersTable],
    oo.[OrderFormat],
    oo.[UnitId],
    oo.[WingBattalionId],
    oo.[BranchId],
    oo.[SubBranchId],
    oo.[SectionId],
    oo.[SubSectionId],
    -- Approval fields
    oo.[ApprovalEmployeeId],
    oo.[ApprovalStatus],
    oo.[ApprovalNote],
    oo.[CancelReason],
    oo.[ApprovalDate],
    -- NoteSheet content (for combined preview)
    ns.[MainText]                   AS NsMainText,
    ns.[Note]                       AS NsNote,
    ns.[ParagraphText]              AS NsParagraphText,
    -- Approval person details — frozen snapshot (captured at sign time) wins;
    -- live employee record is the fallback for rows approved before snapshots existed.
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameEN'),        emp.[FullNameEN])      AS ApprovalEmployeeName,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.nameBN'),        emp.[FullNameBN])      AS ApprovalEmployeeNameBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankEN'),        cc_rank.[CodeValueEN]) AS ApprovalEmployeeRank,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.rankBN'),        cc_rank.[CodeValueBN]) AS ApprovalEmployeeRankBN,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentEN'), cc_appt.[CodeValueEN]) AS ApprovalEmployeeAppointment,
    COALESCE(JSON_VALUE(oo.[ApprovalSignatorySnapshot], '$.appointmentBN'), cc_appt.[CodeValueBN]) AS ApprovalEmployeeAppointmentBN,
    psh.[RABUnit]                   AS ApprovalEmployeeRabUnit,
    psh.[RABUnitBN]                 AS ApprovalEmployeeRabUnitBN
FROM [dbo].[GeneralNotesheetOfficeOrder] oo
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = oo.[NoteSheetId]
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
        cu.[CodeValueEN]  AS RABUnit,
        cu.[CodeValueBN]  AS RABUnitBN
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
        AND cu.[CodeType] = N'RABUNIT'
    WHERE p.[EmployeeID] = emp.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh;
GO
