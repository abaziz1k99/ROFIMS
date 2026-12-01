-- ============================================================
-- Table: PermanentPostingMORecordLog
-- Feature: Audit/backup log for PermanentPostingMORecord
-- Stores: Snapshot of each record before update or delete
-- Created: 2026-06-02
-- ============================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'PermanentPostingMORecordLog') AND type = 'U')
BEGIN
    CREATE TABLE PermanentPostingMORecordLog (
        Id                          INT IDENTITY(1,1) PRIMARY KEY,

        -- Reference to original record
        OriginalRecordId            INT               NOT NULL,
        Action                      NVARCHAR(20)      NOT NULL,   -- 'Update' | 'Delete'

        -- Snapshot of all original columns
        RecordNo                    NVARCHAR(50)      NULL,
        PostedOutEmployeeId         INT               NULL,
        PostingUnitId               INT               NULL,
        PostingOrderNo              NVARCHAR(100)     NULL,
        PostingOrderDate            DATE              NULL,
        PossibleReleaseDate         DATE              NULL,
        IsReliever                  BIT               NULL,
        RelieverNotGivenReason      NVARCHAR(500)     NULL,
        RelieverEmployeeId          INT               NULL,
        NoteSheetClearance          BIT               NULL,
        NSClearanceDate             DATE              NULL,
        ClearanceGiven              BIT               NULL,
        ClearanceGivenDate          DATE              NULL,
        PostingOrderFilesReferences NVARCHAR(MAX)     NULL,
        IsFinalPostedOut            BIT               NOT NULL DEFAULT 0,
        Status                      NVARCHAR(30)      NULL,

        -- Original audit fields (from the snapshotted record)
        OriginalCreatedBy           VARCHAR(100)      NULL,
        OriginalCreatedDate         DATETIMEOFFSET    NULL,
        OriginalLastUpdatedBy       VARCHAR(100)      NULL,
        OriginalLastupdate          DATETIMEOFFSET    NULL,

        -- Who performed this action
        ActionBy                    VARCHAR(100)      NOT NULL,
        ActionDate                  DATETIMEOFFSET    NOT NULL DEFAULT SYSDATETIMEOFFSET()
    );
END
GO
