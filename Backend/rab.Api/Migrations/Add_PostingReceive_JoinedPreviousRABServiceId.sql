-- Apply before deploying the API. Multiple receipts may reuse one active service
-- row, so keep their result IDs without overwriting that row's original source.
IF COL_LENGTH('dbo.PostingReceive', 'JoinedPreviousRABServiceId') IS NULL
    ALTER TABLE dbo.PostingReceive ADD JoinedPreviousRABServiceId int NULL;
GO
UPDATE receipt SET JoinedPreviousRABServiceId = history.PreviousRABServiceID
FROM dbo.PostingReceive receipt
INNER JOIN dbo.PreviousRABServiceInfo history
    ON history.SourcePostingReceiveId = receipt.Id AND history.EmployeeID = receipt.EmployeeId
WHERE receipt.JoinedPreviousRABServiceId IS NULL;
GO
