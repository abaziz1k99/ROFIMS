-- Run this script to create Posting module tables (Draft Posting List, Draft New Posting Note-Sheet)
-- Execute against the same database used by ROFIMS

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingList')
BEGIN
    CREATE TABLE DraftPostingList (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ListNo NVARCHAR(50) NOT NULL,
        ListDate DATE NOT NULL,
        PostingType NVARCHAR(10) NOT NULL,
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET()
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingListMember')
BEGIN
    CREATE TABLE DraftPostingListMember (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DraftPostingListId INT NOT NULL,
        EmployeeId INT NOT NULL,
        ServiceId NVARCHAR(50) NULL,
        RabId NVARCHAR(50) NULL,
        FullNameEN NVARCHAR(200) NULL,
        RankName NVARCHAR(100) NULL,
        CorpsName NVARCHAR(100) NULL,
        TradeName NVARCHAR(100) NULL,
        MotherUnitName NVARCHAR(200) NULL,
        JoiningDate DATE NULL,
        RelieverServiceId NVARCHAR(50) NULL,
        CONSTRAINT FK_DraftPostingListMember_List FOREIGN KEY (DraftPostingListId) REFERENCES DraftPostingList(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_DraftPostingListMember_DraftPostingListId ON DraftPostingListMember(DraftPostingListId);
    CREATE INDEX IX_DraftPostingListMember_EmployeeId ON DraftPostingListMember(EmployeeId);
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingNoteSheet')
BEGIN
    CREATE TABLE DraftPostingNoteSheet (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        NoteSheetNo NVARCHAR(50) NOT NULL,
        NoteSheetDate DATE NOT NULL,
        DraftPostingListId INT NULL,
        PostingType NVARCHAR(10) NOT NULL,
        ReferenceNumber NVARCHAR(100) NULL,
        Subject NVARCHAR(500) NULL,
        MainText NVARCHAR(MAX) NULL,
        TextType NVARCHAR(10) NULL,
        PreparedBy NVARCHAR(100) NULL,
        InitiatorId INT NULL,
        RecommenderIdsJson NVARCHAR(500) NULL,
        FinalApproverId INT NULL,
        Status NVARCHAR(20) NOT NULL,
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        CONSTRAINT FK_DraftPostingNoteSheet_List FOREIGN KEY (DraftPostingListId) REFERENCES DraftPostingList(Id) ON DELETE NO ACTION
    );
    CREATE INDEX IX_DraftPostingNoteSheet_PostingType ON DraftPostingNoteSheet(PostingType);
    CREATE INDEX IX_DraftPostingNoteSheet_Status ON DraftPostingNoteSheet(Status);
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DraftPostingNoteSheetMember')
BEGIN
    CREATE TABLE DraftPostingNoteSheetMember (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DraftPostingNoteSheetId INT NOT NULL,
        EmployeeId INT NOT NULL,
        ServiceId NVARCHAR(50) NULL,
        RabId NVARCHAR(50) NULL,
        FullNameEN NVARCHAR(200) NULL,
        RankName NVARCHAR(100) NULL,
        CorpsName NVARCHAR(100) NULL,
        TradeName NVARCHAR(100) NULL,
        MotherUnitName NVARCHAR(200) NULL,
        RabUnit NVARCHAR(200) NULL,
        JoiningDate DATE NULL,
        HomeDistrictName NVARCHAR(200) NULL,
        TransferUnitId INT NULL,
        TransferUnitName NVARCHAR(200) NULL,
        CONSTRAINT FK_DraftPostingNoteSheetMember_Sheet FOREIGN KEY (DraftPostingNoteSheetId) REFERENCES DraftPostingNoteSheet(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_DraftPostingNoteSheetMember_DraftPostingNoteSheetId ON DraftPostingNoteSheetMember(DraftPostingNoteSheetId);
    CREATE INDEX IX_DraftPostingNoteSheetMember_EmployeeId ON DraftPostingNoteSheetMember(EmployeeId);
END
