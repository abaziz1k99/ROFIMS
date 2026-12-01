/* ============================================================================
   Face Recognition API — SQL Server schema  (SEPARATE image-store database)
   Target : Microsoft SQL Server 2019+ / SQL Server Express
   Run in : SSMS or sqlcmd

   FaceDB is a standalone database that stores ONLY face photos, their ArcFace
   embeddings, and a recognition audit trail. It does NOT own employee master
   data: every face is keyed to a ROFIMS EmployeeInfo.EmployeeID (a plain INT).
   Because EmployeeInfo lives in a different database, there is intentionally
   NO foreign key to it — employee_id is just an integer reference, and the
   ROFIMS application resolves name / rank / department from EmployeeID.

   Creates database FaceDB and two tables:
     - EmployeePhotos   : enrollment photos + 512-d ArcFace embeddings
     - RecognitionLog   : audit trail of every /recognize call

   Embeddings are stored as VARBINARY(MAX): a serialized numpy float32
   array (2048 bytes for a 512-d vector). FAISS is the live search index;
   this column is the durable source of truth used to rebuild FAISS.
   ============================================================================ */

------------------------------------------------------------------------------
-- 0. Database
------------------------------------------------------------------------------
IF DB_ID(N'FaceDB') IS NULL
BEGIN
    CREATE DATABASE FaceDB;
END
GO

USE FaceDB;
GO

------------------------------------------------------------------------------
-- 1. EmployeePhotos
--    Keyed to ROFIMS EmployeeInfo.EmployeeID (INT). No cross-DB FK.
------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.EmployeePhotos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmployeePhotos
    (
        photo_id       UNIQUEIDENTIFIER NOT NULL
                           CONSTRAINT PK_EmployeePhotos PRIMARY KEY
                           CONSTRAINT DF_EmployeePhotos_photo_id DEFAULT (NEWID()),
        employee_id    INT              NOT NULL,   -- ROFIMS EmployeeInfo.EmployeeID
        photo_path     NVARCHAR(500)    NOT NULL,   -- path on local disk
        embedding      VARBINARY(MAX)   NOT NULL,   -- numpy float32 (512-d) bytes
        quality_score  FLOAT            NOT NULL
                           CONSTRAINT DF_EmployeePhotos_quality DEFAULT (0),
        source         NVARCHAR(30)     NOT NULL
                           CONSTRAINT DF_EmployeePhotos_source DEFAULT (N'enrollment'),
        is_active      BIT              NOT NULL
                           CONSTRAINT DF_EmployeePhotos_is_active DEFAULT (1),
        created_at     DATETIME2(3)     NOT NULL
                           CONSTRAINT DF_EmployeePhotos_created_at DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT CK_EmployeePhotos_source
            CHECK (source IN (N'enrollment', N'id_card', N'manual')),

        CONSTRAINT CK_EmployeePhotos_quality_range
            CHECK (quality_score >= 0 AND quality_score <= 1)
    );

    -- Primary access pattern: load/list all photos for an employee.
    CREATE NONCLUSTERED INDEX IX_EmployeePhotos_employee_id
        ON dbo.EmployeePhotos (employee_id)
        INCLUDE (is_active, quality_score, photo_path);

    -- Startup index rebuild scans active photos only.
    CREATE NONCLUSTERED INDEX IX_EmployeePhotos_is_active
        ON dbo.EmployeePhotos (is_active)
        INCLUDE (employee_id);
END
GO

------------------------------------------------------------------------------
-- 2. RecognitionLog  (audit trail)
------------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.RecognitionLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RecognitionLog
    (
        log_id               UNIQUEIDENTIFIER NOT NULL
                                 CONSTRAINT PK_RecognitionLog PRIMARY KEY
                                 CONSTRAINT DF_RecognitionLog_log_id DEFAULT (NEWID()),
        query_image_path     NVARCHAR(500)    NULL,
        matched_employee_id  INT              NULL,   -- nullable: no-match allowed
        confidence_score     FLOAT            NOT NULL
                                 CONSTRAINT DF_RecognitionLog_conf DEFAULT (0),
        is_matched           BIT              NOT NULL
                                 CONSTRAINT DF_RecognitionLog_matched DEFAULT (0),
        source_type          NVARCHAR(20)     NOT NULL
                                 CONSTRAINT DF_RecognitionLog_source DEFAULT (N'manual'),
        recognized_at        DATETIME2(3)     NOT NULL
                                 CONSTRAINT DF_RecognitionLog_at DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT CK_RecognitionLog_source
            CHECK (source_type IN (N'cctv', N'manual', N'portal'))
    );

    -- Time-based reporting / dashboards (most recent first).
    CREATE NONCLUSTERED INDEX IX_RecognitionLog_recognized_at
        ON dbo.RecognitionLog (recognized_at DESC)
        INCLUDE (is_matched, confidence_score, matched_employee_id);

    -- "Show me everywhere employee X was seen."
    CREATE NONCLUSTERED INDEX IX_RecognitionLog_matched_employee_id
        ON dbo.RecognitionLog (matched_employee_id)
        INCLUDE (recognized_at, confidence_score);
END
GO

PRINT 'FaceDB schema created/verified successfully.';
GO
