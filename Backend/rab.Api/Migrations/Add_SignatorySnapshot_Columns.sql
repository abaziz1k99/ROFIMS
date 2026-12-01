-- ============================================================================
-- Signatory snapshots — freeze approver identity at sign time
--
-- Problem: signature blocks on approved documents resolve the signer's
-- name / rank / appointment LIVE by employee id, so a later promotion or
-- reassignment retroactively changes historical documents.
--
-- Fix: capture the RESOLVED name/rank/appointment (EN+BN) the moment each
-- person signs, and store it on the document. Display reads the snapshot for
-- signed steps and falls back to live only for still-pending steps.
--
-- Storage (Shape A — inline on the document):
--   NoteSheetInfo   : Initiator / FinalApproval / PreparedBy snapshot columns.
--                     Recommender snapshots live INSIDE RecommendersJson
--                     (signatory_snapshot), so no extra column for them.
--   ExBdLeaveOfficeOrder / ExBdLeaveClearance / GeneralNotesheetOfficeOrder:
--                     a single ApprovalSignatorySnapshot column (one signer).
--
-- Each column holds a JSON SignatorySnapshot:
--   { employeeId, rabId, prefixEN, prefixBN, nameEN, nameBN,
--     rankEN, rankBN, appointmentEN, appointmentBN, snapshotAtUtc }
--
-- Idempotent: safe to re-run.
-- ============================================================================

USE [ROFIMS];
GO

-- ── NoteSheetInfo (all note-sheet types: General / ExBDLeave / New/InterPosting) ──
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'NoteSheetInfo' AND COLUMN_NAME = 'InitiatorSignatorySnapshot')
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD InitiatorSignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added NoteSheetInfo.InitiatorSignatorySnapshot';
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'NoteSheetInfo' AND COLUMN_NAME = 'FinalApprovalSignatorySnapshot')
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD FinalApprovalSignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added NoteSheetInfo.FinalApprovalSignatorySnapshot';
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'NoteSheetInfo' AND COLUMN_NAME = 'PreparedBySignatorySnapshot')
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD PreparedBySignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added NoteSheetInfo.PreparedBySignatorySnapshot';
END
GO

-- ── Office Order / Clearance (single approval person each) ───────────────────
-- Must be added BEFORE re-creating vw_ExBdLeaveOfficeOrderDetails /
-- vw_ExBdLeaveClearanceDetails / vw_GeneralNotesheetOfficeOrderDetails, which now
-- COALESCE(JSON_VALUE(ApprovalSignatorySnapshot, ...), <live>).
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ExBdLeaveOfficeOrder' AND COLUMN_NAME = 'ApprovalSignatorySnapshot')
BEGIN
    ALTER TABLE dbo.ExBdLeaveOfficeOrder ADD ApprovalSignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added ExBdLeaveOfficeOrder.ApprovalSignatorySnapshot';
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ExBdLeaveClearance' AND COLUMN_NAME = 'ApprovalSignatorySnapshot')
BEGIN
    ALTER TABLE dbo.ExBdLeaveClearance ADD ApprovalSignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added ExBdLeaveClearance.ApprovalSignatorySnapshot';
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'GeneralNotesheetOfficeOrder' AND COLUMN_NAME = 'ApprovalSignatorySnapshot')
BEGIN
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD ApprovalSignatorySnapshot NVARCHAR(MAX) NULL;
    PRINT 'Added GeneralNotesheetOfficeOrder.ApprovalSignatorySnapshot';
END
GO

-- After this migration, RE-RUN the three detail views so they pick up the column:
--   Add_vw_ExBdLeaveOfficeOrderDetails.sql
--   Add_vw_ExBdLeaveClearanceDetails.sql
--   Add_vw_GeneralNotesheetOfficeOrderDetails.sql

-- ── OPTIONAL, profile-driven — do NOT run blindly ───────────────────────────
-- The snapshot JSON is small (~0.5 KB) and NULL until a step is signed, so its
-- impact on list scans is marginal. If profiling later shows NoteSheetInfo list
-- scans slowing from in-row LOB, you can push ALL max columns off-row:
--
--     EXEC sys.sp_tableoption N'dbo.NoteSheetInfo', 'large value types out of row', 1;
--
-- NOTE: this is TABLE-WIDE (also affects MainText / RecommendersJson / Note / …),
-- so it can add an off-row lookup to the single-note-sheet preview read. Only flip
-- it if list queries do NOT select those LOB columns. Left commented on purpose.

PRINT '=== Signatory snapshot columns (NoteSheetInfo) migration complete ===';
GO
