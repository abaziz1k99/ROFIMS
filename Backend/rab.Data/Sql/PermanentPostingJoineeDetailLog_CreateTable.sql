-- ============================================================
-- Table: PermanentPostingJoineeDetailLog
-- Feature: Audit/backup log for PermanentPostingJoineeDetail
-- Stores: Snapshot of each record before update or delete
-- Created: 2026-06-02
-- ============================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'PermanentPostingJoineeDetailLog') AND type = 'U')
BEGIN
    CREATE TABLE PermanentPostingJoineeDetailLog (
        Id                          INT IDENTITY(1,1) PRIMARY KEY,

        -- Reference to original record
        OriginalDetailId            INT               NOT NULL,
        Action                      NVARCHAR(20)      NOT NULL,   -- 'Update' | 'Delete'

        -- Snapshot of all original columns
        PermanentPostingMORecordId  INT               NULL,
        IsAddedInNewJoineeDataEntry BIT               NOT NULL DEFAULT 0,
        EmployeeId                  INT               NULL,
        PrefixId                    INT               NULL,
        MotherOrgId                 INT               NULL,
        MotherOrgUnitId             INT               NULL,
        MemberType                  INT               NULL,
        Rank                        INT               NULL,
        Corps                       INT               NULL,
        Trade                       INT               NULL,
        ServiceId                   NVARCHAR(20)      NULL,
        PreviousRabId               NVARCHAR(20)      NULL,
        NameBangla                  NVARCHAR(255)     NULL,
        JoiningOrderNo              NVARCHAR(100)     NULL,
        JoiningOrderDate            DATE              NULL,
        PossibleJoiningDate         DATE              NULL,
        JoiningOrderFilesReferences NVARCHAR(MAX)     NULL,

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
