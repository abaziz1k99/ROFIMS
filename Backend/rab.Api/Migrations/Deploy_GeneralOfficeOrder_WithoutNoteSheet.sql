/* =============================================================================
   ROFIMS — General Office Order without a note sheet + Order Format tag
   -----------------------------------------------------------------------------
   1. GeneralNotesheetOfficeOrder.NoteSheetId becomes NULLable, so an office order
      can be generated on the office-order screen ("Office Order without
      notesheet") without creating a NoteSheetInfo row.
   2. GeneralNotesheetOfficeOrder gets the note-sheet style inputs it now has to
      hold itself: NoteSheetSubjectId, EmployeeTypeIds, ShowMembersTable, the unit
      hierarchy ids, and OrderFormat.
   3. New table GeneralNotesheetOfficeOrderMember — the members of an office order
      that has no note sheet (same shape as NoteSheetReferenceEmployee).
   4. vw_GeneralNotesheetOfficeOrderDetails re-created with the new columns.

   OrderFormat is a tracking-only tag: 'Formal' | 'Clearance' | NULL.

   HOW TO RUN
     SSMS : open this file, pick the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -i Deploy_GeneralOfficeOrder_WithoutNoteSheet.sql

   Safe to re-run: every column / table / constraint is added only when missing,
   and the view is always re-created. No existing data is modified.

   AFTER RUNNING: also run rab.Data/Sql/vw_MemberAllRemarks.sql (it reads the new
   member table + OrderFormat for the "Formal / Clearance is given" report remark),
   then restart the API so it serves the rebuilt code.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/4: GeneralNotesheetOfficeOrder.NoteSheetId -> NULL ---';
GO

IF EXISTS (SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder')
      AND name = 'NoteSheetId' AND is_nullable = 0)
BEGIN
    -- The FK and index reference the column, so they must be dropped around ALTER COLUMN.
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GeneralNotesheetOfficeOrder_NoteSheetInfo')
        ALTER TABLE dbo.GeneralNotesheetOfficeOrder DROP CONSTRAINT FK_GeneralNotesheetOfficeOrder_NoteSheetInfo;
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_GeneralNotesheetOfficeOrder_NoteSheetId'
               AND object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder'))
        DROP INDEX IX_GeneralNotesheetOfficeOrder_NoteSheetId ON dbo.GeneralNotesheetOfficeOrder;

    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ALTER COLUMN NoteSheetId INT NULL;
    PRINT 'NoteSheetId is now NULLable';
END
ELSE
    PRINT 'NoteSheetId already NULLable — skipped';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GeneralNotesheetOfficeOrder_NoteSheetInfo')
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder
        ADD CONSTRAINT FK_GeneralNotesheetOfficeOrder_NoteSheetInfo
        FOREIGN KEY (NoteSheetId) REFERENCES dbo.NoteSheetInfo (NoteSheetId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_GeneralNotesheetOfficeOrder_NoteSheetId'
               AND object_id = OBJECT_ID('dbo.GeneralNotesheetOfficeOrder'))
    CREATE INDEX IX_GeneralNotesheetOfficeOrder_NoteSheetId ON dbo.GeneralNotesheetOfficeOrder (NoteSheetId);
GO

PRINT '--- Step 2/4: GeneralNotesheetOfficeOrder new columns ---';
GO

IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'NoteSheetSubjectId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD NoteSheetSubjectId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'EmployeeTypeIds') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD EmployeeTypeIds NVARCHAR(200) NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'ShowMembersTable') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD ShowMembersTable BIT NOT NULL
        CONSTRAINT DF_GeneralNotesheetOfficeOrder_ShowMembersTable DEFAULT (1);
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'OrderFormat') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD OrderFormat NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'UnitId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD UnitId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'WingBattalionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD WingBattalionId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'BranchId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD BranchId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SubBranchId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SubBranchId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SectionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SectionId INT NULL;
IF COL_LENGTH('dbo.GeneralNotesheetOfficeOrder', 'SubSectionId') IS NULL
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD SubSectionId INT NULL;
GO

PRINT '--- Step 3/4: GeneralNotesheetOfficeOrderMember table ---';
GO

IF OBJECT_ID('dbo.GeneralNotesheetOfficeOrderMember', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GeneralNotesheetOfficeOrderMember (
        Id              INT IDENTITY(1,1) NOT NULL,
        OfficeOrderId   INT               NOT NULL,
        EmployeeId      INT               NOT NULL,
        PostedOutId     INT               NULL,
        InformationJson NVARCHAR(MAX)     NULL,
        CreatedBy       VARCHAR(100)      NOT NULL,
        CreatedDate     DATETIMEOFFSET    NOT NULL CONSTRAINT DF_GnOoMember_CreatedDate DEFAULT (SYSDATETIMEOFFSET()),
        LastUpdatedBy   VARCHAR(100)      NOT NULL,
        Lastupdate      DATETIMEOFFSET    NOT NULL CONSTRAINT DF_GnOoMember_Lastupdate  DEFAULT (SYSDATETIMEOFFSET()),
        CONSTRAINT PK_GeneralNotesheetOfficeOrderMember PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_GnOoMember_OfficeOrder FOREIGN KEY (OfficeOrderId)
            REFERENCES dbo.GeneralNotesheetOfficeOrder (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_GnOoMember_OfficeOrderId ON dbo.GeneralNotesheetOfficeOrderMember (OfficeOrderId);
    CREATE INDEX IX_GnOoMember_EmployeeId    ON dbo.GeneralNotesheetOfficeOrderMember (EmployeeId);
    CREATE UNIQUE INDEX UX_GnOoMember_Order_Emp ON dbo.GeneralNotesheetOfficeOrderMember (OfficeOrderId, EmployeeId);
    PRINT 'Created GeneralNotesheetOfficeOrderMember';
END
ELSE
    PRINT 'GeneralNotesheetOfficeOrderMember already exists — skipped';
GO

PRINT '--- Step 4/4: vw_GeneralNotesheetOfficeOrderDetails ---';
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
    -- NoteSheet content (for combined preview) — NULL for orders without a note sheet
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

PRINT '--- Done ---';
GO
