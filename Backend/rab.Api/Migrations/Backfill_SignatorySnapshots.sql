-- ============================================================================
-- OPTIONAL one-time backfill — freeze signatory snapshots for documents that
-- were ALREADY approved before this feature shipped.
--
-- Imperfect by nature: it captures each signer's CURRENT identity, not the
-- identity they had on the original sign date. Anyone already promoted/reassigned
-- since signing will be frozen at their NEW rank. Its only job is to STOP FUTURE
-- drift — so run it as soon after deploy as possible, when "current" is closest
-- to correct. Skipping it simply leaves legacy documents resolving live.
--
-- Idempotent: only fills columns that are still NULL for signed steps.
-- Recommenders (inside RecommendersJson) are intentionally NOT backfilled here —
-- per-array JSON rewriting is fiddly in T-SQL; legacy recommender blocks keep
-- resolving live until re-approved. New approvals snapshot them normally.
--
-- Run AFTER Add_SignatorySnapshot_Columns.sql.
-- ============================================================================

USE [ROFIMS];
GO

SET NOCOUNT ON;

-- Reusable shape: build one SignatorySnapshot JSON object for @eid, stamped @at.
-- (Inlined per statement below because T-SQL has no table-valued JSON macro.)

-- ── NoteSheetInfo.Initiator ─────────────────────────────────────────────────
UPDATE n
SET InitiatorSignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           n.InitiatorApprovedDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = n.InitiatorId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.NoteSheetInfo n
WHERE n.InitiatorStatus = 'approve'
  AND n.InitiatorSignatorySnapshot IS NULL
  AND n.InitiatorId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = n.InitiatorId);
PRINT CONCAT('Initiator snapshots backfilled: ', @@ROWCOUNT);

-- ── NoteSheetInfo.FinalApproval ─────────────────────────────────────────────
UPDATE n
SET FinalApprovalSignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           n.FinalApprovalApprovedDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = n.FinalApprovalId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.NoteSheetInfo n
WHERE n.FinalApprovalStatus = 'approve'
  AND n.FinalApprovalSignatorySnapshot IS NULL
  AND n.FinalApprovalId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = n.FinalApprovalId);
PRINT CONCAT('FinalApproval snapshots backfilled: ', @@ROWCOUNT);

-- ── NoteSheetInfo.PreparedBy (any submitted note-sheet) ─────────────────────
UPDATE n
SET PreparedBySignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           n.CreatedDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = n.PreparedByEmployeeId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.NoteSheetInfo n
WHERE n.CurrentStatus <> 'draft'
  AND n.PreparedBySignatorySnapshot IS NULL
  AND n.PreparedByEmployeeId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = n.PreparedByEmployeeId);
PRINT CONCAT('PreparedBy snapshots backfilled: ', @@ROWCOUNT);

-- ── Office Order / Clearance / General (single approval person, approved) ────
UPDATE oo
SET ApprovalSignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           oo.ApprovalDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = oo.ApprovalEmployeeId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.ExBdLeaveOfficeOrder oo
WHERE oo.ApprovalStatus = 'approve'
  AND oo.ApprovalSignatorySnapshot IS NULL
  AND oo.ApprovalEmployeeId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = oo.ApprovalEmployeeId);
PRINT CONCAT('ExBdLeaveOfficeOrder snapshots backfilled: ', @@ROWCOUNT);

UPDATE cl
SET ApprovalSignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           cl.ApprovalDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = cl.ApprovalEmployeeId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.ExBdLeaveClearance cl
WHERE cl.ApprovalStatus = 'approve'
  AND cl.ApprovalSignatorySnapshot IS NULL
  AND cl.ApprovalEmployeeId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = cl.ApprovalEmployeeId);
PRINT CONCAT('ExBdLeaveClearance snapshots backfilled: ', @@ROWCOUNT);

UPDATE oo
SET ApprovalSignatorySnapshot = (
    SELECT e.EmployeeID AS employeeId, e.RABID AS rabId,
           ccp.CodeValueEN AS prefixEN, ccp.CodeValueBN AS prefixBN,
           e.FullNameEN AS nameEN, e.FullNameBN AS nameBN,
           ccr.CodeValueEN AS rankEN, ccr.CodeValueBN AS rankBN,
           cca.CodeValueEN AS appointmentEN, cca.CodeValueBN AS appointmentBN,
           oo.ApprovalDate AS snapshotAtUtc
    FROM dbo.EmployeeInfo e
    LEFT JOIN dbo.CommonCode ccp ON ccp.CodeId = e.Prefix      AND ccp.CodeType = 'Prefix'
    LEFT JOIN dbo.CommonCode ccr ON ccr.CodeId = e.[Rank]      AND ccr.CodeType = 'MotherOrgRank'
    LEFT JOIN dbo.CommonCode cca ON cca.CodeId = e.Appointment AND cca.CodeType = 'AppointmentCategory'
    WHERE e.EmployeeID = oo.ApprovalEmployeeId
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
FROM dbo.GeneralNotesheetOfficeOrder oo
WHERE oo.ApprovalStatus = 'approve'
  AND oo.ApprovalSignatorySnapshot IS NULL
  AND oo.ApprovalEmployeeId > 0
  AND EXISTS (SELECT 1 FROM dbo.EmployeeInfo e WHERE e.EmployeeID = oo.ApprovalEmployeeId);
PRINT CONCAT('GeneralNotesheetOfficeOrder snapshots backfilled: ', @@ROWCOUNT);

PRINT '=== Signatory snapshot backfill complete ===';
GO
