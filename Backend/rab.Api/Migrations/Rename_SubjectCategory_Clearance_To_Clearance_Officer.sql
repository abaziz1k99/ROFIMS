-- NoteSheetSubject : rename SubjectCategory 'Clearance' -> 'Clearance - Officer'
-- Deploy alongside the code change (SubjectCategory.Clearance constant + the behaviour
-- checks in OfficeOrderService / ApproveNoteSheetInfoHandler). Idempotent.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

UPDATE [dbo].[NoteSheetSubject]
   SET [SubjectCategory] = N'Clearance - Officer'
 WHERE [SubjectCategory] = N'Clearance';
GO
