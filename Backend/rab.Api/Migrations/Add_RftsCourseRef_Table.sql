-- ============================================================================
-- RftsCourseRef
-- Master list of RFTS course / reference numbers. One row = one course
-- identified by its Course No (a.k.a. Reference No) plus the single date it
-- carries — no from/to range, and no members (that stays on DraftCourseList).
--
-- This is the lookup the RFTS screens pick from, replacing the free-text
-- Course No typed on /emp-send-to-course.
--
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.
-- Idempotent: safe to re-run.
-- ============================================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RftsCourseRef')
BEGIN
    CREATE TABLE [dbo].[RftsCourseRef] (
        [Id]                INT IDENTITY(1,1) NOT NULL,
        [CourseRefNo]       NVARCHAR(100) NOT NULL,          -- Course No / Reference No
        [CourseDate]        DATE          NOT NULL,          -- single date (no from/to)
        [Remarks]           NVARCHAR(500) NULL,
        [Status]            BIT NOT NULL DEFAULT (1),        -- active / inactive

        -- Audit
        [IsDeleted]         BIT NOT NULL DEFAULT (0),
        [CreatedBy]         NVARCHAR(100) NOT NULL,
        [CreatedDate]       DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]     NVARCHAR(100) NULL,
        [Lastupdate]        DATETIMEOFFSET NULL,

        CONSTRAINT [PK_RftsCourseRef] PRIMARY KEY CLUSTERED ([Id])
    );

    -- Course No / Reference No is the business key, but soft-deleted rows must
    -- not block reusing a number — hence the filtered unique index.
    CREATE UNIQUE INDEX [UQ_RftsCourseRef_CourseRefNo]
        ON [dbo].[RftsCourseRef]([CourseRefNo])
        WHERE [IsDeleted] = 0;

    CREATE INDEX [IX_RftsCourseRef_CourseDate] ON [dbo].[RftsCourseRef]([CourseDate] DESC);
    CREATE INDEX [IX_RftsCourseRef_Status]     ON [dbo].[RftsCourseRef]([Status]);
END
GO

-- ============================================================================
-- RftsCourseRefMember
-- Employees selected onto a course. Mirrors DraftCourseListMember: the display
-- fields are snapshotted at selection time so the list still reads correctly
-- if the employee record changes later.
-- ============================================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RftsCourseRefMember')
BEGIN
    CREATE TABLE [dbo].[RftsCourseRefMember] (
        [Id]                INT IDENTITY(1,1) NOT NULL,
        [RftsCourseRefId]   INT NOT NULL,
        [EmployeeId]        INT NOT NULL,
        [ServiceId]         NVARCHAR(50)  NULL,
        [RabId]             NVARCHAR(50)  NULL,
        [FullNameEN]        NVARCHAR(200) NULL,
        [RankName]          NVARCHAR(100) NULL,
        [CorpsName]         NVARCHAR(100) NULL,
        [TradeName]         NVARCHAR(100) NULL,
        [MotherUnitName]    NVARCHAR(200) NULL,

        CONSTRAINT [PK_RftsCourseRefMember] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_RftsCourseRefMember_Course] FOREIGN KEY ([RftsCourseRefId])
            REFERENCES [dbo].[RftsCourseRef]([Id]) ON DELETE CASCADE
    );

    -- One employee can appear on a course only once.
    CREATE UNIQUE INDEX [UQ_RftsCourseRefMember_Course_Employee]
        ON [dbo].[RftsCourseRefMember]([RftsCourseRefId], [EmployeeId]);

    CREATE INDEX [IX_RftsCourseRefMember_EmployeeId]
        ON [dbo].[RftsCourseRefMember]([EmployeeId]);
END
GO

PRINT 'RftsCourseRef + RftsCourseRefMember tables ready.';
GO
