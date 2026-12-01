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
