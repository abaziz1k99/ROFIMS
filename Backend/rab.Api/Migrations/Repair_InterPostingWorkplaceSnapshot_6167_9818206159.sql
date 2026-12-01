-- Repair the confirmed omission for service ID 9818206159, notesheet 6167.
-- Int Wing service started 2026-01-15 but was entered 2026-09-07, after the
-- 2026-08-31 approval. The original backfill wrongly excluded it by CreatedDate.
-- Only this member's two workplace strings change; other snapshots stay frozen.
-- Idempotent and guarded against replacing an unexpected saved value.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @employeeId int = (SELECT EmployeeID FROM dbo.EmployeeInfo WHERE ServiceId = '9818206159');
DECLARE @json nvarchar(max), @approval datetimeoffset, @index nvarchar(20);
SELECT @json = InterPostingWorkplaceSnapshotJson, @approval = FinalApprovalApprovedDate
FROM dbo.NoteSheetInfo WITH (UPDLOCK, ROWLOCK)
WHERE NoteSheetId = 6167 AND NoteSheetType = N'InterPosting' AND FinalApprovalStatus = N'approve';

SELECT @index = [key] FROM OPENJSON(@json)
WHERE TRY_CONVERT(int, JSON_VALUE(value, '$.EmployeeId')) = @employeeId;
IF @index IS NULL
    THROW 51000, 'The expected approved member snapshot was not found.', 1;

DECLARE @path nvarchar(100) = N'$[' + @index + N']';
DECLARE @oldEN nvarchar(max) = JSON_VALUE(@json, @path + N'.PreviousWorkplace');
DECLARE @oldBN nvarchar(max) = JSON_VALUE(@json, @path + N'.PreviousWorkplaceBN');
IF @oldEN = N'Khulna Range/ Int Wing'
BEGIN
    COMMIT TRANSACTION;
    PRINT 'This workplace snapshot is already repaired.';
    RETURN;
END;
IF @oldEN IS NULL OR @oldEN <> N'Khulna Range' OR @oldBN IS NULL
    THROW 51001, 'The saved workplace differs from the reviewed value; no repair was made.', 1;

DECLARE @workplaceEN nvarchar(max), @workplaceBN nvarchar(max);
SELECT @workplaceEN = wing.CodeValueEN,
    @workplaceBN = COALESCE(wing.CodeValueBN, wing.CodeValueEN)
FROM dbo.PreviousRABServiceInfo p
INNER JOIN dbo.CommonCode wing ON wing.CodeId = p.RABWingCodeId
WHERE p.EmployeeID = @employeeId AND p.PreviousRABServiceID = 1
    AND p.ServiceFrom = CONVERT(date, '20260115', 112)
    AND p.ServiceFrom <= CONVERT(date, SWITCHOFFSET(@approval, '+06:00'))
    AND p.SourcePostingReceiveId IS NULL AND wing.CodeValueEN = N'Int Wing';
IF @workplaceEN IS NULL
    THROW 51002, 'The reviewed historical Int Wing service was not found.', 1;

SET @json = JSON_MODIFY(@json, @path + N'.PreviousWorkplace', @oldEN + N'/ ' + @workplaceEN);
SET @json = JSON_MODIFY(@json, @path + N'.PreviousWorkplaceBN', @oldBN + N'/ ' + @workplaceBN);
UPDATE dbo.NoteSheetInfo SET InterPostingWorkplaceSnapshotJson = @json WHERE NoteSheetId = 6167;
COMMIT TRANSACTION;
PRINT 'Repaired the previous workplace for service ID 9818206159 on notesheet 6167.';
GO
