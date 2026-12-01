IF OBJECT_ID('dbo.vw_ExBdLeaveClearanceDetails', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ExBdLeaveClearanceDetails;
GO

CREATE VIEW dbo.vw_ExBdLeaveClearanceDetails
AS
SELECT
    cl.[Id],
    cl.[LetterNo],
    cl.[LetterDate],
    cl.[NoteSheetId],
    ns.[NoteSheetNo],
    cl.[Subject],
    cl.[AddressTo],
    cl.[ReferenceNo],
    cl.[Body],
    cl.[Onulipi],
    cl.[Attachments],
    cl.[TextType],
    cl.[FilesReferences],
    cl.[Status],
    cl.[Remarks],
    cl.[CreatedBy],
    cl.[CreatedDate],
    cl.[LastUpdatedBy],
    cl.[Lastupdate],
    cl.[IsDeleted],
    cl.[ApprovalEmployeeId],
    cl.[ApprovalStatus],
    cl.[ApprovalNote],
    cl.[CancelReason],
    cl.[ApprovalDate],
    -- Approval person — frozen snapshot (at sign time) wins; live is the fallback for pre-snapshot rows.
    COALESCE(JSON_VALUE(cl.[ApprovalSignatorySnapshot], '$.nameEN'),        emp.[FullNameEN])      AS ApprovalEmployeeName,
    COALESCE(JSON_VALUE(cl.[ApprovalSignatorySnapshot], '$.rankEN'),        cc_rank.[CodeValueEN]) AS ApprovalEmployeeRank,
    COALESCE(JSON_VALUE(cl.[ApprovalSignatorySnapshot], '$.appointmentEN'), cc_appt.[CodeValueEN]) AS ApprovalEmployeeAppointment,
    psh.[RABUnit] AS ApprovalEmployeeRabUnit
FROM [dbo].[ExBdLeaveClearance] cl
LEFT JOIN [dbo].[NoteSheetInfo] ns
    ON ns.[NoteSheetId] = cl.[NoteSheetId]
LEFT JOIN [dbo].[EmployeeInfo] emp
    ON emp.[EmployeeID] = cl.[ApprovalEmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rank
    ON cc_rank.[CodeId] = emp.[Rank]
    AND cc_rank.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_appt
    ON cc_appt.[CodeId] = emp.[Appointment]
    AND cc_appt.[CodeType] = N'AppointmentCategory'
OUTER APPLY (
    SELECT TOP (1)
        cu.[CodeValueEN] AS RABUnit
    FROM [dbo].[PreviousRABServiceInfo] p
    LEFT JOIN [dbo].[CommonCode] cu
        ON cu.[CodeId] = p.[RABUnitCodeId]
        AND cu.[CodeType] = N'RABUNIT'
    WHERE p.[EmployeeID] = emp.[EmployeeID]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) psh;
GO
