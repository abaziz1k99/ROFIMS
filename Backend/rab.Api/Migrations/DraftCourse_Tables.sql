-- Run this script to create Draft Course module tables
-- Execute against the same database used by ROFIMS

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftCourseList')
BEGIN
    CREATE TABLE DraftCourseList (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ListNo NVARCHAR(50) NOT NULL,
        ListDate DATE NOT NULL,
        CourseNameId INT NOT NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'Draft',
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT UQ_DraftCourseList_ListNo UNIQUE (ListNo)
    );
END
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_DraftCourseList_ListNo' AND object_id = OBJECT_ID('DraftCourseList'))
BEGIN
    ALTER TABLE DraftCourseList ADD CONSTRAINT UQ_DraftCourseList_ListNo UNIQUE (ListNo);
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftCourseListMember')
BEGIN
    CREATE TABLE DraftCourseListMember (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DraftCourseListId INT NOT NULL,
        EmployeeId INT NOT NULL,
        ServiceId NVARCHAR(50) NULL,
        RabId NVARCHAR(50) NULL,
        FullNameEN NVARCHAR(200) NULL,
        RankName NVARCHAR(100) NULL,
        CorpsName NVARCHAR(100) NULL,
        TradeName NVARCHAR(100) NULL,
        MotherUnitName NVARCHAR(200) NULL,
        CONSTRAINT FK_DraftCourseListMember_List FOREIGN KEY (DraftCourseListId) REFERENCES DraftCourseList(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_DraftCourseListMember_DraftCourseListId ON DraftCourseListMember(DraftCourseListId);
    CREATE INDEX IX_DraftCourseListMember_EmployeeId ON DraftCourseListMember(EmployeeId);
END
