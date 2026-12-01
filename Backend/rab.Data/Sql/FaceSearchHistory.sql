/* ============================================================================
   FaceSearchHistory — audit trail of every face-recognition search in ROFIMS.
   Run once against the ROFIMS database (SSMS / sqlcmd).
   ============================================================================ */
IF OBJECT_ID(N'dbo.FaceSearchHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FaceSearchHistory
    (
        FaceSearchHistoryID    BIGINT           IDENTITY(1,1) NOT NULL
                                   CONSTRAINT PK_FaceSearchHistory PRIMARY KEY,
        SearchedAt             DATETIMEOFFSET   NOT NULL
                                   CONSTRAINT DF_FaceSearchHistory_SearchedAt DEFAULT (SYSDATETIMEOFFSET()),
        QueryImage             VARBINARY(MAX)   NULL,
        QueryImageContentType  VARCHAR(100)     NULL,
        IsMatched              BIT              NOT NULL
                                   CONSTRAINT DF_FaceSearchHistory_IsMatched DEFAULT (0),
        Confidence             FLOAT            NOT NULL
                                   CONSTRAINT DF_FaceSearchHistory_Confidence DEFAULT (0),
        Note                   NVARCHAR(250)    NULL,

        MatchedEmployeeId      INT              NULL,
        MatchedName            NVARCHAR(150)    NULL,
        MatchedRank            NVARCHAR(100)    NULL,
        MatchedServiceId       VARCHAR(30)      NULL,
        MatchedRabId           VARCHAR(30)      NULL,

        SearchedByUserId       VARCHAR(100)     NOT NULL,
        SearchedByName         NVARCHAR(150)    NULL,
        SearchedByRank         NVARCHAR(100)    NULL,
        SearchedByServiceId    VARCHAR(30)      NULL
    );

    -- Most-recent-first listing.
    CREATE NONCLUSTERED INDEX IX_FaceSearchHistory_SearchedAt
        ON dbo.FaceSearchHistory (SearchedAt DESC);

    -- "All searches by user X" / "all hits on employee Y".
    CREATE NONCLUSTERED INDEX IX_FaceSearchHistory_SearchedByUserId
        ON dbo.FaceSearchHistory (SearchedByUserId);
    CREATE NONCLUSTERED INDEX IX_FaceSearchHistory_MatchedEmployeeId
        ON dbo.FaceSearchHistory (MatchedEmployeeId);
END
GO

-- Add Note column to pre-existing tables (idempotent).
IF COL_LENGTH(N'dbo.FaceSearchHistory', N'Note') IS NULL
    ALTER TABLE dbo.FaceSearchHistory ADD Note NVARCHAR(250) NULL;
GO

PRINT 'FaceSearchHistory table created/verified.';
GO
