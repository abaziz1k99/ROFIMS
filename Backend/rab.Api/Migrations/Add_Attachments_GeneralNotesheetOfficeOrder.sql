-- Migration: GeneralNotesheetOfficeOrder.Attachments
--
-- The general note-sheet office order gains the সংযুক্ত (Attachment) list the
-- ex-BD leave office order already has: a JSON array of { text } entries, rendered
-- above the Onulipi in the document.
--
-- Idempotent — safe to re-run.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'GeneralNotesheetOfficeOrder' AND COLUMN_NAME = 'Attachments')
BEGIN
    ALTER TABLE dbo.GeneralNotesheetOfficeOrder ADD Attachments NVARCHAR(MAX) NULL;
    PRINT 'Added GeneralNotesheetOfficeOrder.Attachments';
END
GO

-- The detail view must be re-created so the column reaches the preview:
--   Add_vw_GeneralNotesheetOfficeOrderDetails.sql
