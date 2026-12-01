/* =============================================================================
   ROFIMS — General Note-sheet Office Order: সংযুক্ত (Attachment) list
   -----------------------------------------------------------------------------
   Adds GeneralNotesheetOfficeOrder.Attachments and re-creates the detail view so
   the column reaches the preview. Attachments holds a JSON array of { text }
   entries — the same shape the ex-BD leave office order already uses — rendered
   above the Onulipi in the document.

   HOW TO RUN
     SSMS : open this file, pick the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -i Deploy_GeneralOfficeOrder_Attachments.sql
            (use -U <user> -P <password> instead of -E for SQL authentication)

   Safe to re-run: the column is added only when missing, and the view is always
   re-created from scratch. No data is modified — existing orders simply get a
   NULL Attachments, which the preview reads as "no attachments".

   AFTER RUNNING: restart the API so it serves the rebuilt code.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/2: GeneralNotesheetOfficeOrder.Attachments column ---';
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo'
      AND TABLE_NAME = 'GeneralNotesheetOfficeOrder'
      AND COLUMN_NAME = 'Attachments')
BEGIN
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD Attachments NVARCHAR(MAX) NULL;
    PRINT 'Added GeneralNotesheetOfficeOrder.Attachments';
END
ELSE
BEGIN
    PRINT 'GeneralNotesheetOfficeOrder.Attachments already exists — skipped';
END
GO

PRINT '--- Step 2/2: re-create dbo.vw_GeneralNotesheetOfficeOrderDetails ---';
GO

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

PRINT 'Re-created dbo.vw_GeneralNotesheetOfficeOrderDetails';
GO

PRINT '=== Done. Restart the API, then reload the Office Order screens. ===';
GO
