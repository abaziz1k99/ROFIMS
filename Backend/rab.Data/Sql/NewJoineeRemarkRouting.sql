/* New Joinee Remark Routing
   Run after Deploy_PostingOrderSplitMerge.sql and before deploying the API/frontend.
   SSMS: select the ROFIMS database and execute this entire file (GO batches).
   Safe to rerun. No existing joined history/confidential entries are rewritten.
   Rebuild/restart the API after deployment. Test on a database copy first.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.EmployeeInfo', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.EmployeeInfo ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemark') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftPostingDetail', 'SendingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.DraftPostingDetail ADD SendingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemark') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemarkType') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.PostingReceive', 'SendingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.PostingReceive ADD SendingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
IF COL_LENGTH('dbo.PreviousRABServiceInfo', 'SourcePostingReceiveId') IS NULL
    ALTER TABLE dbo.PreviousRABServiceInfo ADD SourcePostingReceiveId INT NULL;
GO
IF COL_LENGTH('dbo.AdditionalRemarksInfo', 'SourcePostingReceiveId') IS NULL
    ALTER TABLE dbo.AdditionalRemarksInfo ADD SourcePostingReceiveId INT NULL;
GO
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo')
           AND name = 'Remarks' AND max_length <> -1 AND max_length < 4000)
    ALTER TABLE dbo.PreviousRABServiceInfo ALTER COLUMN Remarks NVARCHAR(2000) NULL;
GO
-- Freeze existing display values once. Historical classification is unknown: retain NULL type.
UPDATE d SET SendingRemark = e.SendingRemark, SendingRemarkCapturedAt = SYSDATETIMEOFFSET()
FROM dbo.DraftPostingDetail d JOIN dbo.EmployeeInfo e ON e.EmployeeID = d.EmployeeId
WHERE d.SendingRemarkCapturedAt IS NULL;
GO
UPDATE r SET SendingRemark = d.SendingRemark, SendingRemarkCapturedAt = d.SendingRemarkCapturedAt
FROM dbo.PostingReceive r
JOIN dbo.NoteSheetInfo ns ON ns.NoteSheetId = r.NoteSheetId AND ns.NoteSheetType = N'NewPosting'
JOIN dbo.DraftPostingDetail d ON d.Id = r.DraftPostingDetailId
    AND d.DraftPostingMasterId = ns.DraftPostingMasterId AND d.EmployeeId = r.EmployeeId
WHERE r.SendingRemarkCapturedAt IS NULL AND r.ReceiveStatus = N'Pending';
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_EmployeeInfo_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.EmployeeInfo'))
    ALTER TABLE dbo.EmployeeInfo WITH CHECK ADD CONSTRAINT CK_EmployeeInfo_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DraftPostingDetail_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.DraftPostingDetail'))
    ALTER TABLE dbo.DraftPostingDetail WITH CHECK ADD CONSTRAINT CK_DraftPostingDetail_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PostingReceive_SendingRemarkType' AND parent_object_id = OBJECT_ID('dbo.PostingReceive'))
    ALTER TABLE dbo.PostingReceive WITH CHECK ADD CONSTRAINT CK_PostingReceive_SendingRemarkType
        CHECK (SendingRemarkType IS NULL OR SendingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PreviousRABServiceInfo_SourcePostingReceive')
    ALTER TABLE dbo.PreviousRABServiceInfo WITH CHECK ADD CONSTRAINT FK_PreviousRABServiceInfo_SourcePostingReceive
        FOREIGN KEY (SourcePostingReceiveId) REFERENCES dbo.PostingReceive(Id);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.PreviousRABServiceInfo') AND name = 'IX_PreviousRABServiceInfo_SourcePostingReceiveId')
    CREATE UNIQUE INDEX IX_PreviousRABServiceInfo_SourcePostingReceiveId ON dbo.PreviousRABServiceInfo(SourcePostingReceiveId)
        WHERE SourcePostingReceiveId IS NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_AdditionalRemarksInfo_SourcePostingReceive')
    ALTER TABLE dbo.AdditionalRemarksInfo WITH CHECK ADD CONSTRAINT FK_AdditionalRemarksInfo_SourcePostingReceive
        FOREIGN KEY (SourcePostingReceiveId) REFERENCES dbo.PostingReceive(Id);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.AdditionalRemarksInfo') AND name = 'IX_AdditionalRemarksInfo_SourcePostingReceiveId')
    CREATE UNIQUE INDEX IX_AdditionalRemarksInfo_SourcePostingReceiveId ON dbo.AdditionalRemarksInfo(SourcePostingReceiveId)
        WHERE SourcePostingReceiveId IS NOT NULL;
GO

/* Inter-posting remark routing. Additive and rerunnable.
   Requires the new-joinee remark-routing schema (PostingReceive snapshot/source IDs).
   Existing classifications remain NULL; no historical destination rows are created.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF COL_LENGTH('dbo.EmployeeInfo', 'InterPostingRemarkType') IS NULL
    ALTER TABLE dbo.EmployeeInfo ADD InterPostingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemark') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemark NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkType') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemarkType NVARCHAR(30) NULL;
GO
IF COL_LENGTH('dbo.DraftInterPostingDetail', 'InterPostingRemarkCapturedAt') IS NULL
    ALTER TABLE dbo.DraftInterPostingDetail ADD InterPostingRemarkCapturedAt DATETIMEOFFSET NULL;
GO
UPDATE d SET InterPostingRemark = e.InterPostingRemark, InterPostingRemarkCapturedAt = SYSDATETIMEOFFSET()
FROM dbo.DraftInterPostingDetail d JOIN dbo.EmployeeInfo e ON e.EmployeeID = d.EmployeeId
WHERE d.InterPostingRemarkCapturedAt IS NULL;
GO
UPDATE r SET SendingRemark = d.InterPostingRemark, SendingRemarkType = d.InterPostingRemarkType,
             SendingRemarkCapturedAt = d.InterPostingRemarkCapturedAt
FROM dbo.PostingReceive r
JOIN dbo.NoteSheetInfo ns ON ns.NoteSheetId = r.NoteSheetId AND ns.NoteSheetType = N'InterPosting'
JOIN dbo.DraftInterPostingDetail d ON d.Id = r.DraftPostingDetailId
    AND d.DraftInterPostingMasterId = ns.DraftPostingMasterId AND d.EmployeeId = r.EmployeeId
WHERE r.SendingRemarkCapturedAt IS NULL AND r.ReceiveStatus = N'Pending';
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_EmployeeInfo_InterPostingRemarkType' AND parent_object_id = OBJECT_ID('dbo.EmployeeInfo'))
    ALTER TABLE dbo.EmployeeInfo WITH CHECK ADD CONSTRAINT CK_EmployeeInfo_InterPostingRemarkType
        CHECK (InterPostingRemarkType IS NULL OR InterPostingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DraftInterPostingDetail_InterPostingRemarkType' AND parent_object_id = OBJECT_ID('dbo.DraftInterPostingDetail'))
    ALTER TABLE dbo.DraftInterPostingDetail WITH CHECK ADD CONSTRAINT CK_DraftInterPostingDetail_InterPostingRemarkType
        CHECK (InterPostingRemarkType IS NULL OR InterPostingRemarkType COLLATE Latin1_General_100_BIN2 IN (N'RequestPosting', N'ConfidentialRemark'));
GO
