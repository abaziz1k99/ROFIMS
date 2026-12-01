-- PostingReceive_DropFKConstraints.sql
-- Fix: PostingReceive.DraftPostingMasterId and DraftPostingDetailId store IDs from
-- EITHER DraftPostingMaster/DraftPostingDetail (NewPosting)
-- OR DraftInterPostingMaster/DraftInterPostingDetail (InterPosting).
-- The FK constraints referencing only DraftPostingMaster/DraftPostingDetail
-- block INSERT for InterPosting records. Drop them.

-- Drop FK to DraftPostingMaster
IF EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_PostingReceive_DraftPostingMaster'
      AND parent_object_id = OBJECT_ID('dbo.PostingReceive')
)
BEGIN
    ALTER TABLE [dbo].[PostingReceive]
        DROP CONSTRAINT [FK_PostingReceive_DraftPostingMaster];
    PRINT 'Dropped FK_PostingReceive_DraftPostingMaster';
END
ELSE
    PRINT 'FK_PostingReceive_DraftPostingMaster does not exist (already dropped or never created).';

-- Drop FK to DraftPostingDetail
IF EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_PostingReceive_DraftPostingDetail'
      AND parent_object_id = OBJECT_ID('dbo.PostingReceive')
)
BEGIN
    ALTER TABLE [dbo].[PostingReceive]
        DROP CONSTRAINT [FK_PostingReceive_DraftPostingDetail];
    PRINT 'Dropped FK_PostingReceive_DraftPostingDetail';
END
ELSE
    PRINT 'FK_PostingReceive_DraftPostingDetail does not exist (already dropped or never created).';

-- Also drop any EF-generated FK constraint names (in case EF migrations created them with different names)
DECLARE @fkName NVARCHAR(200);
DECLARE fk_cursor CURSOR FOR
    SELECT fk.name
    FROM sys.foreign_keys fk
    WHERE fk.parent_object_id = OBJECT_ID('dbo.PostingReceive')
      AND fk.referenced_object_id IN (OBJECT_ID('dbo.DraftPostingMaster'), OBJECT_ID('dbo.DraftPostingDetail'));

OPEN fk_cursor;
FETCH NEXT FROM fk_cursor INTO @fkName;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC('ALTER TABLE [dbo].[PostingReceive] DROP CONSTRAINT [' + @fkName + ']');
    PRINT 'Dropped FK constraint: ' + @fkName;
    FETCH NEXT FROM fk_cursor INTO @fkName;
END
CLOSE fk_cursor;
DEALLOCATE fk_cursor;
GO

-- Also drop NoteSheetInfo FK to DraftPostingMaster (same dual-purpose column issue)
IF EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_NoteSheetInfo_DraftPostingMaster'
      AND parent_object_id = OBJECT_ID('dbo.NoteSheetInfo')
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
        DROP CONSTRAINT [FK_NoteSheetInfo_DraftPostingMaster];
    PRINT 'Dropped FK_NoteSheetInfo_DraftPostingMaster';
END
ELSE
    PRINT 'FK_NoteSheetInfo_DraftPostingMaster does not exist.';

-- Check for the alternate name from FixNoteSheetIdIdentity script
IF EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_NoteSheetInfo_New_DraftPostingMaster'
      AND parent_object_id = OBJECT_ID('dbo.NoteSheetInfo')
)
BEGIN
    ALTER TABLE [dbo].[NoteSheetInfo]
        DROP CONSTRAINT [FK_NoteSheetInfo_New_DraftPostingMaster];
    PRINT 'Dropped FK_NoteSheetInfo_New_DraftPostingMaster';
END

-- Drop any remaining NoteSheetInfo FK to DraftPostingMaster (EF-generated names)
DECLARE @nsFkName NVARCHAR(200);
DECLARE ns_fk_cursor CURSOR FOR
    SELECT fk.name
    FROM sys.foreign_keys fk
    WHERE fk.parent_object_id = OBJECT_ID('dbo.NoteSheetInfo')
      AND fk.referenced_object_id = OBJECT_ID('dbo.DraftPostingMaster');

OPEN ns_fk_cursor;
FETCH NEXT FROM ns_fk_cursor INTO @nsFkName;
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC('ALTER TABLE [dbo].[NoteSheetInfo] DROP CONSTRAINT [' + @nsFkName + ']');
    PRINT 'Dropped NoteSheetInfo FK constraint: ' + @nsFkName;
    FETCH NEXT FROM ns_fk_cursor INTO @nsFkName;
END
CLOSE ns_fk_cursor;
DEALLOCATE ns_fk_cursor;
GO
