-- Increase NoteSheetNo column size from nvarchar(50) to nvarchar(200)
-- Fixes: "String or binary data would be truncated" error for Bangla note sheet numbers

-- Step 1: Drop the unique index that depends on NoteSheetNo
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_NoteSheetInfo_NoteSheetNo' AND object_id = OBJECT_ID('dbo.NoteSheetInfo'))
BEGIN
    DROP INDEX [UX_NoteSheetInfo_NoteSheetNo] ON dbo.NoteSheetInfo;
    PRINT 'Dropped index UX_NoteSheetInfo_NoteSheetNo';
END

-- Step 2: Alter column size
ALTER TABLE dbo.NoteSheetInfo ALTER COLUMN NoteSheetNo NVARCHAR(200) NOT NULL;
PRINT 'Altered NoteSheetNo to NVARCHAR(200)';

-- Step 3: Recreate the unique index
CREATE UNIQUE NONCLUSTERED INDEX [UX_NoteSheetInfo_NoteSheetNo]
    ON dbo.NoteSheetInfo ([NoteSheetNo]);
PRINT 'Recreated index UX_NoteSheetInfo_NoteSheetNo';
