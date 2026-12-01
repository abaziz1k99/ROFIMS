-- ============================================================================
-- Migrate CorpsOffice.MemberType from single-select -> multi-select
--
-- Before: CorpsOffice.MemberTypeId (scalar, CommonCode.CodeId, CodeType='EmployeeType')
-- After : CorpsOfficeAssignedMemberType detail table (one row per member type)
--
-- Steps:
--   1. Create the detail table (idempotent).
--   2. Back-fill existing scalar MemberTypeId values into the detail table.
--   3. Drop the MemberTypeId column (and any default/constraint on it).
--
-- Safe to re-run.
-- ============================================================================

-- 1. Detail table -----------------------------------------------------------
IF OBJECT_ID('dbo.CorpsOfficeAssignedMemberType', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CorpsOfficeAssignedMemberType
    (
        DetailId        INT IDENTITY(1,1) NOT NULL,
        CorpsOfficeId   INT               NOT NULL,
        MemberTypeId    INT               NOT NULL,   -- CommonCode.CodeId, CodeType = 'EmployeeType'
        CONSTRAINT PK_CorpsOfficeAssignedMemberType PRIMARY KEY CLUSTERED (DetailId),
        CONSTRAINT FK_CorpsOfficeAssignedMemberType_Office FOREIGN KEY (CorpsOfficeId)
            REFERENCES dbo.CorpsOffice (CorpsOfficeId) ON DELETE CASCADE
    );

    CREATE INDEX IX_CorpsOfficeAssignedMemberType_CorpsOfficeId
        ON dbo.CorpsOfficeAssignedMemberType (CorpsOfficeId);
    CREATE UNIQUE INDEX UX_CorpsOfficeAssignedMemberType
        ON dbo.CorpsOfficeAssignedMemberType (CorpsOfficeId, MemberTypeId);
END
GO

-- 2. Back-fill existing scalar values (only if the old column still exists) --
IF COL_LENGTH('dbo.CorpsOffice', 'MemberTypeId') IS NOT NULL
BEGIN
    INSERT INTO dbo.CorpsOfficeAssignedMemberType (CorpsOfficeId, MemberTypeId)
    SELECT co.CorpsOfficeId, co.MemberTypeId
    FROM dbo.CorpsOffice co
    WHERE co.MemberTypeId IS NOT NULL
      AND NOT EXISTS (
          SELECT 1 FROM dbo.CorpsOfficeAssignedMemberType d
          WHERE d.CorpsOfficeId = co.CorpsOfficeId
            AND d.MemberTypeId = co.MemberTypeId
      );
END
GO

-- 3. Drop the old scalar column ---------------------------------------------
IF COL_LENGTH('dbo.CorpsOffice', 'MemberTypeId') IS NOT NULL
    ALTER TABLE dbo.CorpsOffice DROP COLUMN MemberTypeId;
GO
