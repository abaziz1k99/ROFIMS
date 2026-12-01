-- Add EmployeeTypeIds (comma-separated CommonCode ids, CodeType = 'EmployeeType' / Member Type) to NoteSheetInfo.
-- Populated when a New/Inter posting note-sheet is created: copied from the linked Draft posting master.
-- Nullable (General / Ex-BD-Leave note-sheets leave it null).
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'EmployeeTypeIds' AND Object_ID = Object_ID(N'dbo.NoteSheetInfo')
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo] ADD [EmployeeTypeIds] NVARCHAR(200) NULL;
END
GO
