/* =============================================================================
   ROFIMS — Promotion note sheet → office order approval updates rank
   -----------------------------------------------------------------------------
   1. NoteSheetInfo gets the promotion inputs shown on the generate screen when the
      picked subject's category is 'Promotion':
        PromotionPreviousRankId, PromotionPromotedRankId (FK → CommonCode, MotherOrgRank)
        PromotionDate
   2. PromotionInfo gets SourceNoteSheetId / SourceOfficeOrderId so a promotion row
      written automatically on office order approval can be traced back (and is
      never written twice for the same order).

   When the office order of an approved Promotion note sheet is approved, every
   member gets a PromotionInfo row and EmployeeInfo.Rank = promoted rank — unless the
   member is already on the promoted rank (updated manually), in which case nothing
   is written for that member.

   HOW TO RUN
     SSMS : open this file, pick the ROFIMS database, Execute (F5).
     CLI  : sqlcmd -S <server> -d <database> -E -i Deploy_NoteSheet_Promotion.sql

   Safe to re-run: every column / constraint / index is added only when missing.
   No existing data is modified.

   AFTER RUNNING: restart the API so it serves the rebuilt code.
   ============================================================================= */

SET NOCOUNT ON;
GO

PRINT '--- Step 1/2: NoteSheetInfo promotion columns ---';
GO

IF COL_LENGTH('dbo.NoteSheetInfo', 'PromotionPreviousRankId') IS NULL
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD PromotionPreviousRankId INT NULL;
    PRINT 'PromotionPreviousRankId added';
END
ELSE
    PRINT 'PromotionPreviousRankId already exists — skipped';

IF COL_LENGTH('dbo.NoteSheetInfo', 'PromotionPromotedRankId') IS NULL
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD PromotionPromotedRankId INT NULL;
    PRINT 'PromotionPromotedRankId added';
END
ELSE
    PRINT 'PromotionPromotedRankId already exists — skipped';

IF COL_LENGTH('dbo.NoteSheetInfo', 'PromotionDate') IS NULL
BEGIN
    ALTER TABLE dbo.NoteSheetInfo ADD PromotionDate DATE NULL;
    PRINT 'PromotionDate added';
END
ELSE
    PRINT 'PromotionDate already exists — skipped';
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_NoteSheetInfo_PromotionPreviousRank')
BEGIN
    ALTER TABLE dbo.NoteSheetInfo
        ADD CONSTRAINT FK_NoteSheetInfo_PromotionPreviousRank
        FOREIGN KEY (PromotionPreviousRankId) REFERENCES dbo.CommonCode (CodeId);
    PRINT 'FK_NoteSheetInfo_PromotionPreviousRank added';
END
ELSE
    PRINT 'FK_NoteSheetInfo_PromotionPreviousRank already exists — skipped';

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_NoteSheetInfo_PromotionPromotedRank')
BEGIN
    ALTER TABLE dbo.NoteSheetInfo
        ADD CONSTRAINT FK_NoteSheetInfo_PromotionPromotedRank
        FOREIGN KEY (PromotionPromotedRankId) REFERENCES dbo.CommonCode (CodeId);
    PRINT 'FK_NoteSheetInfo_PromotionPromotedRank added';
END
ELSE
    PRINT 'FK_NoteSheetInfo_PromotionPromotedRank already exists — skipped';
GO

PRINT '--- Step 2/2: PromotionInfo source columns ---';
GO

IF COL_LENGTH('dbo.PromotionInfo', 'SourceNoteSheetId') IS NULL
BEGIN
    ALTER TABLE dbo.PromotionInfo ADD SourceNoteSheetId INT NULL;
    PRINT 'SourceNoteSheetId added';
END
ELSE
    PRINT 'SourceNoteSheetId already exists — skipped';

IF COL_LENGTH('dbo.PromotionInfo', 'SourceOfficeOrderId') IS NULL
BEGIN
    ALTER TABLE dbo.PromotionInfo ADD SourceOfficeOrderId INT NULL;
    PRINT 'SourceOfficeOrderId added';
END
ELSE
    PRINT 'SourceOfficeOrderId already exists — skipped';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PromotionInfo_SourceOfficeOrderId'
               AND object_id = OBJECT_ID('dbo.PromotionInfo'))
BEGIN
    CREATE INDEX IX_PromotionInfo_SourceOfficeOrderId ON dbo.PromotionInfo (SourceOfficeOrderId)
        WHERE SourceOfficeOrderId IS NOT NULL;
    PRINT 'IX_PromotionInfo_SourceOfficeOrderId added';
END
ELSE
    PRINT 'IX_PromotionInfo_SourceOfficeOrderId already exists — skipped';
GO

PRINT '--- Done ---';
GO
